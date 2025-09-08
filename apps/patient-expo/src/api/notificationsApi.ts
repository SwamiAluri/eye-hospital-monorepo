// API for notifications (expo)
import axios from "axios";

const API_URL = "http://localhost:7071/api/notifications";

export async function getNotifications(token: string, filters: any = {}) {
  const params = new URLSearchParams(filters).toString();
  const res = await axios.get(`${API_URL}?${params}`, { headers: { Authorization: `Bearer ${token}` } });
  return res.data;
}

export async function markRead(notifId: string, token: string) {
  return axios.post(`${API_URL}/ack/${notifId}`, {}, { headers: { Authorization: `Bearer ${token}` } });
}

export async function dismissNotification(notifId: string, token: string) {
  // Optionally implement if supported by backend
  return axios.delete(`${API_URL}/${notifId}`, { headers: { Authorization: `Bearer ${token}` } });
}
