export function ModuleMessage({ error, success }) {
  return (
    <>
      {error && <p className="module-message module-error" role="alert">{error}</p>}
      {success && <p className="module-message module-success" role="status">{success}</p>}
    </>
  )
}

export default function ModuleTable({ title, records, columns, loading, error, rowKey = (row) => row.id }) {
  return (
    <section className="module-panel" aria-label={title} aria-busy={loading}>
      <h2>{title}</h2>
      <ModuleMessage error={error} />
      {loading && <p className="module-state" role="status">Loading...</p>}
      {!loading && !error && records.length === 0 && <p className="module-state">No records found.</p>}
      {records.length > 0 && (
        <div className="module-table-wrap" role="region" aria-label={title} tabIndex={0}>
          <table className="module-table" aria-label={title}>
            <thead>
              <tr>{columns.map(([label]) => <th scope="col" key={label}>{label}</th>)}</tr>
            </thead>
            <tbody>
              {records.map((row) => (
                <tr key={rowKey(row)}>
                  {columns.map(([label, value]) => (
                    <td key={label}>{typeof value === 'function' ? value(row) : row[value]}</td>
                  ))}
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </section>
  )
}
