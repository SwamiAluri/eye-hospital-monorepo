// In-portal Notifications Panel (Web)
import React, { useEffect, useState } from 'react';
import { getNotifications, markRead, dismissNotification } from '../api/notificationsApi';

export default function NotificationsPanel() {
  const [notifs, setNotifs] = useState<any[]>([]);
  const [filters, setFilters] = useState({ unread: true, channel: '', days: 7 });
  const [loading, setLoading] = useState(true);
  const token = '';

  useEffect(() => {
    setLoading(true);
    getNotifications(token, filters).then(data => {
      setNotifs(data.results || []);
      setLoading(false);
    });
  }, [filters]);

  const handleMarkRead = async (id: string) => {
    await markRead(id, token);
    setNotifs(n => n.map(x => x.notif_id === id ? { ...x, status: 'read' } : x));
  };
  const handleDismiss = async (id: string) => {
    await dismissNotification(id, token);
    setNotifs(n => n.filter(x => x.notif_id !== id));
  };

  if (loading) return <div>Loading...</div>;
  return (
    <div>
      <h2>Notifications</h2>
      <div>
        <label><input type="checkbox" checked={filters.unread} onChange={e => setFilters(f => ({ ...f, unread: e.target.checked }))} /> Unread</label>
        <label>Channel:
          <select value={filters.channel} onChange={e => setFilters(f => ({ ...f, channel: e.target.value }))}>
            <option value="">All</option>
            <option value="sms">SMS</option>
            <option value="email">Email</option>
            <option value="whatsapp">WhatsApp</option>
            <option value="push">Push</option>
            <option value="inapp">In-App</option>
          </select>
        </label>
        <label>Last
          <select value={filters.days} onChange={e => setFilters(f => ({ ...f, days: Number(e.target.value) }))}>
            <option value={7}>7</option>
            <option value={30}>30</option>
            <option value={90}>90</option>
          </select> days</label>
      </div>
      <ul>
        {notifs.map(n => (
          <li key={n.notif_id} style={{ background: n.status === 'unread' ? '#ffe' : '#fff', margin: 8, padding: 8, border: '1px solid #ccc' }}>
            <b>{n.type.toUpperCase()}</b> [{n.channel}] - {n.content?.title || n.template_key}
            <span style={{ marginLeft: 8, color: n.status === 'failed' ? 'red' : n.status === 'delivered' ? 'green' : '#888' }}>{n.status}</span>
            <button onClick={() => handleMarkRead(n.notif_id)} disabled={n.status === 'read'}>Mark Read</button>
            <button onClick={() => handleDismiss(n.notif_id)}>Dismiss</button>
            <button onClick={() => alert(JSON.stringify(n, null, 2))}>View Details</button>
          </li>
        ))}
      </ul>
      {notifs.length === 0 && <div>No notifications found.</div>}
    </div>
  );
}
