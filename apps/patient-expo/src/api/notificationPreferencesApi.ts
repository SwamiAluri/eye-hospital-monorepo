// API for notification preferences (expo)
import axios from "axios";

const API_URL = "http://localhost:7071/api/notifications/preferences";

export async function getPreferences(token: string) {
  const res = await axios.get(API_URL, { headers: { Authorization: `Bearer ${token}` } });
  return res.data;
}

export async function savePreferences(prefs: any, token: string) {
  const res = await axios.put(API_URL, prefs, { headers: { Authorization: `Bearer ${token}` } });
  return res.data;
}
