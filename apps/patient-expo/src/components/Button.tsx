import React from 'react';
import { Text, TouchableOpacity, StyleSheet, ViewStyle } from 'react-native';
import { cn } from '../utils/cn';

type ButtonProps = {
  variant?: 'primary' | 'secondary';
  style?: ViewStyle;
  children: React.ReactNode;
  onPress?: () => void;
};

export const Button: React.FC<ButtonProps> = ({ variant = 'primary', style, children, onPress }) => {
  return (
    <TouchableOpacity
      style={[styles.base, variant === 'primary' ? styles.primary : styles.secondary, style]}
      onPress={onPress}
      activeOpacity={0.85}
    >
      <Text style={variant === 'primary' ? styles.primaryText : styles.secondaryText}>{children}</Text>
    </TouchableOpacity>
  );
};

const styles = StyleSheet.create({
  base: {
    paddingVertical: 12,
    paddingHorizontal: 24,
    borderRadius: 8,
    alignItems: 'center',
    justifyContent: 'center',
    marginVertical: 4,
  },
  primary: {
    backgroundColor: '#6B7755',
  },
  secondary: {
    backgroundColor: '#E8E2D0',
    borderWidth: 1,
    borderColor: '#6B7755',
  },
  primaryText: {
    color: '#E8E2D0',
    fontWeight: 'bold',
    fontSize: 16,
  },
  secondaryText: {
    color: '#6B7755',
    fontWeight: 'bold',
    fontSize: 16,
  },
});
