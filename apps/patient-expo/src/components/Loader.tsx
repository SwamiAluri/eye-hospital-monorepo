import React from 'react';
import { View, ActivityIndicator, Text } from 'react-native';

export const Loader: React.FC = () => (
  <View style={{ flexDirection: 'row', alignItems: 'center', paddingVertical: 16 }}>
    <ActivityIndicator size="large" color="#6B7755" />
    <Text style={{ marginLeft: 12, color: '#6B7755', fontWeight: 'bold' }}>Loading...</Text>
  </View>
);
