import { useState } from 'react'
import ModuleTable, { ModuleMessage } from '../components/ModuleTable.jsx'
import { dateOnly, useModuleAction, useModuleList } from '../context/moduleData.js'
import { USER_ROLES } from '../constants/userRoles.js'
import { useAuth } from '../context/useAuth.js'
import { apiRequest } from '../services/api.js'

const endpoint = '/complaints'

export default function ComplaintsPage() {
  const { token, user } = useAuth()
  const canCreate = [USER_ROLES.ADMINISTRATOR, USER_ROLES.SHIPMENT_STAFF].includes(user.role)
  const canResolve = [USER_ROLES.ADMINISTRATOR, USER_ROLES.QUALITY_CONTROL_STAFF].includes(user.role)
  const complaints = useModuleList(endpoint)
  const shipments = useModuleList(canCreate ? '/shipments' : null)
  const action = useModuleAction()
  const [customerId, setCustomerId] = useState('')
  const [batchId, setBatchId] = useState('')

  // A complaint must refer to a batch that was shipped to the selected customer.
  const customers = new Map(shipments.records.map((row) => [row.customerId, row.customerName]))
  const customerShipments = shipments.records.filter((row) => row.customerId === Number(customerId))
  const batches = new Map(customerShipments.map((row) => [row.finishedProductBatchId, row.batchNumber]))
  const shipmentDates = customerShipments.filter((row) => row.finishedProductBatchId === Number(batchId))
    .map((row) => dateOnly(row.shipmentDate)).sort()

  async function createComplaint(event) {
    event.preventDefault()
    const form = event.currentTarget
    const data = new FormData(form)
    await action.run(async () => {
      const description = data.get('description').trim()
      if (!description) throw new Error('Complaint description is required.')
      const complaint = await apiRequest(endpoint, {
        token, method: 'POST', body: JSON.stringify({
          customerId: Number(customerId), finishedProductBatchId: Number(batchId),
          complaintDate: data.get('complaintDate'), description,
        }),
      })
      complaints.setRecords((records) => [complaint, ...records]
        .sort((first, second) => second.complaintDate.localeCompare(first.complaintDate)))
      setCustomerId('')
      setBatchId('')
      form.reset()
    }, 'Complaint registered.')
  }

  async function resolveComplaint(id) {
    await action.run(async () => {
      await apiRequest(`${endpoint}/${id}/status`, {
        token, method: 'PUT', body: JSON.stringify({ status: 'Resolved' }),
      })
      complaints.setRecords((records) => records.map((row) => row.id === id ? { ...row, status: 'Resolved' } : row))
    }, 'Complaint resolved.')
  }

  const columns = [
    ['Customer', 'customerName'], ['Batch Number', 'batchNumber'],
    ['Complaint Date', (row) => dateOnly(row.complaintDate)], ['Description', 'description'], ['Status', 'status'],
  ]
  if (canResolve) {
    columns.push(['Actions', (row) => row.status === 'Open' && (
      <button className="module-button" disabled={action.busy || complaints.loading}
        onClick={() => resolveComplaint(row.id)}>Mark Resolved</button>
    )])
  }

  return (
    <div className="module-page">
      <div className="page-header"><h1>Complaints</h1></div>
      <ModuleMessage {...action} />
      {canCreate && (
        <section className="module-panel">
          <h2>Register Complaint</h2>
          <ModuleMessage error={shipments.error} />
          {shipments.loading && <p role="status">Loading customer shipments...</p>}
          {!shipments.loading && !shipments.error && customers.size === 0 && <p>No shipped batches are available for complaints.</p>}
          <form className="module-form" onSubmit={createComplaint}>
            <label>Customer
              <select name="customerId" value={customerId} required onChange={(event) => {
                setCustomerId(event.target.value)
                setBatchId('')
              }}>
                <option value="" disabled>Select a customer</option>
                {Array.from(customers, ([id, name]) => <option key={id} value={id}>{name}</option>)}
              </select>
            </label>
            <label>Finished Product Batch
              <select name="finishedProductBatchId" value={batchId} required onChange={(event) => setBatchId(event.target.value)}>
                <option value="" disabled>Select a shipped batch</option>
                {Array.from(batches, ([id, number]) => <option key={id} value={id}>{number}</option>)}
              </select>
            </label>
            <label>Complaint Date<input type="date" name="complaintDate" min={shipmentDates[0]} required /></label>
            <label>Description<textarea name="description" rows="2" required /></label>
            <button className="module-button" disabled={action.busy || complaints.loading || Boolean(complaints.error) ||
              shipments.loading || Boolean(shipments.error) || customers.size === 0}>Register Complaint</button>
          </form>
        </section>
      )}
      <ModuleTable {...complaints} title="Complaint List" columns={columns} />
    </div>
  )
}
