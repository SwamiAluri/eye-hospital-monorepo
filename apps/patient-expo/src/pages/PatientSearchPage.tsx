import React, { useState } from "react";
import { View, Text, TextInput, Button, ScrollView } from "react-native";
import { searchPatients } from "../api/patientApi";
import { useAuth } from "../hooks/useAuth";

export const PatientSearchPage: React.FC = () => {
  const { token, user } = useAuth();
  const [query, setQuery] = useState("");
  const [results, setResults] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  if (!user || (user.role !== "admin" && user.role !== "staff")) {
    return <View><Text>Access denied.</Text></View>;
  }

  const handleSearch = async () => {
    setLoading(true);
    setResults([]);
    const res = await searchPatients(query, token);
    setResults(res);
    setLoading(false);
  };

  return (
    <ScrollView contentContainerStyle={{ padding: 20 }}>
      <Text style={{ fontSize: 20, fontWeight: "bold" }}>Patient Search</Text>
      <TextInput value={query} onChangeText={setQuery} placeholder="MRN, ID, Name, DOB, Email..." style={{ borderWidth: 1, marginBottom: 10 }} />
      <Button title="Search" onPress={handleSearch} disabled={loading} />
      {results.map(p => (
        <View key={p.patientId} style={{ marginVertical: 10, padding: 10, borderWidth: 1 }}>
          <Text>{p.name} ({p.MRN}) - {p.email} - {p.DOB}</Text>
          <Text selectable>{JSON.stringify(p, null, 2)}</Text>
        </View>
      ))}
    </ScrollView>
  );
};
