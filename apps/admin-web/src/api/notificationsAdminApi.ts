import axios from 'axios';

export async function getNotificationStats() {
  // Replace with your backend endpoint
  const res = await axios.get('/api/notifications/stats');
  return res.data;
}

export async function getFailedNotifications() {
  // Replace with your backend endpoint
  const res = await axios.get('/api/notifications/failed');
  return res.data.results || [];
}

export async function retryNotification(notifId: string) {
  // Replace with your backend endpoint
  await axios.post(`/api/notifications/${notifId}/retry`);
}
