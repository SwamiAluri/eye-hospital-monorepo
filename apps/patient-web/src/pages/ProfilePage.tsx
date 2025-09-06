import React, { useState, useEffect } from "react";
import { getProfile, updateProfile } from "../api/patientApi";
import { validateProfile } from "../utils/validation";
import { useAuth } from "../hooks/useAuth";
import { toast } from "react-toastify";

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

  if (!user) return <div>Please log in to view your profile.</div>;

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setForm({ ...form, [e.target.name]: e.target.value });
  };

  const handleSave = async () => {
    const errs = validateProfile(form);
    setErrors(errs);
    if (Object.keys(errs).length > 0) return;
    try {
      await updateProfile(form, token);
      toast.success("Profile updated successfully");
      setEdit(false);
      setProfile(form);
    } catch {
      toast.error("Failed to update profile");
    }
  };

  if (!profile) return <div>Loading...</div>;

  return (
    <div>
      <h2>My Profile</h2>
      <form>
        <label>Name: <input name="name" value={form?.name || ""} onChange={handleChange} disabled={!edit} /></label><br />
        <label>DOB: <input name="DOB" type="date" value={form?.DOB || ""} onChange={handleChange} disabled={!edit} /></label><br />
        <label>Gender: <input name="gender" value={form?.gender || ""} onChange={handleChange} disabled={!edit} /></label><br />
        <label>Email: <input name="email" value={form?.email || ""} onChange={handleChange} disabled={!edit} /></label><br />
        <label>Phone: <input name="mobile" value={form?.mobile || ""} onChange={handleChange} disabled={!edit} /></label><br />
        <label>Address: <input name="address" value={form?.address || ""} onChange={handleChange} disabled={!edit} /></label><br />
        <label>Language: <input name="languagePreference" value={form?.languagePreference || ""} onChange={handleChange} disabled={!edit} /></label><br />
        <label>Accessibility: <input name="accessibilitySettings" value={form?.accessibilitySettings || ""} onChange={handleChange} disabled={!edit} /></label><br />
        {Object.keys(errors).map(k => <div key={k} style={{color:'red'}}>{errors[k]}</div>)}
        {edit ? (
          <>
            <button type="button" onClick={handleSave}>Save</button>
            <button type="button" onClick={() => setEdit(false)}>Cancel</button>
          </>
        ) : (
          <button type="button" onClick={() => setEdit(true)}>Edit</button>
        )}
      </form>
    </div>
  );
};
