import { useState } from "react";

// Placeholder for real auth logic
export function useAuth() {
  // In a real app, get user/token from context or secure storage
  const [user] = useState<any>({ role: "patient", patientId: "demo-id" });
  const [token] = useState<string>("demo-jwt-token");
  return { user, token };
}
