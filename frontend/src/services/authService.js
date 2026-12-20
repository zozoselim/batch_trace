
import { apiRequest } from './api'

// Authenticates the user with an email and password.
export function login(email, password) {
  return apiRequest('/auth/login', {
    method: 'POST',
    body: JSON.stringify({ email, password }),
  })
}

// Returns the information of the authenticated user.
export function getCurrentUser(token) {
  return apiRequest('/auth/me', {
    method: 'GET',
    token,
  })
}

// Logs out the user and revokes the current token.
export function logout(token) {
  return apiRequest('/auth/logout', {
    method: 'POST',
    token,
  })
}
