
import { Routes, Route, Navigate } from 'react-router-dom'
import { useAuth } from './context/useAuth.js'
import ProtectedRoute from './components/ProtectedRoute.jsx'
import MainLayout from './layouts/MainLayout.jsx'
import LoginPage from './pages/LoginPage.jsx'
import DashboardPage from './pages/DashboardPage.jsx'
import UsersPage from './pages/UsersPage.jsx'
import SuppliersPage from './pages/SuppliersPage.jsx'
import RawMaterialsPage from './pages/RawMaterialsPage.jsx'
import ProductionPage from './pages/ProductionPage.jsx'
import FinishedProductsPage from './pages/FinishedProductsPage.jsx'
import QualityControlPage from './pages/QualityControlPage.jsx'
import CustomersPage from './pages/CustomersPage.jsx'
import ShipmentsPage from './pages/ShipmentsPage.jsx'
import TraceabilityPage from './pages/TraceabilityPage.jsx'
import ComplaintsPage from './pages/ComplaintsPage.jsx'
import CorrectionHistoryPage from './pages/CorrectionHistoryPage.jsx'
import { USER_ROLES } from './constants/userRoles.js'
import './App.css'

const { ADMINISTRATOR, PRODUCTION_STAFF, QUALITY_CONTROL_STAFF, SHIPMENT_STAFF } = USER_ROLES

// Role restrictions mirror the API's read permissions for each page.
const restrictedPages = [
  ['/users', UsersPage, [ADMINISTRATOR]],
  ['/suppliers', SuppliersPage, [ADMINISTRATOR, PRODUCTION_STAFF]],
  ['/raw-materials', RawMaterialsPage, [ADMINISTRATOR, PRODUCTION_STAFF]],
  ['/production', ProductionPage, [ADMINISTRATOR, PRODUCTION_STAFF]],
  ['/quality-control', QualityControlPage, [ADMINISTRATOR, QUALITY_CONTROL_STAFF]],
  ['/customers', CustomersPage, [ADMINISTRATOR, SHIPMENT_STAFF]],
  ['/shipments', ShipmentsPage, [ADMINISTRATOR, SHIPMENT_STAFF]],
  ['/correction-history', CorrectionHistoryPage, [ADMINISTRATOR]],
]

function App() {
  const { isAuthenticated, loading } = useAuth()

  // Wait until the saved session has been validated.
  if (loading) {
    return <p>Loading...</p>
  }

  return (
    <Routes>
      <Route
        path="/"
        element={<Navigate to="/dashboard" replace />}
      />

      {/* Prevent authenticated users from opening the login page. */}
      <Route
        path="/login"
        element={
          isAuthenticated
            ? <Navigate to="/dashboard" replace />
            : <LoginPage />
        }
      />

      {/* All protected pages share the same application layout. */}
      <Route
        element={
          <ProtectedRoute>
            <MainLayout />
          </ProtectedRoute>
        }
      >
        <Route
          path="/dashboard"
          element={<DashboardPage />}
        />
        {restrictedPages.map(([path, Page, roles]) => (
          <Route key={path} path={path} element={
            <ProtectedRoute allowedRoles={roles}><Page /></ProtectedRoute>
          } />
        ))}
        <Route path="/finished-products" element={<FinishedProductsPage />} />
        <Route path="/traceability" element={<TraceabilityPage />} />
        <Route path="/complaints" element={<ComplaintsPage />} />
      </Route>

      {/* Redirect unknown URLs to the dashboard. */}
      <Route
        path="*"
        element={<Navigate to="/dashboard" replace />}
      />
    </Routes>
  )
}

export default App
