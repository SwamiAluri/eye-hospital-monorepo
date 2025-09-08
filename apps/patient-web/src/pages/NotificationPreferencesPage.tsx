// Notification Preferences Page (scaffold)
import React, { useEffect, useState } from 'react';
import { getPreferences, savePreferences } from '../api/notificationPreferencesApi';

const NOTIF_CATEGORIES = [
  { key: 'appointment', label: 'Appointment Reminders' },
  { key: 'prescriptions', label: 'Prescriptions' },
  { key: 'billing', label: 'Billing' },
  { key: 'critical', label: 'Critical Alerts' },
  { key: 'marketing', label: 'Marketing' },
];
const CHANNELS = ['sms', 'email', 'whatsapp', 'ivr', 'push', 'inapp'];

export default function NotificationPreferencesPage() {
  const [prefs, setPrefs] = useState<any>({ preferred_channels: {}, quiet_hours: { start: '', end: '' }, language: '', dnd: false, optin: {}, legal: {} });
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const token = '';

  useEffect(() => {
    getPreferences(token).then(data => {
      setPrefs(data);
      setLoading(false);
    });
  }, []);

  const handleChannelChange = (cat: string, channel: string) => {
    setPrefs((p: any) => ({ ...p, preferred_channels: { ...p.preferred_channels, [cat]: { ...(p.preferred_channels?.[cat] || {}), [channel]: !(p.preferred_channels?.[cat]?.[channel]) } } }));
  };
  const handleOptinChange = (cat: string) => {
    setPrefs((p: any) => ({ ...p, optin: { ...p.optin, [cat]: !p.optin?.[cat] } }));
  };
  const handleLegalChange = (cat: string) => {
    setPrefs((p: any) => ({ ...p, legal: { ...p.legal, [cat]: !p.legal?.[cat] } }));
  };
  const handleSave = async () => {
    setSaving(true);
    await savePreferences(prefs, token);
    setSaving(false);
  };

  if (loading) return <div>Loading...</div>;
  return (
    <div>
      <h1>Notification Preferences</h1>
      <form onSubmit={e => { e.preventDefault(); handleSave(); }}>
        <table>
          <thead>
            <tr><th>Category</th>{CHANNELS.map(ch => <th key={ch}>{ch.toUpperCase()}</th>)}<th>Opt-in</th><th>Legal</th></tr>
          </thead>
          <tbody>
            {NOTIF_CATEGORIES.map(cat => (
              <tr key={cat.key}>
                <td>{cat.label}</td>
                {CHANNELS.map(ch => (
                  <td key={ch}><input type="checkbox" checked={!!prefs.preferred_channels?.[cat.key]?.[ch]} onChange={() => handleChannelChange(cat.key, ch)} /></td>
                ))}
                <td><input type="checkbox" checked={!!prefs.optin?.[cat.key]} onChange={() => handleOptinChange(cat.key)} /></td>
                <td><input type="checkbox" checked={!!prefs.legal?.[cat.key]} onChange={() => handleLegalChange(cat.key)} /></td>
              </tr>
            ))}
          </tbody>
        </table>
        <div>
          <label>Quiet Hours Start: <input type="time" value={prefs.quiet_hours?.start || ''} onChange={e => setPrefs((p: any) => ({ ...p, quiet_hours: { ...p.quiet_hours, start: e.target.value } }))} /></label>
          <label>End: <input type="time" value={prefs.quiet_hours?.end || ''} onChange={e => setPrefs((p: any) => ({ ...p, quiet_hours: { ...p.quiet_hours, end: e.target.value } }))} /></label>
          <label><input type="checkbox" checked={!!prefs.dnd} onChange={e => setPrefs((p: any) => ({ ...p, dnd: !p.dnd }))} /> Do Not Disturb</label>
        </div>
        <div>
          <label>Language/Localization: <input value={prefs.language || ''} onChange={e => setPrefs((p: any) => ({ ...p, language: e.target.value }))} /></label>
        </div>
        <button type="submit" disabled={saving}>{saving ? 'Saving...' : 'Save Preferences'}</button>
      </form>
    </div>
  );
}
