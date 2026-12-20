import { useState } from 'react'
import { useLocation } from 'react-router-dom'
import { Bell } from 'lucide-react'
import { ModuleMessage } from './ModuleTable.jsx'
import { formatTimestamp, useModuleAction, useModuleList } from '../context/moduleData.js'
import { useAuth } from '../context/useAuth.js'
import { apiRequest } from '../services/api.js'

export default function Notifications() {
  const { token } = useAuth()
  const { key } = useLocation()
  const [openOn, setOpenOn] = useState(null)
  const notifications = useModuleList('/notifications', key)
  const action = useModuleAction()
  const open = openOn === key
  const unread = notifications.records.filter((item) => !item.isRead).length

  async function markRead(id) {
    await action.run(async () => {
      // The authenticated API checks ownership before changing the read status.
      await apiRequest(`/notifications/${id}/read`, { method: 'PUT', token })
      notifications.setRecords((records) => records.map((item) => item.id === id ? { ...item, isRead: true } : item))
      notifications.reload()
    }, 'Notification marked as read.')
  }

  return (
    <div className="notification-menu" onKeyDown={(event) => {
      if (event.key === 'Escape' && open) {
        setOpenOn(null)
        event.currentTarget.querySelector('button').focus()
      }
    }}>
      <button className="notification-toggle" type="button" aria-expanded={open} aria-controls="navbar-notifications"
        aria-label={`Notifications, ${unread} unread`} onClick={() => {
          setOpenOn(open ? null : key)
          if (!open && !action.busy) notifications.reload()
        }}>
        <Bell size={21} aria-hidden="true" />
        {unread > 0 && <span className="notification-count" aria-hidden="true">{unread}</span>}
      </button>
      <section className="notification-panel module-panel" id="navbar-notifications" aria-label="Notifications"
        aria-busy={notifications.loading} hidden={!open}>
        <h2>Notifications</h2>
        <ModuleMessage error={notifications.error || action.error} success={action.success} />
        {notifications.loading && <p role="status">Loading notifications...</p>}
        {!notifications.loading && !notifications.error && notifications.records.length === 0 && <p>No notifications.</p>}
        {notifications.records.length > 0 && (
          <ul className="notification-list">
            {notifications.records.map((item) => (
              <li key={item.id}>
                <p>{item.message}</p>
                <time dateTime={item.createdAt}>{formatTimestamp(item.createdAt)}</time>
                {item.isRead ? <span>Read</span> : (
                  <button className="module-button" disabled={action.busy || notifications.loading} onClick={() => markRead(item.id)}>
                    Mark as Read
                  </button>
                )}
              </li>
            ))}
          </ul>
        )}
      </section>
    </div>
  )
}
