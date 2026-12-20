import { useRef, useState } from 'react'
import ModuleTable, { ModuleMessage } from '../components/ModuleTable.jsx'
import { dateOnly, useModuleList } from '../context/moduleData.js'
import { useAuth } from '../context/useAuth.js'
import { apiRequest } from '../services/api.js'

const endpoint = '/production-orders'
const nextStatus = { Pending: 'InProgress', InProgress: 'Completed' }

export default function ProductionPage() {
  const { token } = useAuth()
  const orders = useModuleList(endpoint)
  const stock = useModuleList('/raw-materials')
  const [rows, setRows] = useState([{ key: 0, batchId: '' }])
  const nextKey = useRef(1)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')

  async function createOrder(event) {
    event.preventDefault()
    const form = event.currentTarget
    const data = new FormData(form)
    const orderNumber = data.get('orderNumber').trim()
    const productionDate = data.get('productionDate')
    const materials = rows.map(({ key, batchId }) => ({
      rawMaterialBatchId: Number(batchId),
      quantityUsed: Number(data.get(`quantity-${key}`)),
    }))
    setError('')
    setSuccess('')

    // Check the whole selection before submitting an order that consumes stock.
    if (!orderNumber || !productionDate) {
      setError('Enter an order number and production date.')
      return
    }
    if (new Set(materials.map((line) => line.rawMaterialBatchId)).size !== materials.length) {
      setError('Select each raw material batch only once.')
      return
    }
    for (const line of materials) {
      const batch = stock.records.find((item) => item.id === line.rawMaterialBatchId)
      if (!batch || !Number.isFinite(line.quantityUsed) || line.quantityUsed <= 0) {
        setError('Select a batch and enter a positive quantity for each material.')
        return
      }
      if (line.quantityUsed > batch.quantity) {
        setError(`Insufficient stock for ${batch.batchNumber}.`)
        return
      }
      if (dateOnly(batch.receivedDate) > productionDate) {
        setError(`${batch.batchNumber} was received after the production date.`)
        return
      }
    }

    setSaving(true)
    try {
      const order = await apiRequest(endpoint, {
        token,
        method: 'POST',
        body: JSON.stringify({ orderNumber, productionDate, materials }),
      })
      orders.setRecords((records) => [...records, order])
      form.reset()
      setRows([{ key: 0, batchId: '' }])
      setSuccess('Production order created.')
    } catch (err) {
      setError(err.message)
    } finally {
      // Read persisted stock, including changes made by another user.
      stock.reload()
      setSaving(false)
    }
  }

  async function advanceOrder(order) {
    const status = nextStatus[order.status]
    setError('')
    setSuccess('')
    setSaving(true)
    try {
      await apiRequest(`${endpoint}/${order.id}/status`, {
        token, method: 'PUT', body: JSON.stringify({ status }),
      })
      orders.setRecords((records) => records.map((row) => row.id === order.id ? { ...row, status } : row))
      setSuccess('Production status updated.')
    } catch (err) {
      setError(err.message)
      orders.reload()
    } finally {
      setSaving(false)
    }
  }

  return (
    <div className="module-page">
      <div className="page-header"><h1>Production</h1></div>
      <ModuleMessage error={error} success={success} />
      <section className="module-panel">
        <h2>Create Production Order</h2>
        <ModuleMessage error={stock.error} />
        {stock.loading && <p role="status">Loading available stock...</p>}
        {!stock.loading && !stock.error && !stock.records.some((batch) => batch.quantity > 0) && (
          <p>No raw material batches have available stock.</p>
        )}
        <form onSubmit={createOrder}>
          <div className="module-form">
            <label>Order Number<input name="orderNumber" required /></label>
            <label>Production Date<input type="date" name="productionDate" required /></label>
          </div>
          {rows.map(({ key, batchId }, index) => {
            const batch = stock.records.find((item) => item.id === Number(batchId))
            return (
              <div className="module-form module-form-row" key={key}>
                <label>
                  Raw Material Batch {index + 1}
                  <select value={batchId} required disabled={saving || stock.loading} onChange={(event) => {
                    const selectedId = event.target.value
                    setRows((current) => current.map((row) => row.key === key ? { ...row, batchId: selectedId } : row))
                  }}>
                    <option value="">Select a batch</option>
                    {stock.records.map((item) => (
                      <option key={item.id} value={item.id} disabled={String(item.id) !== batchId &&
                        (item.quantity <= 0 || rows.some((row) => row.batchId === String(item.id)))}>
                        {item.batchNumber} · {item.materialName} · {item.quantity} available
                      </option>
                    ))}
                  </select>
                </label>
                <label>
                  Quantity Used
                  <input name={`quantity-${key}`} type="number" step="any" min="0" max={batch?.quantity} required />
                </label>
                {rows.length > 1 && (
                  <button type="button" className="module-button" disabled={saving}
                    onClick={() => setRows((current) => current.filter((row) => row.key !== key))}>Remove Material</button>
                )}
              </div>
            )
          })}
          <div className="module-row-form module-form-row">
            <button type="button" className="module-button" disabled={saving || stock.loading || Boolean(stock.error) ||
              rows.length >= stock.records.filter((batch) => batch.quantity > 0).length} onClick={() => {
              const key = nextKey.current++
              setRows((current) => [...current, { key, batchId: '' }])
            }}>Add Material</button>
            <button className="module-button" disabled={saving || orders.loading || Boolean(orders.error) || stock.loading ||
              Boolean(stock.error) || !stock.records.some((batch) => batch.quantity > 0)}>Create Order</button>
          </div>
        </form>
      </section>
      <ModuleTable {...orders} title="Production Orders" columns={[
        ['Order Number', 'orderNumber'], ['Production Date', (row) => dateOnly(row.productionDate)],
        ['Status', 'status'],
        ['Materials Used', (row) => row.materials.map((item) => (
          <div key={item.rawMaterialBatchId}>{item.batchNumber} · {item.materialName} · {item.quantityUsed}</div>
        ))],
        ['Actions', (row) => nextStatus[row.status] && (
          <button className="module-button" disabled={saving || orders.loading}
            onClick={() => advanceOrder(row)}>{row.status === 'Pending' ? 'Start Production' : 'Complete Production'}</button>
        )],
      ]} />
    </div>
  )
}
