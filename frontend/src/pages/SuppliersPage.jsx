import { useEffect, useRef, useState } from 'react'
import { useAuth } from '../context/useAuth.js'
import { apiRequest } from '../services/api.js'

export default function SuppliersPage() {
  const { token } = useAuth()
  const [suppliers, setSuppliers] = useState([])
  const [editingSupplier, setEditingSupplier] = useState(null)
  const [loading, setLoading] = useState(true)
  const [loadError, setLoadError] = useState('')
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')
  const nameInput = useRef(null)

  useEffect(() => {
    const controller = new AbortController()

    async function loadSuppliers() {
      try {
        const records = await apiRequest('/suppliers', { token, signal: controller.signal })
        if (!controller.signal.aborted) setSuppliers(records)
      } catch (err) {
        if (!controller.signal.aborted) setLoadError(err.message)
      } finally {
        if (!controller.signal.aborted) setLoading(false)
      }
    }

    loadSuppliers()
    return () => controller.abort()
  }, [token])

  useEffect(() => {
    if (editingSupplier) nameInput.current.focus()
  }, [editingSupplier])

  function selectSupplier(supplier) {
    setError('')
    setSuccess('')
    setEditingSupplier(supplier)
  }

  async function saveSupplier(event) {
    event.preventDefault()
    const form = event.currentTarget
    const data = new FormData(form)
    const name = data.get('name').trim()
    const phone = data.get('phone').trim()
    const reason = data.get('reason')?.trim()

    setError('')
    setSuccess('')

    if (!name || !phone) {
      setError('Enter a supplier name and phone number.')
      return
    }

    // A correction reason is required only when updating an existing supplier.
    if (editingSupplier && !reason) {
      setError('Correction reason is required.')
      return
    }

    setSaving(true)
    try {
      // The update endpoint saves the supplier and its correction history together.
      const savedSupplier = editingSupplier
        ? await apiRequest(`/suppliers/${editingSupplier.id}`, {
            method: 'PUT', token, body: JSON.stringify({ name, phone, reason }),
          })
        : await apiRequest('/suppliers', {
            method: 'POST', token, body: JSON.stringify({ name, phone }),
          })

      if (editingSupplier) {
        setSuppliers((records) => records.map((supplier) =>
          supplier.id === savedSupplier.id ? savedSupplier : supplier
        ))
        setEditingSupplier(null)
        setSuccess('Supplier updated successfully.')
      } else {
        setSuppliers((records) => [...records, savedSupplier])
        form.reset()
        setSuccess('Supplier added successfully.')
      }
    } catch (err) {
      setError(err.message)
    } finally {
      setSaving(false)
    }
  }

  return (
    <div className="module-page">
      <div className="page-header">
        <h1>Suppliers</h1>
        <p>Add suppliers and update their contact details.</p>
      </div>

      {error && <p className="module-message module-error" role="alert">{error}</p>}
      {success && <p className="module-message module-success" role="status">{success}</p>}

      <section className="module-panel" aria-labelledby="supplier-form-heading" aria-busy={saving}>
        <h2 id="supplier-form-heading">{editingSupplier ? 'Edit Supplier' : 'Add Supplier'}</h2>
        <form className="module-form" key={editingSupplier?.id ?? 'create'} onSubmit={saveSupplier}>
          <label>
            Name
            <input name="name" ref={nameInput} defaultValue={editingSupplier?.name} required />
          </label>
          <label>
            Phone Number
            <input name="phone" type="tel" defaultValue={editingSupplier?.phone} required />
          </label>
          {editingSupplier && (
            <label>
              Correction Reason
              <input name="reason" required />
            </label>
          )}
          <div className="module-row-form">
            <button className="module-button" type="submit" disabled={loading || saving || Boolean(loadError)}>
              {editingSupplier ? 'Save Changes' : 'Add Supplier'}
            </button>
            {editingSupplier && (
              <button className="module-button" type="button" onClick={() => selectSupplier(null)} disabled={saving}>
                Cancel
              </button>
            )}
          </div>
        </form>
      </section>

      <section className="module-panel" aria-labelledby="supplier-list-heading" aria-busy={loading}>
        <h2 id="supplier-list-heading">Supplier List</h2>
        {loading && <p className="module-state" role="status">Loading suppliers...</p>}
        {loadError && <p className="module-message module-error" role="alert">{loadError}</p>}
        {!loading && !loadError && suppliers.length === 0 && (
          <p className="module-state">No suppliers found.</p>
        )}
        {suppliers.length > 0 && (
          <div className="module-table-wrap" role="region" aria-labelledby="supplier-list-heading" tabIndex={0}>
            <table className="module-table" aria-labelledby="supplier-list-heading">
              <thead>
                <tr>
                  <th scope="col">Name</th>
                  <th scope="col">Phone Number</th>
                  <th scope="col">Actions</th>
                </tr>
              </thead>
              <tbody>
                {suppliers.map((supplier) => (
                  <tr key={supplier.id}>
                    <td>{supplier.name}</td>
                    <td>{supplier.phone}</td>
                    <td>
                      <button
                        className="module-button"
                        type="button"
                        aria-label={`Edit ${supplier.name}`}
                        onClick={() => selectSupplier(supplier)}
                        disabled={saving}
                      >
                        Edit
                      </button>
                    </td>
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
