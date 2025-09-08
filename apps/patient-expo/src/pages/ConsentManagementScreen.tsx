import React, { useEffect, useState } from 'react';
import { View, Text, Switch, Modal, TextInput, Button, StyleSheet, ScrollView } from 'react-native';
import { Card } from '../components/Card';
import { getConsents, grantConsent, revokeConsent } from '../api/consentApi';
import { useAuth } from '../hooks/useAuth';

const CONSENT_CATEGORIES = [
  { key: 'medical_records', label: 'Medical Record Sharing', description: 'Allow sharing of your medical records.' },
  { key: 'research', label: 'Research', description: 'Allow your data to be used for research.' },
  { key: 'insurance', label: 'Insurance', description: 'Allow sharing with insurance companies.' },
];

  const { token } = useAuth();
  const [consents, setConsents] = useState<Record<string, boolean>>({});
  const [modalVisible, setModalVisible] = useState(false);
  const [selected, setSelected] = useState<string | null>(null);
  const [pendingValue, setPendingValue] = useState<boolean>(false);
  const [notes, setNotes] = useState('');
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (token) {
      getConsents(token).then(data => {
        // Assume API returns { [category]: true/false }
        setConsents(data);
      });
    }
  }, [token]);

  const handleToggle = (key: string, value: boolean) => {
    setSelected(key);
    setPendingValue(value);
    setModalVisible(true);
  };

  const confirmToggle = async () => {
    if (selected !== null && token) {
      setLoading(true);
      try {
        if (pendingValue) {
          await grantConsent(selected, notes, token);
        } else {
          await revokeConsent(selected, notes, token);
        }
        // Refresh consents from backend
        const data = await getConsents(token);
        setConsents(data);
      } finally {
        setLoading(false);
        setModalVisible(false);
        setNotes('');
      }
    }
  };

  return (
    <ScrollView style={styles.container}>
      <Text style={styles.header}>Consent Management</Text>
      {CONSENT_CATEGORIES.map((cat) => (
        <Card key={cat.key} style={styles.card}>
          <View style={styles.row}>
            <View style={{ flex: 1 }}>
              <Text style={styles.label}>{cat.label}</Text>
              <Text style={styles.desc}>{cat.description}</Text>
            </View>
            <Switch
              value={consents[cat.key]}
              onValueChange={(val) => handleToggle(cat.key, val)}
            />
          </View>
        </Card>
      ))}
      <Modal
        visible={modalVisible}
        transparent
        animationType="slide"
        onRequestClose={() => setModalVisible(false)}
      >
        <View style={styles.modalOverlay}>
          <View style={styles.modalContent}>
            <Text style={styles.modalHeader}>Confirm Consent Change</Text>
            <Text style={styles.modalText}>
              Are you sure you want to {pendingValue ? 'grant' : 'revoke'} consent for {selected && CONSENT_CATEGORIES.find(c => c.key === selected)?.label}?
            </Text>
            <TextInput
              style={styles.input}
              placeholder="Optional notes"
              value={notes}
              onChangeText={setNotes}
            />
            <View style={styles.modalButtons}>
              <Button title="Confirm" onPress={confirmToggle} />
              <Button title="Cancel" color="#888" onPress={() => setModalVisible(false)} />
            </View>
          </View>
        </View>
      </Modal>
    </ScrollView>
  );
};

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: '#fdfcf7', padding: 16 },
  header: { fontSize: 24, fontWeight: 'bold', color: '#5e5e2d', marginBottom: 16 },
  card: { marginBottom: 16 },
  row: { flexDirection: 'row', alignItems: 'center' },
  label: { fontSize: 18, fontWeight: '600', color: '#5e5e2d' },
  desc: { color: '#7c7c3d', fontSize: 14 },
  modalOverlay: { flex: 1, backgroundColor: 'rgba(0,0,0,0.3)', justifyContent: 'center', alignItems: 'center' },
  modalContent: { backgroundColor: '#fff', borderRadius: 8, padding: 24, width: '90%' },
  modalHeader: { fontSize: 20, fontWeight: 'bold', marginBottom: 8 },
  modalText: { fontSize: 16, marginBottom: 12 },
  input: { borderWidth: 1, borderColor: '#ccc', borderRadius: 6, padding: 8, marginBottom: 12 },
  modalButtons: { flexDirection: 'row', justifyContent: 'space-between' },
});
