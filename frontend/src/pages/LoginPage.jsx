
import { useState } from 'react'
import { Wheat } from 'lucide-react'
import { useAuth } from '../context/useAuth.js'
import './LoginPage.css'

export default function LoginPage() {
  const { login } = useAuth()

  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [submitting, setSubmitting] = useState(false)

  // Submit the credentials and handle authentication errors.
  async function handleSubmit(event) {
    event.preventDefault()

    setError('')
    setSubmitting(true)

    try {
      await login(email, password)
    } catch (err) {
      setError(err.message || 'Login failed.')
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <main className="login-page">
      <div className="login-brand">
        <div className="login-logo">
          <Wheat size={32} />
        </div>

        <h1>BatchTrace</h1>
        <p>Bread Production Batch Traceability System</p>
      </div>

      <div className="login-card">
        <h2>Sign In</h2>
        <p>Enter your credentials to access the system.</p>

        <form onSubmit={handleSubmit}>
          <div className="login-field">
            <label htmlFor="email">Email Address</label>
            <input
              id="email"
              type="email"
              value={email}
              onChange={(event) => setEmail(event.target.value)}
              placeholder="Enter your email"
              autoComplete="username"
              required
            />
          </div>

          <div className="login-field">
            <label htmlFor="password">Password</label>
            <input
              id="password"
              type="password"
              value={password}
              onChange={(event) => setPassword(event.target.value)}
              placeholder="Enter your password"
              autoComplete="current-password"
              required
            />
          </div>

          {/* Display the error when authentication fails. */}
          {error && (
            <div className="login-error" role="alert">
              {error}
            </div>
          )}

          <button
            className="login-button"
            type="submit"
            disabled={submitting}
          >
            {submitting ? 'Signing in...' : 'Sign In'}
          </button>
        </form>
      </div>

      <footer className="login-footer">
        © 2026 BatchTrace
      </footer>
    </main>
  )
}
