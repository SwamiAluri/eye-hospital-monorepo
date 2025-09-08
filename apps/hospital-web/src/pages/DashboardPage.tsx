import React from 'react';
import { Navbar } from '../components/Navbar.js';
import { Sidebar } from '../components/Sidebar.js';
import { PageLayout } from '../components/PageLayout.js';
import { Card } from '../components/Card.js';
import { Button } from '../components/Button.js';

const sidebarItems = [
  { label: 'Dashboard' },
  { label: 'Patients' },
  { label: 'Appointments' },
  { label: 'Settings' },
];

export const DashboardPage: React.FC = () => (
  <PageLayout
    navbar={<Navbar title="Hospital Portal" />}
    sidebar={<Sidebar items={sidebarItems} />}
  >
    <h1 className="text-2xl font-bold text-olive-800 mb-6">Dashboard</h1>
    <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
      <Card>
        <h2 className="font-semibold text-lg mb-2">Welcome</h2>
        <p>This is your hospital dashboard. Use the sidebar to navigate.</p>
        <Button className="mt-4">Get Started</Button>
      </Card>
      <Card>
        <h2 className="font-semibold text-lg mb-2">Quick Stats</h2>
        <ul className="list-disc pl-5">
          <li>Patients: 120</li>
          <li>Appointments: 34</li>
        </ul>
      </Card>
    </div>
  </PageLayout>
);
