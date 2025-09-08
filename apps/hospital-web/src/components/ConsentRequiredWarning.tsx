import * as React from 'react';
import { Alert } from '../components/Alert.js';

export const ConsentRequiredWarning: React.FC<{ onAcknowledge?: () => void }> = ({ onAcknowledge }) => (
  <Alert type="warning">
    <div className="flex flex-col gap-2">
      <span className="font-semibold">Consent Required</span>
      <span>
        You must have valid patient consent for this action. Please check the patient's consent status and history before proceeding.
      </span>
      {onAcknowledge && (
        <button
          className="bg-olive-600 text-beige-50 px-3 py-1 rounded mt-2 self-start"
          onClick={onAcknowledge}
        >
          Acknowledge
        </button>
      )}
    </div>
  </Alert>
);
