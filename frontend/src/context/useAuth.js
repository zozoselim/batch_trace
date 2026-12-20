
import { useContext } from 'react'
import { AuthContext } from './authContext.js'

// Provides access to the current authentication context.
export function useAuth() {
  return useContext(AuthContext)
}
