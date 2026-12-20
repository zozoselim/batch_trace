import { useState } from 'react'
import ModuleTable, { ModuleMessage } from '../components/ModuleTable.jsx'
import { useModuleAction, useModuleList } from '../context/moduleData.js'
import { useAuth } from '../context/useAuth.js'
import { apiRequest } from '../services/api.js'

const endpoint = '/customers'

export default function CustomersPage() {
  const { token } = useAuth()
  const customers = useModuleList(endpoint)
  const action = useModuleAction()
  const [editing, setEditing] = useState(null)

  async function saveCustomer(event) {
    event.preventDefault()
    const form = event.currentTarget
    const data = new FormData(form)
    await action.run(async () => {
      const name = data.get('name').trim()
      const phone = data.get('phone').trim()
      const address = data.get('address').trim()
      const reason = data.get('reason')?.trim()
      if (!name || !phone || !address) throw new Error('Enter a customer name, phone number and address.')
      // An update and its correction record are saved together by the API.
      if (editing && !reason) throw new Error('Correction reason is required.')
      const saved = await apiRequest(editing ? `${endpoint}/${editing.id}` : endpoint, {
        token, method: editing ? 'PUT' : 'POST', body: JSON.stringify({ name, phone, address, reason }),
      })
      customers.setRecords((records) => editing
        ? records.map((row) => row.id === saved.id ? saved : row)
        : [...records, saved])
      if (editing) setEditing(null)
      else form.reset()
    }, editing ? 'Customer updated.' : 'Customer added.')
  }

  return (
    <div className="module-page">
      <div className="page-header"><h1>Customers</h1></div>
      <ModuleMessage {...action} />
      <section className="module-panel" id="customer-form">
        <h2>{editing ? 'Edit Customer' : 'Add Customer'}</h2>
        <form className="module-form" key={editing?.id ?? 'new'} onSubmit={saveCustomer}>
          <label>Name<input name="name" defaultValue={editing?.name} required /></label>
          <label>Phone Number<input name="phone" type="tel" defaultValue={editing?.phone} required /></label>
          <label>Address<textarea name="address" rows="2" defaultValue={editing?.address} required /></label>
          {editing && <label>Correction Reason<input name="reason" required /></label>}
          <div className="module-row-form">
            <button className="module-button" disabled={action.busy || customers.loading || Boolean(customers.error)}>
              {editing ? 'Save Changes' : 'Add Customer'}
            </button>
            {editing && <button type="button" className="module-button" disabled={action.busy} onClick={() => setEditing(null)}>Cancel</button>}
          </div>
        </form>
      </section>
      <ModuleTable {...customers} title="Customer List" columns={[
        ['Name', 'name'], ['Phone Number', 'phone'], ['Address', 'address'],
        ['Actions', (row) => <button className="module-button" aria-label={`Edit ${row.name}`} disabled={action.busy}
          onClick={() => {
            setEditing(row)
            document.getElementById('customer-form').scrollIntoView({ block: 'nearest' })
          }}>Edit</button>],
      ]} />
    </div>
  )
}
