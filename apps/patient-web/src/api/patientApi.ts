import axios from "axios";

const API_URL = process.env.REACT_APP_API_URL || "http://localhost:7071/api";

export async function getProfile(token: string) {
  const res = await axios.get(`${API_URL}/patients/me`, { headers: { Authorization: `Bearer ${token}` } });
  return res.data;
}

export async function updateProfile(profile: any, token: string) {
  const res = await axios.put(`${API_URL}/patients/${profile.patientId}`, profile, { headers: { Authorization: `Bearer ${token}` } });
  return res.data;
}

export async function searchPatients(query: string, token: string) {
  const res = await axios.get(`${API_URL}/patients/search?q=${encodeURIComponent(query)}`, { headers: { Authorization: `Bearer ${token}` } });
  return res.data;
}
