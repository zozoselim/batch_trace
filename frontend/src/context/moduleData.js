import { useEffect, useState } from 'react'
import { useAuth } from './useAuth.js'
import { apiRequest } from '../services/api.js'

// Fetch a protected list when its page opens or when a mutation requires fresh data.
export function useModuleList(endpoint, refreshKey) {
  const { token } = useAuth()
  const [records, setRecords] = useState([])
  const [loading, setLoading] = useState(Boolean(endpoint))
  const [error, setError] = useState('')
  const [version, setVersion] = useState(0)

  useEffect(() => {
    if (!endpoint) return
    const controller = new AbortController()

    async function load() {
      try {
        const data = await apiRequest(endpoint, { token, signal: controller.signal })
        if (!controller.signal.aborted) {
          setRecords(data)
          setError('')
        }
      } catch (err) {
        if (!controller.signal.aborted) setError(err.message)
      } finally {
        if (!controller.signal.aborted) setLoading(false)
      }
    }

    load()
    return () => controller.abort()
  }, [endpoint, token, version, refreshKey])

  function reload() {
    setLoading(true)
    setError('')
    setVersion((current) => current + 1)
  }

  return { records, setRecords, loading, error, reload }
}

export function useModuleAction() {
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')

  async function run(action, message) {
    setError('')
    setSuccess('')
    setBusy(true)
    try {
      await action()
      setSuccess(message)
    } catch (err) {
      setError(err.message)
    } finally {
      setBusy(false)
    }
  }

  return { busy, error, success, run }
}

export function dateOnly(value) {
  return value.split('T')[0]
}


// SQLite may return UTC timestamps without a timezone suffix.
export function formatTimestamp(value) {
  const iso = /(?:Z|[+-]\d{2}:\d{2})$/i.test(value) ? value : value + 'Z'
  return new Date(iso).toLocaleString('en-GB')
}
