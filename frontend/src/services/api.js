
// Base URL of the BatchTrace backend API.
const API_URL = import.meta.env.VITE_API_URL || 'http://localhost:5214/api'
export const SESSION_REJECTED_EVENT = 'batchtrace:session-rejected'

// Sends requests to the backend using a shared function.
export async function apiRequest(endpoint, options = {}) {
  const { token, headers, responseType, ...requestOptions } = options

  const requestHeaders = {
    'Content-Type': 'application/json',
    ...headers,
  }

  // Include the JWT token when accessing protected endpoints.
  if (token) {
    requestHeaders.Authorization = `Bearer ${token}`
  }

  const response = await fetch(`${API_URL}${endpoint}`, {
    ...requestOptions,
    headers: requestHeaders,
  })

  // Handle unsuccessful API responses.
  if (!response.ok) {
    // Ignore late responses from an older session and failed login requests.
    if (response.status === 401 && token && token === sessionStorage.getItem('batchtrace_token')) {
      window.dispatchEvent(new Event(SESSION_REJECTED_EVENT))
    }
    const error = await response.json().catch(() => null)
    // ASP.NET returns field validation messages in a problem details response.
    const validationErrors = Object.values(error?.errors ?? {}).flat().join(' ')

    throw new Error(
      error?.message || validationErrors || error?.title || `Request failed (${response.status}).`
    )
  }

  // Some successful requests do not return a response body.
  if (response.status === 204) {
    return null
  }

  // The QR endpoint returns a PNG rather than JSON.
  return responseType === 'blob' ? await response.blob() : await response.json()
}
