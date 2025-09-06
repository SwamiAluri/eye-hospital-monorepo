import React from "react";
import { View, Text, StyleSheet } from "react-native";

// Placeholder for toast/alert feedback. In production, use a library like react-native-toast-message.
export const ToastContainer: React.FC<{ message: string; type?: "success" | "error" }> = ({ message, type }) => {
  if (!message) return null;
  return (
    <View style={[styles.toast, type === "error" ? styles.error : styles.success]}>
      <Text style={styles.text}>{message}</Text>
    </View>
  );
};

const styles = StyleSheet.create({
  toast: {
    position: "absolute",
    bottom: 40,
    left: 20,
    right: 20,
    padding: 16,
    borderRadius: 8,
    zIndex: 1000,
  },
  success: {
    backgroundColor: "#4caf50",
  },
  error: {
    backgroundColor: "#f44336",
  },
  text: {
    color: "#fff",
    fontWeight: "bold",
    textAlign: "center",
  },
});
