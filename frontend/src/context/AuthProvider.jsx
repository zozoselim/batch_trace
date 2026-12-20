
import { useEffect, useState } from 'react'
import { AuthContext } from './authContext.js'
import * as authService from '../services/authService.js'
import { SESSION_REJECTED_EVENT } from '../services/api.js'

export function AuthProvider({ children }) {
  // Restore the token when the page is refreshed.
  const [token, setToken] = useState(
    () => sessionStorage.getItem('batchtrace_token')
  )

  const [user, setUser] = useState(null)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    function clearRejectedSession() {
      // A protected request can reject the session after the initial login.
      sessionStorage.removeItem('batchtrace_token')
      setToken(null)
      setUser(null)
      setLoading(false)
    }

    window.addEventListener(SESSION_REJECTED_EVENT, clearRejectedSession)
    return () => window.removeEventListener(SESSION_REJECTED_EVENT, clearRejectedSession)
  }, [])

  // Validate the saved token with the backend.
  useEffect(() => {
    let active = true

    async function restoreSession() {
      if (!token) {
        setUser(null)
        setLoading(false)
        return
      }

      try {
        const currentUser = await authService.getCurrentUser(token)

        if (active) {
          setUser(currentUser)
        }
      } catch {
        // Clear the session if token validation fails.
        if (active) {
          sessionStorage.removeItem('batchtrace_token')
          setToken(null)
          setUser(null)
        }
      } finally {
        if (active) {
          setLoading(false)
        }
      }
    }

    restoreSession()

    // Ignore outdated responses after cleanup.
    return () => {
      active = false
    }
  }, [token])

  // Authenticate the user and save the session token.
  async function login(email, password) {
    const data = await authService.login(email, password)

    sessionStorage.setItem('batchtrace_token', data.token)

    setUser(null)
    setLoading(true)
    setToken(data.token)

    return data
  }

  // Revoke the token and clear the local session.
  async function logout() {
    try {
      if (token) {
        await authService.logout(token)
      }
    } finally {
      sessionStorage.removeItem('batchtrace_token')

      setToken(null)
      setUser(null)
      setLoading(false)
    }
  }

  // Share authentication information and operations with other components.
  return (
    <AuthContext.Provider
      value={{
        token,
        user,
        loading,
        isAuthenticated: Boolean(token && user),
        login,
        logout,
      }}
    >
      {children}
    </AuthContext.Provider>
  )
}
