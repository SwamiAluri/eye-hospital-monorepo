import React from 'react';
import { View, StyleSheet } from 'react-native';
import { Navbar } from './Navbar';

interface PageLayoutProps {
  children: React.ReactNode;
  onNavigate: (route: string) => void;
  activeRoute: string;
}

export const PageLayout: React.FC<PageLayoutProps> = ({ children, onNavigate, activeRoute }) => (
  <View style={styles.container}>
    <Navbar onNavigate={onNavigate} activeRoute={activeRoute} />
    <View style={styles.content}>{children}</View>
  </View>
);

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#E8E2D0',
  },
  content: {
    flex: 1,
    padding: 20,
  },
});
