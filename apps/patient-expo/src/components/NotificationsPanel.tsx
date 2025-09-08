// In-app Notifications Panel (Expo)
import React, { useEffect, useState } from 'react';
import { View, Text, Button, Switch, ScrollView } from 'react-native';
import { getNotifications, markRead, dismissNotification } from '../api/notificationsApi';
import * as Notifications from 'expo-notifications'; // Uncomment and configure for push

export const NotificationsPanel: React.FC = () => {
  const [notifs, setNotifs] = useState<any[]>([]);
  const [filters, setFilters] = useState({ unread: true, channel: '', days: 7 });
  const [loading, setLoading] = useState(true);
  const [pushToken, setPushToken] = useState<string | null>(null); // For push integration
  const token = '';

  useEffect(() => {
    setLoading(true);
    getNotifications(token, filters).then(data => {
      setNotifs(data.results || []);
      setLoading(false);
    });
    // Enable push integration
    Notifications.requestPermissionsAsync().then(status => {
      if (status.granted) Notifications.getExpoPushTokenAsync().then(t => setPushToken(t.data));
    });
  }, [filters]);

  const handleMarkRead = async (id: string) => {
    await markRead(id, token);
    setNotifs(n => n.map(x => x.notif_id === id ? { ...x, status: 'read' } : x));
  };
  const handleDismiss = async (id: string) => {
    await dismissNotification(id, token);
    setNotifs(n => n.filter(x => x.notif_id !== id));
  };

  if (loading) return <View><Text>Loading...</Text></View>;
  return (
    <ScrollView style={{ padding: 16 }}>
      <Text style={{ fontSize: 20, fontWeight: 'bold', marginBottom: 12 }}>Notifications</Text>
      <View style={{ flexDirection: 'row', alignItems: 'center', marginBottom: 8 }}>
        <Text>Unread</Text>
        <Switch value={filters.unread} onValueChange={v => setFilters(f => ({ ...f, unread: v }))} />
        <Text>Channel:</Text>
        <Button title="All" onPress={() => setFilters(f => ({ ...f, channel: '' }))} />
        <Button title="SMS" onPress={() => setFilters(f => ({ ...f, channel: 'sms' }))} />
        <Button title="Email" onPress={() => setFilters(f => ({ ...f, channel: 'email' }))} />
        <Button title="WhatsApp" onPress={() => setFilters(f => ({ ...f, channel: 'whatsapp' }))} />
        <Button title="Push" onPress={() => setFilters(f => ({ ...f, channel: 'push' }))} />
        <Button title="In-App" onPress={() => setFilters(f => ({ ...f, channel: 'inapp' }))} />
        <Text>Last</Text>
        <Button title="7d" onPress={() => setFilters(f => ({ ...f, days: 7 }))} />
        <Button title="30d" onPress={() => setFilters(f => ({ ...f, days: 30 }))} />
        <Button title="90d" onPress={() => setFilters(f => ({ ...f, days: 90 }))} />
      </View>
      {notifs.map(n => (
        <View key={n.notif_id} style={{ backgroundColor: n.status === 'unread' ? '#ffe' : '#fff', margin: 8, padding: 8, borderWidth: 1, borderColor: '#ccc' }}>
          <Text style={{ fontWeight: 'bold' }}>{n.type.toUpperCase()} [{n.channel}]</Text>
          <Text>{n.content?.title || n.template_key}</Text>
          <Text style={{ color: n.status === 'failed' ? 'red' : n.status === 'delivered' ? 'green' : '#888' }}>{n.status}</Text>
          <Button title="Mark Read" onPress={() => handleMarkRead(n.notif_id)} disabled={n.status === 'read'} />
          <Button title="Dismiss" onPress={() => handleDismiss(n.notif_id)} />
          <Button title="View Details" onPress={() => alert(JSON.stringify(n, null, 2))} />
        </View>
      ))}
      {notifs.length === 0 && <Text>No notifications found.</Text>}
      {/* Show push token for debugging */}
      {pushToken && <Text style={{ fontSize: 12, color: '#888' }}>Push Token: {pushToken}</Text>}
    </ScrollView>
  );
};
