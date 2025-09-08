import axios from "axios";

const API_URL = "http://localhost:7071/api";

export async function getAuditLogs(token: string) {
  const res = await axios.get(`${API_URL}/audit`, { headers: { Authorization: `Bearer ${token}` } });
  return res.data;
}
