import React from 'react';
import { View, Text, TouchableOpacity, StyleSheet } from 'react-native';

interface NavbarProps {
  onNavigate: (route: string) => void;
  activeRoute: string;
}

export const Navbar: React.FC<NavbarProps> = ({ onNavigate, activeRoute }) => (
  <View style={styles.navbar}>
    <Text style={styles.title}>Health Portal</Text>
    <View style={styles.links}>
      <TouchableOpacity onPress={() => onNavigate('dashboard')}>
        <Text style={[styles.link, activeRoute === 'dashboard' && styles.active]}>Dashboard</Text>
      </TouchableOpacity>
      <TouchableOpacity onPress={() => onNavigate('profile')}>
        <Text style={[styles.link, activeRoute === 'profile' && styles.active]}>Profile</Text>
      </TouchableOpacity>
      <TouchableOpacity onPress={() => onNavigate('search')}>
        <Text style={[styles.link, activeRoute === 'search' && styles.active]}>Search</Text>
      </TouchableOpacity>
    </View>
  </View>
);

const styles = StyleSheet.create({
  navbar: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    backgroundColor: '#6B7755',
    paddingHorizontal: 20,
    paddingVertical: 14,
    elevation: 2,
  },
  title: {
    color: '#E8E2D0',
    fontWeight: 'bold',
    fontSize: 20,
  },
  links: {
    flexDirection: 'row',
    gap: 18,
  },
  link: {
    color: '#E8E2D0',
    fontSize: 16,
    marginHorizontal: 8,
    opacity: 0.8,
  },
  active: {
    textDecorationLine: 'underline',
    opacity: 1,
  },
});
