import React from 'react';
import { PageLayout } from '../components/PageLayout';
import { Navbar } from '../components/Navbar';
import { Sidebar } from '../components/Sidebar';
import { PatientConsentSummary } from './PatientConsentSummary';

const sidebarItems = [
  { label: 'Dashboard' },
  { label: 'Employees' },
  { label: 'Leave Requests' },
  { label: 'Consent Summary' },
  { label: 'Settings' },
];

export const HRDashboardPage: React.FC = () => (
  <PageLayout
    navbar={<Navbar title="HR Portal" />}
    sidebar={<Sidebar items={sidebarItems} />}
  >
    <h1 className="text-2xl font-bold text-olive-800 mb-6">Dashboard</h1>
    <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
      <PatientConsentSummary />
      {/* Other dashboard widgets here */}
    </div>
  </PageLayout>
);
