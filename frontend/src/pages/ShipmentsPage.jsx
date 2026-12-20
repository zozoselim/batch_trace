import { useState } from 'react'
import ModuleTable, { ModuleMessage } from '../components/ModuleTable.jsx'
import { dateOnly, useModuleAction, useModuleList } from '../context/moduleData.js'
import { useAuth } from '../context/useAuth.js'
import { apiRequest } from '../services/api.js'

const endpoint = '/shipments'

export default function ShipmentsPage() {
  const { token } = useAuth()
  const shipments = useModuleList(endpoint)
  const products = useModuleList('/finished-products')
  const customers = useModuleList('/customers')
  const action = useModuleAction()
  const [batchId, setBatchId] = useState('')
  const loading = shipments.loading || products.loading || customers.loading
  const lookupError = products.error || customers.error

  // Finished product quantity is the original total. Subtract existing shipments for each batch.
  const shippedByBatch = new Map()
  for (const shipment of shipments.records) {
    const id = shipment.finishedProductBatchId
    shippedByBatch.set(id, (shippedByBatch.get(id) ?? 0) + shipment.quantity)
  }
  const approved = products.records.filter((batch) => batch.status === 'Approved').map((batch) => ({
    ...batch, remaining: batch.quantity - (shippedByBatch.get(batch.id) ?? 0),
  }))
  const selected = approved.find((batch) => batch.id === Number(batchId))

  async function createShipment(event) {
    event.preventDefault()
    const form = event.currentTarget
    const data = new FormData(form)
    await action.run(async () => {
      const quantity = Number(data.get('quantity'))
      if (!selected || !Number.isInteger(quantity) || quantity < 1 || quantity > selected.remaining) {
        throw new Error('Select an approved batch and enter a quantity within its remaining stock.')
      }

      try {
        const shipment = await apiRequest(endpoint, {
          token, method: 'POST', body: JSON.stringify({
            finishedProductBatchId: selected.id,
            customerId: Number(data.get('customerId')),
            shipmentDate: data.get('shipmentDate'),
            quantity,
          }),
        })
        shipments.setRecords((records) => [...records, shipment])
        setBatchId('')
        form.reset()
      } catch (err) {
        // Refresh the quantities if another shipment used stock after this page loaded.
        shipments.reload()
        throw err
      }
    }, 'Shipment created.')
  }

  return (
    <div className="module-page">
      <div className="page-header"><h1>Shipments</h1></div>
      <ModuleMessage {...action} />
      <section className="module-panel">
        <h2>Create Shipment</h2>
        <ModuleMessage error={lookupError} />
        {loading && <p role="status">Loading shipment options...</p>}
        {!loading && !lookupError && !shipments.error && !approved.some((batch) => batch.remaining > 0) &&
          <p>No approved batches have stock available to ship.</p>}
        {!loading && !lookupError && customers.records.length === 0 && <p>Add a customer before creating a shipment.</p>}
        <form className="module-form" onSubmit={createShipment}>
          <label>Customer
            <select name="customerId" defaultValue="" required>
              <option value="" disabled>Select a customer</option>
              {customers.records.map((customer) => <option key={customer.id} value={customer.id}>{customer.name}</option>)}
            </select>
          </label>
          <label>Finished Product Batch
            <select name="finishedProductBatchId" value={batchId} onChange={(event) => setBatchId(event.target.value)} required>
              <option value="" disabled>Select an approved batch</option>
              {approved.map((batch) => (
                <option key={batch.id} value={batch.id} disabled={batch.remaining <= 0}>
                  {batch.batchNumber} · {batch.remaining} available
                </option>
              ))}
            </select>
          </label>
          <label>Shipment Date<input type="date" name="shipmentDate" min={selected && dateOnly(selected.productionDate)} required /></label>
          <label>Quantity<input type="number" name="quantity" min="1" max={selected?.remaining} required /></label>
          <button className="module-button" disabled={action.busy || loading || Boolean(lookupError || shipments.error) ||
            customers.records.length === 0 || !approved.some((batch) => batch.remaining > 0)}>Create Shipment</button>
        </form>
      </section>
      <ModuleTable {...shipments} title="Shipment List" columns={[
        ['Batch Number', 'batchNumber'], ['Customer', 'customerName'],
        ['Shipment Date', (row) => dateOnly(row.shipmentDate)], ['Quantity', 'quantity'],
      ]} />
    </div>
  )
}
