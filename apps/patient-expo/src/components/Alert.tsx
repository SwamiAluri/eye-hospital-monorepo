import React from 'react';
import { View, Text, StyleSheet } from 'react-native';

type AlertProps = {
  type?: 'success' | 'error' | 'info' | 'warning';
  children: React.ReactNode;
};

const typeStyles = {
  success: { backgroundColor: '#d1fae5', borderColor: '#10b981', color: '#065f46' },
  error: { backgroundColor: '#fee2e2', borderColor: '#ef4444', color: '#991b1b' },
  info: { backgroundColor: '#6B7755', borderColor: '#6B7755', color: '#E8E2D0' },
  warning: { backgroundColor: '#fef3c7', borderColor: '#f59e42', color: '#92400e' },
};

export const Alert: React.FC<AlertProps> = ({ type = 'info', children }) => (
  <View style={[styles.base, typeStyles[type]]}>
    <Text style={{ color: typeStyles[type].color }}>{children}</Text>
  </View>
);

const styles = StyleSheet.create({
  base: {
    borderLeftWidth: 4,
    padding: 12,
    borderRadius: 8,
    marginBottom: 12,
    borderWidth: 1,
  },
});
