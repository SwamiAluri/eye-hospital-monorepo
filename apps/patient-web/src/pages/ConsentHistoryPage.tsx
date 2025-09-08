import React, { useState } from 'react';
import { Card } from '../components/Card';
import { Input } from '../components/Input';

// Example consent history data
const CONSENT_HISTORY = [
  {
    id: 1,
    category: 'Medical Record Sharing',
    action: 'granted',
    actor: 'Patient',
    timestamp: '2025-09-01T10:15:00Z',
    ip: '192.168.1.10',
    device: 'Chrome on Windows',
    policyVersion: 'v2.1',
    notes: 'Initial consent',
  },
  {
    id: 2,
    category: 'Research',
    action: 'revoked',
    actor: 'Patient',
    timestamp: '2025-09-03T14:22:00Z',
    ip: '192.168.1.10',
    device: 'Chrome on Windows',
    policyVersion: 'v2.1',
    notes: 'Changed mind',
  },
  {
    id: 3,
    category: 'Insurance',
    action: 'granted',
    actor: 'Staff',
    timestamp: '2025-09-05T09:00:00Z',
    ip: '10.0.0.5',
    device: 'Edge on Windows',
    policyVersion: 'v2.0',
    notes: 'Consent for claim',
  },
];

export const ConsentHistoryPage: React.FC = () => {
  const [filter, setFilter] = useState<{ category: string; status: string; date: string }>({
    category: '',
    status: '',
    date: '',
  });

  const filtered = CONSENT_HISTORY.filter(entry =>
    (!filter.category || entry.category === filter.category) &&
    (!filter.status || entry.action === filter.status) &&
    (!filter.date || entry.timestamp.startsWith(filter.date))
  );

  return (
    <div>
      <h1 className="text-2xl font-bold mb-6 text-olive-800">Consent History</h1>
      <Card className="mb-6">
        <div className="flex flex-wrap gap-4">
          <Input
            label="Category"
            value={filter.category}
            onChange={(e: React.ChangeEvent<HTMLInputElement>) => setFilter((f: { category: string; status: string; date: string }) => ({ ...f, category: e.target.value }))}
            placeholder="e.g. Medical Record Sharing"
          />
          <Input
            label="Status"
            value={filter.status}
            onChange={(e: React.ChangeEvent<HTMLInputElement>) => setFilter((f: { category: string; status: string; date: string }) => ({ ...f, status: e.target.value }))}
            placeholder="granted/revoked"
          />
          <Input
            label="Date"
            value={filter.date}
            onChange={(e: React.ChangeEvent<HTMLInputElement>) => setFilter((f: { category: string; status: string; date: string }) => ({ ...f, date: e.target.value }))}
            placeholder="YYYY-MM-DD"
            type="date"
          />
        </div>
      </Card>
      <div className="space-y-4">
        {filtered.length === 0 && <div className="text-olive-700">No consent history found for selected filters.</div>}
        {filtered.map(entry => (
          <Card key={entry.id}>
            <div className="flex justify-between items-center mb-2">
              <div>
                <span className="font-semibold">{entry.category}</span>
                <span className={`ml-2 px-2 py-1 rounded text-xs font-bold ${
                  entry.action === 'granted' ? 'bg-green-100 text-green-800' : 'bg-red-100 text-red-800'
                }`}>
                  {entry.action}
                </span>
              </div>
              <div className="text-xs text-olive-700">{new Date(entry.timestamp).toLocaleString()}</div>
            </div>
            <div className="text-sm text-olive-900 mb-1">Actor: {entry.actor} | Device: {entry.device} | IP: {entry.ip}</div>
            <div className="text-xs text-olive-700 mb-1">Policy Version: {entry.policyVersion}</div>
            {entry.notes && <div className="text-xs text-olive-700">Notes: {entry.notes}</div>}
          </Card>
        ))}
      </div>
    </div>
  );
};
