import React, { useState } from "react";
import { searchPatients } from "../api/patientApi";
import { useAuth } from "../hooks/useAuth";
import { ReadOnlyProfile } from "../components/ReadOnlyProfile";

export const StaffPatientViewPage: React.FC = () => {
  const { token, user } = useAuth();
  const [query, setQuery] = useState("");
  const [results, setResults] = useState<any[]>([]);
  const [selected, setSelected] = useState<any>(null);
  const [loading, setLoading] = useState(false);

  if (!user || (user.role !== "admin" && user.role !== "staff")) {
    return <div>Access denied.</div>;
  }

  const handleSearch = async () => {
    setLoading(true);
    setResults([]);
    setSelected(null);
    const res = await searchPatients(query, token);
    setResults(res);
    setLoading(false);
  };

  return (
    <div>
      <h2>Patient Search (Staff/Admin)</h2>
      <input value={query} onChange={e => setQuery(e.target.value)} placeholder="MRN, ID, Name, DOB, Email..." />
      <button onClick={handleSearch} disabled={loading}>Search</button>
      <ul>
        {results.map(p => (
          <li key={p.patientId}>
            <button onClick={() => setSelected(p)}>{p.name} ({p.MRN})</button>
          </li>
        ))}
      </ul>
      {selected && <ReadOnlyProfile profile={selected} />}
    </div>
  );
};
