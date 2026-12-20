import ModuleTable from '../components/ModuleTable.jsx'
import { formatTimestamp, useModuleList } from '../context/moduleData.js'

function CorrectionValues({ value }) {
  // Supplier and customer snapshots are stored as JSON strings.
  let snapshot
  try {
    snapshot = JSON.parse(value)
  } catch {
    return value
  }

  if (!snapshot || typeof snapshot !== 'object' || Array.isArray(snapshot)) return value

  return Object.entries(snapshot).map(([field, entry]) => (
    <div key={field}><strong>{field}</strong> {String(entry ?? '—')}</div>
  ))
}

export default function CorrectionHistoryPage() {
  const history = useModuleList('/correction-history')

  return (
    <div className="module-page">
      <div className="page-header"><h1>Correction History</h1></div>
      <ModuleTable {...history} title="Corrections" columns={[
        ['Record Type', 'recordType'], ['Record ID', 'recordId'],
        ['Old Values', (row) => <CorrectionValues value={row.oldValue} />],
        ['New Values', (row) => <CorrectionValues value={row.newValue} />],
        ['Corrected By', 'userName'],
        ['Date', (row) => formatTimestamp(row.correctionDate)],
        ['Reason', 'reason'],
      ]} />
    </div>
  )
}
