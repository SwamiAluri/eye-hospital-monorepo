import React from 'react';
import { View, Text } from 'react-native';
import { PageLayout } from '../components/PageLayout';
import { Card } from '../components/Card';
import { Alert } from '../components/Alert';
import { Loader } from '../components/Loader';

export const DashboardPage: React.FC<{ onNavigate: (route: string) => void; activeRoute: string }> = ({ onNavigate, activeRoute }) => {
  return (
    <PageLayout onNavigate={onNavigate} activeRoute={activeRoute}>
      <Text style={{ fontSize: 26, fontWeight: 'bold', color: '#6B7755', marginBottom: 18 }}>Welcome to Your Health Dashboard</Text>
      <Alert type="info">This is a sample info alert using the Olive & Beige theme.</Alert>
      <View style={{ gap: 16, marginTop: 16 }}>
        <Card>
          <Text style={{ fontSize: 18, fontWeight: '600', color: '#6B7755', marginBottom: 8 }}>Upcoming Appointments</Text>
          <Loader />
        </Card>
        <Card>
          <Text style={{ fontSize: 18, fontWeight: '600', color: '#6B7755', marginBottom: 8 }}>Recent Activity</Text>
          <Text style={{ color: '#6B7755' }}>No recent activity.</Text>
        </Card>
      </View>
    </PageLayout>
  );
};
