import React, { useState } from "react";
import { searchPatients } from "../api/patientApi";
import { useAuth } from "../hooks/useAuth";

export const PatientSearchPage: React.FC = () => {
  const { token, user } = useAuth();
  const [query, setQuery] = useState("");
  const [results, setResults] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  if (!user || (user.role !== "admin" && user.role !== "staff")) {
    return <div>Access denied.</div>;
  }

  const handleSearch = async () => {
    setLoading(true);
    setResults([]);
    const res = await searchPatients(query, token);
    setResults(res);
    setLoading(false);
  };

  return (
    <div>
      <h2>Patient Search</h2>
      <input value={query} onChange={e => setQuery(e.target.value)} placeholder="MRN, ID, Name, DOB, Email..." />
      <button onClick={handleSearch} disabled={loading}>Search</button>
      <ul>
        {results.map(p => (
          <li key={p.patientId}>
            {p.name} ({p.MRN}) - {p.email} - {p.DOB}
            <pre>{JSON.stringify(p, null, 2)}</pre>
          </li>
        ))}
      </ul>
    </div>
  );
};
