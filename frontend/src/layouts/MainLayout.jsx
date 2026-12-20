
import { NavLink, Outlet } from 'react-router-dom'
import {
  Wheat,
  LayoutDashboard,
  Users,
  Truck,
  Package,
  Factory,
  ClipboardCheck,
  Contact,
  Search,
  MessageSquare,
  History,
  LogOut,
  UserCircle,
} from 'lucide-react'
import Notifications from '../components/Notifications.jsx'
import { useAuth } from '../context/useAuth.js'
import { USER_ROLES } from '../constants/userRoles.js'

const {
  ADMINISTRATOR,
  PRODUCTION_STAFF,
  QUALITY_CONTROL_STAFF,
  SHIPMENT_STAFF,
} = USER_ROLES

const allRoles = Object.values(USER_ROLES)

// Define menu items and the roles allowed to access them.
const menuItems = [
  {
    name: 'Dashboard',
    path: '/dashboard',
    icon: LayoutDashboard,
    roles: allRoles,
  },
  {
    name: 'Users',
    path: '/users',
    icon: Users,
    roles: [ADMINISTRATOR],
  },
  {
    name: 'Suppliers',
    path: '/suppliers',
    icon: Truck,
    roles: [ADMINISTRATOR, PRODUCTION_STAFF],
  },
  {
    name: 'Raw Materials',
    path: '/raw-materials',
    icon: Wheat,
    roles: [ADMINISTRATOR, PRODUCTION_STAFF],
  },
  {
    name: 'Production',
    path: '/production',
    icon: Factory,
    roles: [ADMINISTRATOR, PRODUCTION_STAFF],
  },
  {
    name: 'Finished Products',
    path: '/finished-products',
    icon: Package,
    roles: allRoles,
  },
  {
    name: 'Quality Control',
    path: '/quality-control',
    icon: ClipboardCheck,
    roles: [ADMINISTRATOR, QUALITY_CONTROL_STAFF],
  },
  {
    name: 'Customers',
    path: '/customers',
    icon: Contact,
    roles: [ADMINISTRATOR, SHIPMENT_STAFF],
  },
  {
    name: 'Shipments',
    path: '/shipments',
    icon: Truck,
    roles: [ADMINISTRATOR, SHIPMENT_STAFF],
  },
  {
    name: 'Traceability',
    path: '/traceability',
    icon: Search,
    roles: allRoles,
  },
  {
    name: 'Complaints',
    path: '/complaints',
    icon: MessageSquare,
    roles: allRoles,
  },
  {
    name: 'Correction History',
    path: '/correction-history',
    icon: History,
    roles: [ADMINISTRATOR],
  },
]

export default function MainLayout() {
  const { user, logout } = useAuth()

  // Show only the menu items available to the current user's role.
  const visibleItems = menuItems.filter(
    (item) => item.roles.includes(user.role)
  )

  // End the current session and return to the login page.
  async function handleLogout() {
    try {
      await logout()
    } catch (error) {
      console.error('Logout request failed:', error.message)
    }
  }

  return (
    <div className="app-layout">
      <aside className="sidebar">
        <div className="sidebar-brand">
          <Wheat size={28} />
          <h2>BatchTrace</h2>
        </div>

        <p className="sidebar-label">MAIN MENU</p>

        <nav className="sidebar-menu">
          {visibleItems.map((item) => {
            const Icon = item.icon

            return (
              <NavLink
                key={item.path}
                to={item.path}
                aria-label={item.name}
                className={({ isActive }) =>
                  `sidebar-link ${isActive ? 'active' : ''}`
                }
              >
                <Icon size={19} />
                <span>{item.name}</span>
              </NavLink>
            )
          })}
        </nav>

        <div className="sidebar-bottom">
          <button
            className="logout-button"
            aria-label="Logout"
            onClick={handleLogout}
          >
            <LogOut size={19} />
            <span>Logout</span>
          </button>
        </div>
      </aside>

      <div className="main-area">
        <header className="topbar">
          <h3>BatchTrace Management System</h3>

          <div className="topbar-actions">
            <Notifications key={user.userId} />

            <div className="user-info">
              <UserCircle size={34} />

              <div>
                <strong>{user.name}</strong>
                <span>{user.role}</span>
              </div>
            </div>
          </div>
        </header>

        {/* Display the content of the selected page. */}
        <main className="main-content">
          <Outlet />
        </main>
      </div>
    </div>
  )
}
