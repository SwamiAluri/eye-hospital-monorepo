import axios from "axios";

const API_URL = "http://localhost:7071/api";

export async function getConsents(token: string) {
  const res = await axios.get(`${API_URL}/consent`, { headers: { Authorization: `Bearer ${token}` } });
  return res.data;
}

export async function grantConsent(category: string, notes: string, token: string) {
  const res = await axios.post(`${API_URL}/consent/grant`, { category, notes }, { headers: { Authorization: `Bearer ${token}` } });
  return res.data;
}

export async function revokeConsent(category: string, notes: string, token: string) {
  const res = await axios.post(`${API_URL}/consent/revoke`, { category, notes }, { headers: { Authorization: `Bearer ${token}` } });
  return res.data;
}

export async function getConsentHistory(token: string) {
  const res = await axios.get(`${API_URL}/consent/history`, { headers: { Authorization: `Bearer ${token}` } });
  return res.data;
}
