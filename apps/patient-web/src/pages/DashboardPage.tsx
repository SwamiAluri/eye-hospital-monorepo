import React from 'react';
import { PageLayout } from '../components/PageLayout';
import { Card } from '../components/Card';
import { Alert } from '../components/Alert';
import { Loader } from '../components/Loader';

export const DashboardPage: React.FC = () => {
  return (
    <PageLayout>
      <h1 className="text-3xl font-bold text-olive mb-6">Welcome to Your Health Dashboard</h1>
      <Alert type="info">This is a sample info alert using the Olive &amp; Beige theme.</Alert>
      <div className="grid grid-cols-1 md:grid-cols-2 gap-8 mt-8">
        <Card>
          <h2 className="text-xl font-semibold text-olive mb-2">Upcoming Appointments</h2>
          <Loader />
        </Card>
        <Card>
          <h2 className="text-xl font-semibold text-olive mb-2">Recent Activity</h2>
          <p className="text-olive">No recent activity.</p>
        </Card>
      </div>
    </PageLayout>
  );
};
