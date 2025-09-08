import React, { useState } from 'react';
import { Card } from '../components/Card';
import { Button } from '../components/Button';
import { Input } from '../components/Input';
import { Alert } from '../components/Alert';

// Example consent categories
const CONSENT_CATEGORIES = [
  {
    key: 'medical_records',
    label: 'Medical Record Sharing',
    description: 'Allow sharing of your medical records with other providers.'
  },
  {
    key: 'research',
    label: 'Research',
    description: 'Allow your data to be used for research purposes.'
  },
  {
    key: 'insurance',
    label: 'Insurance',
    description: 'Allow sharing of your data with insurance companies.'
  }
];

export const ConsentManagementPage: React.FC = () => {
  const [consents, setConsents] = useState<Record<string, 'granted' | 'revoked' | 'expired'>>({
    medical_records: 'granted',
    research: 'revoked',
    insurance: 'expired',
  });
  const [selected, setSelected] = useState<string | null>(null);
  const [showModal, setShowModal] = useState(false);
  const [pendingStatus, setPendingStatus] = useState<'granted' | 'revoked' | null>(null);
  const [notes, setNotes] = useState('');

  const handleToggle = (category: string, status: 'granted' | 'revoked') => {
    setSelected(category);
    setPendingStatus(status);
    setShowModal(true);
  };

  const confirmToggle = () => {
    if (selected && pendingStatus) {
      setConsents((prev: Record<string, 'granted' | 'revoked' | 'expired'>) => ({ ...prev, [selected]: pendingStatus }));
      setShowModal(false);
      setNotes('');
    }
  };

  return (
    <div>
      <h1 className="text-2xl font-bold mb-6 text-olive-800">Consent Management</h1>
      <div className="grid gap-6 md:grid-cols-2">
        {CONSENT_CATEGORIES.map((cat) => (
          <Card key={cat.key}>
            <div className="flex justify-between items-center mb-2">
              <div>
                <h2 className="font-semibold text-lg">{cat.label}</h2>
                <p className="text-sm text-olive-700">{cat.description}</p>
              </div>
              <div>
                <span className={`px-2 py-1 rounded text-xs font-bold ${
                  consents[cat.key] === 'granted' ? 'bg-green-100 text-green-800' :
                  consents[cat.key] === 'revoked' ? 'bg-red-100 text-red-800' :
                  'bg-yellow-100 text-yellow-800'
                }`}>
                  {consents[cat.key]}
                </span>
              </div>
            </div>
            <div className="flex gap-2 mt-2">
              <Button
                variant="primary"
                onClick={() => handleToggle(cat.key, consents[cat.key] === 'granted' ? 'revoked' : 'granted')}
              >
                {consents[cat.key] === 'granted' ? 'Revoke' : 'Grant'} Consent
              </Button>
            </div>
          </Card>
        ))}
      </div>
      {/* Confirmation Modal */}
      {showModal && (
        <div className="fixed inset-0 bg-black bg-opacity-30 flex items-center justify-center z-50">
          <div className="bg-white rounded-lg shadow-lg p-8 max-w-md w-full">
            <h2 className="text-lg font-bold mb-2">Confirm Consent Change</h2>
            <p className="mb-4">
              Are you sure you want to {pendingStatus} consent for <b>{selected && CONSENT_CATEGORIES.find(c => c.key === selected)?.label}</b>?
            </p>
            <Input
              label="Optional Notes"
              value={notes}
              onChange={(e: React.ChangeEvent<HTMLInputElement>) => setNotes(e.target.value)}
              placeholder="Add notes about this consent change (optional)"
            />
            <div className="flex gap-2 mt-4">
              <Button variant="primary" onClick={confirmToggle}>Confirm</Button>
              <Button variant="secondary" onClick={() => setShowModal(false)}>Cancel</Button>
            </div>
          </div>
        </div>
      )}
      <div className="mt-8">
        <Alert type="info">
          <b>Note:</b> All consent changes are recorded with timestamp, device, and policy version. You can view your full consent history in the Consent History tab.
        </Alert>
      </div>
    </div>
  );
};
