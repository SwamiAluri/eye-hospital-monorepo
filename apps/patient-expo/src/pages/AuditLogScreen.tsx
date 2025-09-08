import React, { useEffect, useState } from 'react';
import { View, Text, ScrollView, StyleSheet } from 'react-native';
import { getAuditLogs } from '../api/auditApi';
import { useAuth } from '../hooks/useAuth';

export const AuditLogScreen: React.FC = () => {
  const { token } = useAuth();
  const [logs, setLogs] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (token) {
      setLoading(true);
      getAuditLogs(token).then(data => {
        setLogs(data.results || []);
        setLoading(false);
      });
    }
  }, [token]);

  return (
    <ScrollView style={styles.container}>
      <Text style={styles.header}>My Audit Log</Text>
      {loading && <Text>Loading...</Text>}
      {logs.map(log => (
        <View key={log.auditId} style={styles.logItem}>
          <Text style={styles.date}>{log.createdAt}</Text>
          <Text style={styles.action}>{log.action} ({log.entityType})</Text>
          <Text style={styles.details}>{JSON.stringify(log.details)}</Text>
        </View>
      ))}
      {!loading && logs.length === 0 && <Text>No audit entries found.</Text>}
    </ScrollView>
  );
};

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: '#fdfcf7', padding: 16 },
  header: { fontSize: 24, fontWeight: 'bold', color: '#5e5e2d', marginBottom: 16 },
  logItem: { marginBottom: 16, padding: 12, backgroundColor: '#fff', borderRadius: 8 },
  date: { fontSize: 12, color: '#888' },
  action: { fontSize: 16, fontWeight: '600', color: '#5e5e2d' },
  details: { fontSize: 12, color: '#333' },
});
