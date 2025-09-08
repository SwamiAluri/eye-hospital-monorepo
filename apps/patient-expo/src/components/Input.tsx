import React from 'react';
import { View, Text, TextInput, StyleSheet, TextInputProps } from 'react-native';

type InputProps = TextInputProps & {
  label?: string;
};

export const Input: React.FC<InputProps> = ({ label, style, ...props }) => (
  <View style={{ marginBottom: 16 }}>
    {label && <Text style={styles.label}>{label}</Text>}
    <TextInput
      style={[styles.input, style]}
      placeholderTextColor="#6B7755"
      {...props}
    />
  </View>
);

const styles = StyleSheet.create({
  label: {
    color: '#6B7755',
    fontWeight: '600',
    marginBottom: 4,
  },
  input: {
    backgroundColor: '#E8E2D0',
    borderColor: '#6B7755',
    borderWidth: 1,
    borderRadius: 8,
    paddingHorizontal: 12,
    paddingVertical: 10,
    color: '#6B7755',
    fontSize: 16,
  },
});
