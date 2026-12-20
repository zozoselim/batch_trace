import { useState } from 'react'
import jsQR from 'jsqr'
import ModuleTable, { ModuleMessage } from '../components/ModuleTable.jsx'
import { dateOnly, useModuleAction } from '../context/moduleData.js'
import { useAuth } from '../context/useAuth.js'
import { apiRequest } from '../services/api.js'

async function readQr(file) {
  let bitmap
  try {
    bitmap = await createImageBitmap(file)
  } catch {
    throw new Error('Select a valid image file.')
  }

  try {
    // jsQR reads pixels from the uploaded image locally.
    const canvas = document.createElement('canvas')
    canvas.width = bitmap.width
    canvas.height = bitmap.height
    const context = canvas.getContext('2d')
    if (!context) throw new Error('Image decoding is unavailable in this browser.')
    context.drawImage(bitmap, 0, 0)
    const pixels = context.getImageData(0, 0, bitmap.width, bitmap.height)
    const batchNumber = jsQR(pixels.data, pixels.width, pixels.height)?.data.trim()
    if (!batchNumber) throw new Error('No readable QR code was found in the image.')
    return batchNumber
  } finally {
    bitmap.close()
  }
}

export default function TraceabilityPage() {
  const { token } = useAuth()
  const [traceType, setTraceType] = useState('Forward')
  const [batchNumber, setBatchNumber] = useState('')
  const [result, setResult] = useState(null)
  const action = useModuleAction()

  async function fetchTrace(type, number) {
    if (!number) throw new Error('Enter a batch number.')
    const query = new URLSearchParams({ traceType: type, batchNumber: number })
    setResult(await apiRequest(`/traceability?${query}`, { token }))
  }

  async function search(event) {
    event.preventDefault()
    setResult(null)
    await action.run(() => fetchTrace(traceType, batchNumber.trim()), '')
  }

  async function uploadQr(event) {
    const file = event.target.files[0]
    event.target.value = ''
    if (!file) return
    setResult(null)
    await action.run(async () => {
      // Backend-generated QR codes contain the finished batch number.
      const number = await readQr(file)
      setBatchNumber(number)
      setTraceType('Backward')
      await fetchTrace('Backward', number)
    }, '')
  }

  return (
    <div className="module-page">
      <div className="page-header"><h1>Traceability</h1></div>
      <section className="module-panel">
        <h2>Find Batch History</h2>
        <form className="module-form" onSubmit={search}>
          <label>Trace Direction
            <select value={traceType} disabled={action.busy} onChange={(event) => setTraceType(event.target.value)}>
              <option value="Forward">Forward · Raw Material</option>
              <option value="Backward">Backward · Finished Product</option>
            </select>
          </label>
          <label>Batch Number
            <input value={batchNumber} disabled={action.busy} onChange={(event) => setBatchNumber(event.target.value)} required />
          </label>
          <button className="module-button" disabled={action.busy}>Trace Batch</button>
          <label>Scan QR Image
            <input type="file" accept="image/*" disabled={action.busy} onChange={uploadQr} />
          </label>
        </form>
      </section>
      {action.busy && <p role="status">Searching batch history...</p>}
      <ModuleMessage error={action.error} />
      {result && (
        <>
          <div className="page-header"><h2>{result.traceType} Trace Results for {result.batchNumber}</h2></div>
          {result.sourceRawMaterial && <ModuleTable title="Source Raw Material" records={[result.sourceRawMaterial]} columns={[
            ['Batch Number', 'batchNumber'], ['Material', 'materialName'], ['Supplier', 'supplierName'],
            ['Received Date', (row) => dateOnly(row.receivedDate)], ['Available Quantity', 'quantity'],
          ]} />}
          <ModuleTable title="Production Orders" records={result.productionOrders} columns={[
            ['Order Number', 'orderNumber'], ['Production Date', (row) => dateOnly(row.productionDate)], ['Status', 'status'],
          ]} />
          <ModuleTable title="Raw Materials Used" records={result.rawMaterials}
            rowKey={(row) => `${row.productionOrderId}-${row.rawMaterialBatchId}`} columns={[
              ['Production Order', (row) => result.productionOrders.find((order) => order.id === row.productionOrderId)?.orderNumber],
              ['Batch Number', 'batchNumber'], ['Material', 'materialName'], ['Supplier', 'supplierName'], ['Quantity Used', 'quantityUsed'],
            ]} />
          <ModuleTable title="Finished Product Batches" records={result.finishedProducts} columns={[
            ['Batch Number', 'batchNumber'], ['Production Order', 'orderNumber'],
            ['Production Date', (row) => dateOnly(row.productionDate)], ['Quantity', 'quantity'], ['Status', 'status'],
          ]} />
          {result.traceType === 'Forward' && <ModuleTable title="Shipments and Customers" records={result.shipments} columns={[
            ['Batch Number', 'batchNumber'], ['Customer', 'customerName'],
            ['Shipment Date', (row) => dateOnly(row.shipmentDate)], ['Quantity', 'quantity'],
          ]} />}
        </>
      )}
    </div>
  )
}
