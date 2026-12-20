import ModuleTable, { ModuleMessage } from '../components/ModuleTable.jsx'
import { dateOnly, useModuleAction, useModuleList } from '../context/moduleData.js'
import { useAuth } from '../context/useAuth.js'
import { apiRequest } from '../services/api.js'

const endpoint = '/quality-inspections'

export default function QualityControlPage() {
  const { token } = useAuth()
  const inspections = useModuleList(endpoint)
  const products = useModuleList('/finished-products')
  const pending = products.records.filter((batch) => batch.status === 'Pending')
  const action = useModuleAction()

  async function recordInspection(event) {
    event.preventDefault()
    const form = event.currentTarget
    const data = new FormData(form)
    await action.run(async () => {
      // The API assigns the inspector and updates the batch and Observer notifications.
      const inspection = await apiRequest(endpoint, {
        token, method: 'POST', body: JSON.stringify({
          finishedProductBatchId: Number(data.get('finishedProductBatchId')),
          inspectionDate: data.get('inspectionDate'),
          result: data.get('result'),
          notes: data.get('notes').trim(),
        }),
      })
      inspections.setRecords((records) => [...records, inspection])
      products.setRecords((records) => records.map((batch) =>
        batch.id === inspection.finishedProductBatchId ? { ...batch, status: inspection.batchStatus } : batch
      ))
      form.reset()
    }, 'Quality inspection recorded.')
  }

  return (
    <div className="module-page">
      <div className="page-header"><h1>Quality Control</h1></div>
      <ModuleMessage {...action} />
      <section className="module-panel">
        <h2>Record Inspection</h2>
        <ModuleMessage error={products.error} />
        {products.loading && <p role="status">Loading finished product batches...</p>}
        {!products.loading && !products.error && pending.length === 0 && <p>No batches are waiting for inspection.</p>}
        <form className="module-form" onSubmit={recordInspection}>
          <label>Finished Product Batch
            <select name="finishedProductBatchId" defaultValue="" required>
              <option value="" disabled>Select an uninspected batch</option>
              {pending.map((batch) => <option key={batch.id} value={batch.id}>{batch.batchNumber}</option>)}
            </select>
          </label>
          <label>Inspection Date<input name="inspectionDate" type="date" required /></label>
          <label>Result
            <select name="result" defaultValue="" required>
              <option value="" disabled>Select a result</option>
              <option>Passed</option>
              <option>Failed</option>
            </select>
          </label>
          <label>Notes<textarea name="notes" rows="2" /></label>
          <button className="module-button" disabled={action.busy || inspections.loading || Boolean(inspections.error) ||
            products.loading || Boolean(products.error) || pending.length === 0}>Record Inspection</button>
        </form>
      </section>
      <ModuleTable {...inspections} title="Quality Inspections" columns={[
        ['Batch Number', 'batchNumber'], ['Inspector', 'inspectorName'],
        ['Inspection Date', (row) => dateOnly(row.inspectionDate)], ['Result', 'result'],
        ['Batch Status', 'batchStatus'], ['Notes', (row) => row.notes || '—'],
      ]} />
    </div>
  )
}
