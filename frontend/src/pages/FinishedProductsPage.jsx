import ModuleTable, { ModuleMessage } from '../components/ModuleTable.jsx'
import { dateOnly, useModuleAction, useModuleList } from '../context/moduleData.js'
import { USER_ROLES } from '../constants/userRoles.js'
import { useAuth } from '../context/useAuth.js'
import { apiRequest } from '../services/api.js'

const endpoint = '/finished-products'

export default function FinishedProductsPage() {
  const { token, user } = useAuth()
  const canCreate = [USER_ROLES.ADMINISTRATOR, USER_ROLES.PRODUCTION_STAFF].includes(user.role)
  const products = useModuleList(endpoint)
  // Read production orders only for roles allowed to register batches.
  const orders = useModuleList(canCreate ? '/production-orders' : null)
  const completedOrders = orders.records.filter((order) => order.status === 'Completed')
  const action = useModuleAction()

  async function createBatch(event) {
    event.preventDefault()
    const form = event.currentTarget
    const data = new FormData(form)
    await action.run(async () => {
      const batchNumber = data.get('batchNumber').trim()
      if (!batchNumber) throw new Error('Enter a batch number.')
      const batch = await apiRequest(endpoint, {
        token, method: 'POST', body: JSON.stringify({
          batchNumber,
          productionOrderId: Number(data.get('productionOrderId')),
          productionDate: data.get('productionDate'),
          quantity: Number(data.get('quantity')),
        }),
      })
      products.setRecords((records) => [...records, batch])
      form.reset()
    }, 'Finished product batch created.')
  }

  async function downloadQr(batchNumber) {
    await action.run(async () => {
      const query = new URLSearchParams({ batchNumber })
      const png = await apiRequest(`/qr-code?${query}`, { token, responseType: 'blob' })
      const url = URL.createObjectURL(png)
      const link = document.createElement('a')
      link.href = url
      link.download = 'qr-code.png'
      link.click()
      setTimeout(() => URL.revokeObjectURL(url), 1000)
    }, 'QR code download started.')
  }

  return (
    <div className="module-page">
      <div className="page-header"><h1>Finished Products</h1></div>
      <ModuleMessage {...action} />
      {canCreate && (
        <section className="module-panel">
          <h2>Add Finished Product Batch</h2>
          <ModuleMessage error={orders.error} />
          {orders.loading && <p role="status">Loading production orders...</p>}
          {!orders.loading && !orders.error && completedOrders.length === 0 && <p>No completed production orders found.</p>}
          <form className="module-form" onSubmit={createBatch}>
            <label>Batch Number<input name="batchNumber" required /></label>
            <label>Production Order
              <select name="productionOrderId" defaultValue="" required>
                <option value="" disabled>Select a completed order</option>
                {completedOrders.map((order) => <option key={order.id} value={order.id}>{order.orderNumber}</option>)}
              </select>
            </label>
            <label>Production Date<input name="productionDate" type="date" required /></label>
            <label>Quantity<input name="quantity" type="number" min="1" max="2147483647" required /></label>
            <button className="module-button" disabled={action.busy || products.loading || Boolean(products.error) ||
              orders.loading || Boolean(orders.error) || completedOrders.length === 0}>Add Batch</button>
          </form>
        </section>
      )}
      <ModuleTable {...products} title="Finished Product Batches" columns={[
        ['Batch Number', 'batchNumber'], ['Production Order', 'orderNumber'],
        ['Production Date', (row) => dateOnly(row.productionDate)], ['Quantity', 'quantity'], ['Status', 'status'],
        ['QR Code', (row) => <button className="module-button" disabled={action.busy} onClick={() => downloadQr(row.batchNumber)}
          aria-label={`Download QR for ${row.batchNumber}`}>Download QR</button>],
      ]} />
    </div>
  )
}
