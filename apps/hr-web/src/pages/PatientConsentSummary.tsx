import * as React from 'react';
import { Card } from '../components/Card';

// Example consent status data
const CONSENT_STATUS = [
  {
    category: 'Medical Record Sharing',
    status: 'granted',
    lastUpdated: '2025-09-01T10:15:00Z',
    policyVersion: 'v2.1',
  },
  {
    category: 'Research',
    status: 'revoked',
    lastUpdated: '2025-09-03T14:22:00Z',
    policyVersion: 'v2.1',
  },
  {
    category: 'Insurance',
    status: 'expired',
    lastUpdated: '2025-09-05T09:00:00Z',
    policyVersion: 'v2.0',
  },
];

export const PatientConsentSummary: React.FC = () => (
  <div>
    <h2 className="text-xl font-bold mb-4 text-olive-800">Consent Status</h2>
    <div className="space-y-4">
      {CONSENT_STATUS.map((consent) => (
        <Card key={consent.category}>
          <div className="flex justify-between items-center">
            <div>
              <span className="font-semibold">{consent.category}</span>
              <span className={`ml-2 px-2 py-1 rounded text-xs font-bold ${
                consent.status === 'granted' ? 'bg-green-100 text-green-800' :
                consent.status === 'revoked' ? 'bg-red-100 text-red-800' :
                'bg-yellow-100 text-yellow-800'
              }`}>
                {consent.status}
              </span>
            </div>
            <div className="text-xs text-olive-700">
              Last updated: {new Date(consent.lastUpdated).toLocaleString()}<br />
              Policy: {consent.policyVersion}
            </div>
          </div>
        </Card>
      ))}
    </div>
    <div className="mt-4">
      <a href="/consent-history" className="text-olive-700 underline text-sm">View full consent history</a>
    </div>
  </div>
);
