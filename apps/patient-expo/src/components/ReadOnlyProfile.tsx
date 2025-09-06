import React from "react";
import { View, Text } from "react-native";

export const ReadOnlyProfile: React.FC<{ profile: any }> = ({ profile }) => (
  <View>
    <Text style={{ fontWeight: 'bold', fontSize: 18 }}>Patient Profile</Text>
    <Text>Name: {profile?.name}</Text>
    <Text>DOB: {profile?.DOB}</Text>
    <Text>Gender: {profile?.gender}</Text>
    <Text>Email: {profile?.email}</Text>
    <Text>Phone: {profile?.mobile}</Text>
    <Text>Address: {profile?.address}</Text>
    <Text>Language: {profile?.languagePreference}</Text>
    <Text>Accessibility: {profile?.accessibilitySettings}</Text>
    <Text>MRN: {profile?.MRN}</Text>
    <Text>Patient ID: {profile?.patientId}</Text>
  </View>
);
