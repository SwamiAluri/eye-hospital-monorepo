import React from 'react';
import { View, Text } from 'react-native';
import { Button } from './Button';
import { Card } from './Card';
import { Input } from './Input';
import { Alert } from './Alert';
import { Loader } from './Loader';

export const SampleThemeUsage: React.FC = () => (
  <View style={{ flex: 1, backgroundColor: '#E8E2D0', alignItems: 'center', justifyContent: 'center', padding: 24 }}>
    <Card style={{ width: '100%', maxWidth: 400 }}>
      <Text style={{ fontSize: 22, fontWeight: 'bold', color: '#6B7755', marginBottom: 12 }}>Olive & Beige Theme Demo</Text>
      <Input label="Email" placeholder="you@example.com" />
      <View style={{ flexDirection: 'row', gap: 12, marginTop: 12 }}>
        <Button variant="primary">Primary</Button>
        <Button variant="secondary">Secondary</Button>
      </View>
      <Alert type="info">This is a sample info alert using the Olive & Beige theme.</Alert>
      <Loader />
    </Card>
  </View>
);
