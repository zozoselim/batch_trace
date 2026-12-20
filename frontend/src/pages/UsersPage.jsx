import { useEffect, useState } from 'react'
import { USER_ROLES } from '../constants/userRoles.js'
import { useAuth } from '../context/useAuth.js'
import { apiRequest } from '../services/api.js'

const roles = Object.values(USER_ROLES)

export default function UsersPage() {
  const { token, user, logout } = useAuth()
  const [users, setUsers] = useState([])
  const [loading, setLoading] = useState(true)
  const [loadError, setLoadError] = useState('')
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')

  useEffect(() => {
    const controller = new AbortController()

    async function loadUsers() {
      try {
        const records = await apiRequest('/users', { token, signal: controller.signal })
        if (!controller.signal.aborted) setUsers(records)
      } catch (err) {
        if (!controller.signal.aborted) setLoadError(err.message)
      } finally {
        if (!controller.signal.aborted) setLoading(false)
      }
    }

    loadUsers()
    return () => controller.abort()
  }, [token])

  async function createUser(event) {
    event.preventDefault()
    const form = event.currentTarget
    const data = new FormData(form)
    const name = data.get('name').trim()
    const email = data.get('email').trim()
    const password = data.get('password')
    const role = data.get('role')

    setError('')
    setSuccess('')

    // A whitespace-only name or password also fails server validation.
    if (!name || !password.trim()) {
      setError('Enter a name and a password.')
      return
    }

    setSaving(true)
    try {
      const createdUser = await apiRequest('/users', {
        method: 'POST',
        token,
        body: JSON.stringify({ name, email, password, role }),
      })

      setUsers((records) => [...records, createdUser])
      form.reset()
      setSuccess('User created successfully.')
    } catch (err) {
      setError(err.message)
    } finally {
      setSaving(false)
    }
  }

  async function changeRole(event, account) {
    event.preventDefault()
    const role = new FormData(event.currentTarget).get('role')
    if (role === account.role) return

    setError('')
    setSuccess('')
    setSaving(true)
    try {
      const updatedUser = await apiRequest(`/users/${account.id}/role`, {
        method: 'PUT',
        token,
        body: JSON.stringify({ role }),
      })

      setUsers((records) => records.map((record) =>
        record.id === updatedUser.id ? updatedUser : record
      ))
      setSuccess('User role updated successfully.')

      // The backend rejects the token once its role no longer matches the account.
      if (String(updatedUser.id) === user.userId) {
        await logout().catch(() => {}) // Logout clears the local session even if the token was rejected.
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
        <h1>Users</h1>
        <p>Create user accounts and manage their roles.</p>
      </div>

      {error && <p className="module-message module-error" role="alert">{error}</p>}
      {success && <p className="module-message module-success" role="status">{success}</p>}

      <section className="module-panel" aria-labelledby="create-user-heading">
        <h2 id="create-user-heading">Create User</h2>
        <form className="module-form" onSubmit={createUser}>
          <label>
            Name
            <input name="name" autoComplete="off" required />
          </label>
          <label>
            Email Address
            <input name="email" type="email" autoComplete="off" required />
          </label>
          <label>
            Password (at least 12 characters)
            <input name="password" type="password" autoComplete="new-password" minLength={12} required />
          </label>
          <label>
            Role
            <select name="role" defaultValue="" required>
              <option value="" disabled>Select a role</option>
              {roles.map((role) => <option key={role}>{role}</option>)}
            </select>
          </label>
          <button className="module-button" disabled={loading || saving || Boolean(loadError)}>
            Create User
          </button>
        </form>
      </section>

      <section className="module-panel" aria-labelledby="user-list-heading" aria-busy={loading || saving}>
        <h2 id="user-list-heading">User List</h2>
        {loading && <p className="module-state" role="status">Loading users...</p>}
        {loadError && <p className="module-message module-error" role="alert">{loadError}</p>}
        {!loading && !loadError && users.length === 0 && <p className="module-state">No users found.</p>}
        {users.length > 0 && (
          <div className="module-table-wrap" role="region" aria-labelledby="user-list-heading" tabIndex={0}>
            <table className="module-table" aria-labelledby="user-list-heading">
              <thead>
                <tr>
                  <th scope="col">Name</th>
                  <th scope="col">Email Address</th>
                  <th scope="col">Role</th>
                  <th scope="col">Actions</th>
                </tr>
              </thead>
              <tbody>
                {users.map((account) => (
                  <tr key={account.id}>
                    <td>{account.name}</td>
                    <td>{account.email}</td>
                    <td>{account.role}</td>
                    <td>
                      {/* The backend protects the initial administrator from role changes. */}
                      {account.email === 'admin@batchtrace.com' ? 'Protected account' : (
                        <form className="module-row-form" onSubmit={(event) => changeRole(event, account)}>
                          <select key={account.role} name="role" defaultValue={account.role} aria-label={`Role for ${account.email}`} disabled={saving}>
                            {roles.map((role) => <option key={role}>{role}</option>)}
                          </select>
                          <button className="module-button" disabled={saving}>Save Role</button>
                        </form>
                      )}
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
