// Notification Preferences Screen (scaffold)
import React, { useEffect, useState } from 'react';
import { View, Text, Switch, TextInput, Button, ScrollView } from 'react-native';
import { getPreferences, savePreferences } from '../api/notificationPreferencesApi';

const NOTIF_CATEGORIES = [
  { key: 'appointment', label: 'Appointment Reminders' },
  { key: 'prescriptions', label: 'Prescriptions' },
  { key: 'billing', label: 'Billing' },
  { key: 'critical', label: 'Critical Alerts' },
  { key: 'marketing', label: 'Marketing' },
];
const CHANNELS = ['sms', 'email', 'whatsapp', 'ivr', 'push', 'inapp'];

export const NotificationPreferencesScreen: React.FC = () => {
  const [prefs, setPrefs] = useState<any>({ preferred_channels: {}, quiet_hours: { start: '', end: '' }, language: '', dnd: false, optin: {}, legal: {} });
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const token = '';

  useEffect(() => {
    getPreferences(token).then(data => {
      setPrefs(data);
      setLoading(false);
    });
  }, []);

  const handleChannelChange = (cat: string, channel: string) => {
    setPrefs((p: any) => ({ ...p, preferred_channels: { ...p.preferred_channels, [cat]: { ...(p.preferred_channels?.[cat] || {}), [channel]: !(p.preferred_channels?.[cat]?.[channel]) } } }));
  };
  const handleOptinChange = (cat: string) => {
    setPrefs((p: any) => ({ ...p, optin: { ...p.optin, [cat]: !p.optin?.[cat] } }));
  };
  const handleLegalChange = (cat: string) => {
    setPrefs((p: any) => ({ ...p, legal: { ...p.legal, [cat]: !p.legal?.[cat] } }));
  };
  const handleSave = async () => {
    setSaving(true);
    await savePreferences(prefs, token);
    setSaving(false);
  };

  if (loading) return <View><Text>Loading...</Text></View>;
  return (
    <ScrollView style={{ padding: 16 }}>
      <Text style={{ fontSize: 24, fontWeight: 'bold', marginBottom: 16 }}>Notification Preferences</Text>
      <View>
        {NOTIF_CATEGORIES.map(cat => (
          <View key={cat.key} style={{ marginBottom: 12 }}>
            <Text style={{ fontWeight: 'bold' }}>{cat.label}</Text>
            <View style={{ flexDirection: 'row', flexWrap: 'wrap', marginVertical: 4 }}>
              {CHANNELS.map(ch => (
                <View key={ch} style={{ flexDirection: 'row', alignItems: 'center', marginRight: 8 }}>
                  <Text>{ch.toUpperCase()}</Text>
                  <Switch value={!!prefs.preferred_channels?.[cat.key]?.[ch]} onValueChange={() => handleChannelChange(cat.key, ch)} />
                </View>
              ))}
            </View>
            <View style={{ flexDirection: 'row', alignItems: 'center' }}>
              <Text>Opt-in</Text>
              <Switch value={!!prefs.optin?.[cat.key]} onValueChange={() => handleOptinChange(cat.key)} />
              <Text>Legal</Text>
              <Switch value={!!prefs.legal?.[cat.key]} onValueChange={() => handleLegalChange(cat.key)} />
            </View>
          </View>
        ))}
      </View>
      <View style={{ marginVertical: 12 }}>
        <Text>Quiet Hours Start:</Text>
        <TextInput value={prefs.quiet_hours?.start || ''} onChangeText={v => setPrefs((p: any) => ({ ...p, quiet_hours: { ...p.quiet_hours, start: v } }))} style={{ borderWidth: 1, marginBottom: 8 }} />
        <Text>End:</Text>
        <TextInput value={prefs.quiet_hours?.end || ''} onChangeText={v => setPrefs((p: any) => ({ ...p, quiet_hours: { ...p.quiet_hours, end: v } }))} style={{ borderWidth: 1, marginBottom: 8 }} />
        <View style={{ flexDirection: 'row', alignItems: 'center' }}>
          <Switch value={!!prefs.dnd} onValueChange={() => setPrefs((p: any) => ({ ...p, dnd: !p.dnd }))} />
          <Text>Do Not Disturb</Text>
        </View>
      </View>
      <View style={{ marginVertical: 12 }}>
        <Text>Language/Localization:</Text>
        <TextInput value={prefs.language || ''} onChangeText={v => setPrefs((p: any) => ({ ...p, language: v }))} style={{ borderWidth: 1, marginBottom: 8 }} />
      </View>
      <Button title={saving ? 'Saving...' : 'Save Preferences'} onPress={handleSave} disabled={saving} />
    </ScrollView>
  );
};
