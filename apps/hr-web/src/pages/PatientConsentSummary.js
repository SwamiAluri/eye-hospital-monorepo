import { jsx as _jsx, jsxs as _jsxs } from "react/jsx-runtime";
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
export const PatientConsentSummary = () => (_jsxs("div", { children: [_jsx("h2", { className: "text-xl font-bold mb-4 text-olive-800", children: "Consent Status" }), _jsx("div", { className: "space-y-4", children: CONSENT_STATUS.map((consent) => (_jsx(Card, { children: _jsxs("div", { className: "flex justify-between items-center", children: [_jsxs("div", { children: [_jsx("span", { className: "font-semibold", children: consent.category }), _jsx("span", { className: `ml-2 px-2 py-1 rounded text-xs font-bold ${consent.status === 'granted' ? 'bg-green-100 text-green-800' :
                                        consent.status === 'revoked' ? 'bg-red-100 text-red-800' :
                                            'bg-yellow-100 text-yellow-800'}`, children: consent.status })] }), _jsxs("div", { className: "text-xs text-olive-700", children: ["Last updated: ", new Date(consent.lastUpdated).toLocaleString(), _jsx("br", {}), "Policy: ", consent.policyVersion] })] }) }, consent.category))) }), _jsx("div", { className: "mt-4", children: _jsx("a", { href: "/consent-history", className: "text-olive-700 underline text-sm", children: "View full consent history" }) })] }));
