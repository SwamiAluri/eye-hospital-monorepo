// Admin Dashboard Audit Log Page (scaffold)
import React, { useEffect, useState } from 'react';

export default function AuditLogAdmin() {
  const [logs, setLogs] = useState([]);
  const [filters, setFilters] = useState({ patient_id: '', entity_type: '', actor_id: '', actor_role: '', action: '', date_from: '', date_to: '' });
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(20);
  const [total, setTotal] = useState(0);
  const [selected, setSelected] = useState(null);
  const [exporting, setExporting] = useState(false);
  const [role, setRole] = useState('auditor'); // TODO: get from auth context

  useEffect(() => {
    fetch(`/audit?${new URLSearchParams({ ...filters, page: String(page), pageSize: String(pageSize) })}`)
      .then(res => res.json())
      .then(data => {
        setLogs(data.results || []);
        setTotal(data.total || 0);
      });
  }, [filters, page, pageSize]);

  const handleExport = async (type: 'csv' | 'pdf') => {
    setExporting(true);
    await fetch(`/audit/export?${new URLSearchParams(filters)}`);
    setExporting(false);
    // TODO: handle export job notification/download
  };

  return (
    <div>
      <h1>Audit Logs</h1>
      <div>
        {/* Filters */}
        {Object.keys(filters).map(key => (
          <input key={key} placeholder={key} value={filters[key]} onChange={e => setFilters(f => ({ ...f, [key]: e.target.value }))} />
        ))}
        <button onClick={() => setPage(1)}>Apply Filters</button>
      </div>
      <table>
        <thead>
          <tr>
            <th>AuditId</th><th>PatientId</th><th>ActorId</th><th>Role</th><th>Entity</th><th>Action</th><th>Date</th>
          </tr>
        </thead>
        <tbody>
          {logs.map((log: any) => (
            <tr key={log.auditId} onClick={() => setSelected(log)}>
              <td>{log.auditId}</td><td>{log.patientId}</td><td>{log.actorId}</td><td>{log.actorRole}</td><td>{log.entityType}</td><td>{log.action}</td><td>{log.createdAt}</td>
            </tr>
          ))}
        </tbody>
      </table>
      <div>
        Page: {page} / {Math.ceil(total / pageSize)}
        <button onClick={() => setPage(p => Math.max(1, p - 1))}>Prev</button>
        <button onClick={() => setPage(p => p + 1)}>Next</button>
      </div>
      <div>
        <button disabled={exporting || role !== 'auditor'} onClick={() => handleExport('csv')}>Export CSV</button>
        <button disabled={exporting || role !== 'auditor'} onClick={() => handleExport('pdf')}>Export PDF</button>
      </div>
      {selected && (
        <div>
          <h2>Preview</h2>
          <pre>{JSON.stringify(selected, null, 2)}</pre>
        </div>
      )}
    </div>
  );
}
