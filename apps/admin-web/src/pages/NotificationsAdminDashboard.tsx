import React, { useEffect, useState } from 'react';
import { View, Text, Button, Table, TableRow, TableCell } from 'react-native-web';
import { getNotificationStats, getFailedNotifications, retryNotification } from '../api/notificationsAdminApi';

export const NotificationsAdminDashboard: React.FC = () => {
  const [stats, setStats] = useState<any>({});
  const [failed, setFailed] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    setLoading(true);
    Promise.all([
      getNotificationStats(),
      getFailedNotifications()
    ]).then(([statsData, failedData]) => {
      setStats(statsData);
      setFailed(failedData);
      setLoading(false);
    });
  }, []);

  const handleRetry = async (notifId: string) => {
    await retryNotification(notifId);
    const failedData = await getFailedNotifications();
    setFailed(failedData);
  };

  if (loading) return <Text>Loading...</Text>;
  return (
    <View style={{ padding: 24 }}>
      <Text style={{ fontSize: 24, fontWeight: 'bold', marginBottom: 16 }}>Notifications Admin Dashboard</Text>
      <Text style={{ fontWeight: 'bold' }}>Queue Depth: {stats.queueDepth}</Text>
      <Text>Provider Status: {stats.providerStatus}</Text>
      <Text>Per-Channel Metrics:</Text>
      <View style={{ marginBottom: 24 }}>
        {stats.channelMetrics && Object.entries(stats.channelMetrics).map(([channel, metric]: any) => (
          <Text key={channel}>{channel}: {metric.sent} sent, {metric.failed} failed</Text>
        ))}
      </View>
      <Text style={{ fontWeight: 'bold', marginBottom: 8 }}>Failed Notifications</Text>
      <Table>
        <TableRow>
          <TableCell>ID</TableCell>
          <TableCell>User</TableCell>
          <TableCell>Status</TableCell>
          <TableCell>Action</TableCell>
        </TableRow>
        {failed.map(n => (
          <TableRow key={n.id}>
            <TableCell>{n.id}</TableCell>
            <TableCell>{n.user_id}</TableCell>
            <TableCell>{n.status}</TableCell>
            <TableCell><Button title="Retry" onPress={() => handleRetry(n.id)} /></TableCell>
          </TableRow>
        ))}
      </Table>
    </View>
  );
};
