import React from "react";

export const ReadOnlyProfile: React.FC<{ profile: any }> = ({ profile }) => (
  <div>
    <h3>Patient Profile</h3>
    <div>Name: {profile?.name}</div>
    <div>DOB: {profile?.DOB}</div>
    <div>Gender: {profile?.gender}</div>
    <div>Email: {profile?.email}</div>
    <div>Phone: {profile?.mobile}</div>
    <div>Address: {profile?.address}</div>
    <div>Language: {profile?.languagePreference}</div>
    <div>Accessibility: {profile?.accessibilitySettings}</div>
    <div>MRN: {profile?.MRN}</div>
    <div>Patient ID: {profile?.patientId}</div>
  </div>
);
