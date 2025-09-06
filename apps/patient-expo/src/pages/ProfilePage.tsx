import React, { useState, useEffect } from "react";
import { View, Text, TextInput, Button, ScrollView, Alert } from "react-native";
import { getProfile, updateProfile } from "../api/patientApi";
import { validateProfile } from "../utils/validation";
import { useAuth } from "../hooks/useAuth";

export const ProfilePage: React.FC = () => {
  const { user, token } = useAuth();
  const [profile, setProfile] = useState<any>(null);
  const [edit, setEdit] = useState(false);
  const [form, setForm] = useState<any>({});
  const [errors, setErrors] = useState<any>({});

  useEffect(() => {
    if (token) {
      getProfile(token).then(setProfile);
    }
  }, [token]);

  useEffect(() => {
    setForm(profile);
  }, [profile]);

  if (!user) return <View><Text>Please log in to view your profile.</Text></View>;

  const handleChange = (name: string, value: string) => {
    setForm({ ...form, [name]: value });
  };

  const handleSave = async () => {
    const errs = validateProfile(form);
    setErrors(errs);
    if (Object.keys(errs).length > 0) return;
    try {
      await updateProfile(form, token);
      Alert.alert("Success", "Profile updated successfully");
      setEdit(false);
      setProfile(form);
    } catch {
      Alert.alert("Error", "Failed to update profile");
    }
  };

  if (!profile) return <View><Text>Loading...</Text></View>;

  return (
    <ScrollView contentContainerStyle={{ padding: 20 }}>
      <Text style={{ fontSize: 24, fontWeight: "bold", marginBottom: 20 }}>My Profile</Text>
      <TextInput placeholder="Name" value={form?.name || ""} editable={edit} onChangeText={v => handleChange("name", v)} style={{ borderWidth: 1, marginBottom: 10 }} />
      <TextInput placeholder="DOB" value={form?.DOB || ""} editable={edit} onChangeText={v => handleChange("DOB", v)} style={{ borderWidth: 1, marginBottom: 10 }} />
      <TextInput placeholder="Gender" value={form?.gender || ""} editable={edit} onChangeText={v => handleChange("gender", v)} style={{ borderWidth: 1, marginBottom: 10 }} />
      <TextInput placeholder="Email" value={form?.email || ""} editable={edit} onChangeText={v => handleChange("email", v)} style={{ borderWidth: 1, marginBottom: 10 }} />
      <TextInput placeholder="Phone" value={form?.mobile || ""} editable={edit} onChangeText={v => handleChange("mobile", v)} style={{ borderWidth: 1, marginBottom: 10 }} />
      <TextInput placeholder="Address" value={form?.address || ""} editable={edit} onChangeText={v => handleChange("address", v)} style={{ borderWidth: 1, marginBottom: 10 }} />
      <TextInput placeholder="Language" value={form?.languagePreference || ""} editable={edit} onChangeText={v => handleChange("languagePreference", v)} style={{ borderWidth: 1, marginBottom: 10 }} />
      <TextInput placeholder="Accessibility" value={form?.accessibilitySettings || ""} editable={edit} onChangeText={v => handleChange("accessibilitySettings", v)} style={{ borderWidth: 1, marginBottom: 10 }} />
      {Object.keys(errors).map(k => <Text key={k} style={{ color: 'red' }}>{errors[k]}</Text>)}
      {edit ? (
        <>
          <Button title="Save" onPress={handleSave} />
          <Button title="Cancel" onPress={() => setEdit(false)} />
        </>
      ) : (
        <Button title="Edit" onPress={() => setEdit(true)} />
      )}
    </ScrollView>
  );
};
