// Patient Portal Audit Log Page (scaffold)
import React, { useEffect, useState } from 'react';

export default function PatientAuditLog() {
  const [logs, setLogs] = useState([]);
  useEffect(() => {
    fetch('/audit?entity_type=auth,consent,billing,sos,report&actor_role=patient')
      .then(res => res.json())
      .then(data => setLogs(data.results || []));
  }, []);
  return (
    <div>
      <h1>My Audit Log</h1>
      <table>
        <thead>
          <tr>
            <th>Date</th><th>Action</th><th>Entity</th><th>Details</th>
          </tr>
        </thead>
        <tbody>
          {logs.map((log: any) => (
            <tr key={log.auditId}>
              <td>{log.createdAt}</td><td>{log.action}</td><td>{log.entityType}</td><td><pre>{JSON.stringify(log.details, null, 2)}</pre></td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
