
import { useEffect, useState } from 'react'
import {
  Wheat,
  Factory,
  Package,
  Truck,
  Users,
  ClipboardCheck,
  CheckCircle,
  XCircle,
} from 'lucide-react'
import { useAuth } from '../context/useAuth.js'
import { USER_ROLES } from '../constants/userRoles.js'
import { apiRequest } from '../services/api.js'

// Define dashboard cards according to each user's role.
const dashboardCards = {
  [USER_ROLES.ADMINISTRATOR]: [
    { title: 'Raw Material Batches', endpoint: '/raw-materials', icon: Wheat },
    { title: 'Production Orders', endpoint: '/production-orders', icon: Factory },
    { title: 'Finished Products', endpoint: '/finished-products', icon: Package },
    { title: 'Shipments', endpoint: '/shipments', icon: Truck },
  ],

  [USER_ROLES.PRODUCTION_STAFF]: [
    { title: 'Suppliers', endpoint: '/suppliers', icon: Users },
    { title: 'Raw Material Batches', endpoint: '/raw-materials', icon: Wheat },
    { title: 'Production Orders', endpoint: '/production-orders', icon: Factory },
    { title: 'Finished Products', endpoint: '/finished-products', icon: Package },
  ],

  [USER_ROLES.QUALITY_CONTROL_STAFF]: [
    { title: 'Finished Products', endpoint: '/finished-products', icon: Package },
    { title: 'Quality Inspections', endpoint: '/quality-inspections', icon: ClipboardCheck },
    { title: 'Approved Batches', endpoint: '/finished-products', status: 'Approved', icon: CheckCircle },
    { title: 'Rejected Batches', endpoint: '/finished-products', status: 'Rejected', icon: XCircle },
  ],

  [USER_ROLES.SHIPMENT_STAFF]: [
    { title: 'Customers', endpoint: '/customers', icon: Users },
    { title: 'Finished Products', endpoint: '/finished-products', icon: Package },
    { title: 'Approved Batches', endpoint: '/finished-products', status: 'Approved', icon: CheckCircle },
    { title: 'Shipments', endpoint: '/shipments', icon: Truck },
  ],
}

export default function DashboardPage() {
  const { user, token } = useAuth()

  const [statistics, setStatistics] = useState({})
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  const cards = dashboardCards[user.role]

  // Load statistics only from endpoints allowed for the current role.
  useEffect(() => {
    let active = true

    async function loadStatistics() {
      setLoading(true)
      setError('')

      try {
        const roleCards = dashboardCards[user.role]

        // Avoid requesting the same endpoint more than once.
        const endpoints = [...new Set(
          roleCards.map((card) => card.endpoint)
        )]

        const responses = await Promise.all(
          endpoints.map(async (endpoint) => {
            const data = await apiRequest(endpoint, { token })
            return [endpoint, data]
          })
        )

        if (active) {
          setStatistics(Object.fromEntries(responses))
        }
      } catch (err) {
        if (active) {
          setError(err.message || 'Failed to load dashboard data.')
        }
      } finally {
        if (active) {
          setLoading(false)
        }
      }
    }

    loadStatistics()

    return () => {
      active = false
    }
  }, [token, user.role])

  // Count all records or records with the required status.
  function getCount(card) {
    const records = statistics[card.endpoint] || []

    if (card.status) {
      return records.filter(
        (record) => record.status === card.status
      ).length
    }

    return records.length
  }

  return (
    <div className="dashboard-page">
      <div className="page-header">
        <h1>Dashboard</h1>
        <p>Welcome, {user.name}</p>
      </div>

      {error && (
        <div className="dashboard-error" role="alert">
          {error}
        </div>
      )}

      <div className="dashboard-grid">
        {cards.map((card, index) => {
          const Icon = card.icon

          return (
            <div className="stat-card" key={card.title}>
              <div className={`stat-icon stat-color-${index}`}>
                <Icon size={24} />
              </div>

              <p>{card.title}</p>

              <h2>
                {loading ? '...' : error ? '—' : getCount(card)}
              </h2>
            </div>
          )
        })}
      </div>
    </div>
  )
}
