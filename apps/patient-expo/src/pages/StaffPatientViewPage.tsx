import React, { useState } from "react";
import { View, Text, TextInput, Button, ScrollView } from "react-native";
import { searchPatients } from "../api/patientApi";
import { useAuth } from "../hooks/useAuth";
import { ReadOnlyProfile } from "../components/ReadOnlyProfile";

export const StaffPatientViewPage: React.FC = () => {
  const { token, user } = useAuth();
  const [query, setQuery] = useState("");
  const [results, setResults] = useState<any[]>([]);
  const [selected, setSelected] = useState<any>(null);
  const [loading, setLoading] = useState(false);

  if (!user || (user.role !== "admin" && user.role !== "staff")) {
    return <View><Text>Access denied.</Text></View>;
  }

  const handleSearch = async () => {
    setLoading(true);
    setResults([]);
    setSelected(null);
    const res = await searchPatients(query, token);
    setResults(res);
    setLoading(false);
  };

  return (
    <ScrollView contentContainerStyle={{ padding: 20 }}>
      <Text style={{ fontSize: 20, fontWeight: "bold" }}>Patient Search (Staff/Admin)</Text>
      <TextInput value={query} onChangeText={setQuery} placeholder="MRN, ID, Name, DOB, Email..." style={{ borderWidth: 1, marginBottom: 10 }} />
      <Button title="Search" onPress={handleSearch} disabled={loading} />
      {results.map(p => (
        <View key={p.patientId} style={{ marginVertical: 10, padding: 10, borderWidth: 1 }}>
          <Button title={`View ${p.name} (${p.MRN})`} onPress={() => setSelected(p)} />
        </View>
      ))}
      {selected && <ReadOnlyProfile profile={selected} />}
    </ScrollView>
  );
};
