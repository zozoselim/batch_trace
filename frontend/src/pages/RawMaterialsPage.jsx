import { useEffect, useState } from 'react'
import { useAuth } from '../context/useAuth.js'
import { apiRequest } from '../services/api.js'

// Match the material types defined by the API.
const materialTypes = ['Flour', 'Water', 'Yeast', 'Salt']

export default function RawMaterialsPage() {
  const { token } = useAuth()
  const [batches, setBatches] = useState([])
  const [suppliers, setSuppliers] = useState([])
  const [loading, setLoading] = useState(true)
  const [batchError, setBatchError] = useState('')
  const [supplierError, setSupplierError] = useState('')
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')

  useEffect(() => {
    const controller = new AbortController()
    const options = { token, signal: controller.signal }

    async function loadData() {
      // Keep the stock list available if the supplier lookup fails.
      const [batchResult, supplierResult] = await Promise.allSettled([
        apiRequest('/raw-materials', options),
        apiRequest('/suppliers', options),
      ])
      if (controller.signal.aborted) return

      if (batchResult.status === 'fulfilled') setBatches(batchResult.value)
      else setBatchError(batchResult.reason.message)

      if (supplierResult.status === 'fulfilled') setSuppliers(supplierResult.value)
      else setSupplierError(supplierResult.reason.message)

      setLoading(false)
    }

    loadData()
    return () => controller.abort()
  }, [token])

  async function addBatch(event) {
    event.preventDefault()
    const form = event.currentTarget
    const data = new FormData(form)
    const batchNumber = data.get('batchNumber').trim()
    const materialName = data.get('materialName')
    const quantity = Number(data.get('quantity'))
    const receivedDate = data.get('receivedDate')
    const supplierId = Number(data.get('supplierId'))

    setError('')
    setSuccess('')

    if (!batchNumber) {
      setError('Enter a batch number.')
      return
    }
    if (!Number.isFinite(quantity) || quantity <= 0) {
      setError('Quantity must be greater than zero.')
      return
    }

    setSaving(true)
    try {
      // The API checks normalized batch numbers and validates the date against the server's calendar.
      const createdBatch = await apiRequest('/raw-materials', {
        method: 'POST',
        token,
        body: JSON.stringify({ batchNumber, materialName, quantity, receivedDate, supplierId }),
      })

      setBatches((records) => [...records, createdBatch])
      form.reset()
      setSuccess('Raw material batch added successfully.')
    } catch (err) {
      setError(err.message)
    } finally {
      setSaving(false)
    }
  }

  return (
    <div className="module-page">
      <div className="page-header">
        <h1>Raw Materials</h1>
        <p>Register incoming batches and view available stock.</p>
      </div>

      {error && <p className="module-message module-error" role="alert">{error}</p>}
      {success && <p className="module-message module-success" role="status">{success}</p>}

      <section className="module-panel" aria-labelledby="raw-material-form-heading" aria-busy={loading || saving}>
        <h2 id="raw-material-form-heading">Add Raw Material Batch</h2>
        {supplierError && <p className="module-message module-error" role="alert">Unable to load suppliers. {supplierError}</p>}
        {!loading && !supplierError && suppliers.length === 0 && (
          <p className="module-message">Add a supplier before registering a batch.</p>
        )}
        <form className="module-form" onSubmit={addBatch}>
          <label>
            Batch Number
            <input name="batchNumber" required />
          </label>
          <label>
            Material
            <select name="materialName" defaultValue="" required>
              <option value="" disabled>Select a material</option>
              {materialTypes.map((material) => <option key={material}>{material}</option>)}
            </select>
          </label>
          <label>
            Quantity
            <input name="quantity" type="number" min="0" step="any" required />
          </label>
          <label>
            Received Date
            <input name="receivedDate" type="date" required />
          </label>
          <label>
            Supplier
            <select name="supplierId" defaultValue="" disabled={suppliers.length === 0} required>
              <option value="" disabled>Select a supplier</option>
              {suppliers.map((supplier) => (
                <option key={supplier.id} value={supplier.id}>{supplier.name}</option>
              ))}
            </select>
          </label>
          <button className="module-button" disabled={loading || saving || Boolean(batchError) || suppliers.length === 0}>
            Add Batch
          </button>
        </form>
      </section>

      <section className="module-panel" aria-labelledby="raw-material-list-heading" aria-busy={loading}>
        <h2 id="raw-material-list-heading">Raw Material Batches</h2>
        {loading && <p className="module-state" role="status">Loading raw material batches...</p>}
        {batchError && <p className="module-message module-error" role="alert">Unable to load batches. {batchError}</p>}
        {!loading && !batchError && batches.length === 0 && (
          <p className="module-state">No raw material batches found.</p>
        )}
        {batches.length > 0 && (
          <div className="module-table-wrap" role="region" aria-labelledby="raw-material-list-heading" tabIndex={0}>
            <table className="module-table" aria-labelledby="raw-material-list-heading">
              <thead>
                <tr>
                  <th scope="col">Batch Number</th>
                  <th scope="col">Material</th>
                  <th scope="col">Available Quantity</th>
                  <th scope="col">Received Date</th>
                  <th scope="col">Supplier</th>
                </tr>
              </thead>
              <tbody>
                {batches.map((batch) => (
                  <tr key={batch.id}>
                    <td>{batch.batchNumber}</td>
                    <td>{batch.materialName}</td>
                    {/* The API quantity is the remaining stock after production usage. */}
                    <td>{batch.quantity}</td>
                    <td>{batch.receivedDate.split('T')[0]}</td>
                    <td>{batch.supplierName}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>
    </div>
  )
}
