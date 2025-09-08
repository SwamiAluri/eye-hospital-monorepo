import React from "react";
import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import { DashboardPage } from "./pages/DashboardPage";
import { SampleThemeUsage } from "./components/SampleThemeUsage";
import { ProfilePage } from "./pages/ProfilePage";
import { PatientSearchPage } from "./pages/PatientSearchPage";
import { StaffPatientViewPage } from "./pages/StaffPatientViewPage";
import { ConsentManagementPage } from "./pages/ConsentManagementPage";
import { ConsentHistoryPage } from "./pages/ConsentHistoryPage";
import { ToastContainer } from "./components/ToastContainer";

const App: React.FC = () => (
  <BrowserRouter>
    <Routes>
      <Route path="/" element={<Navigate to="/dashboard" replace />} />
      <Route path="/dashboard" element={<DashboardPage />} />
      <Route path="/theme-demo" element={<SampleThemeUsage />} />
  <Route path="/consent" element={<ConsentManagementPage />} />
  <Route path="/consent-history" element={<ConsentHistoryPage />} />
      <Route path="/profile" element={<ProfilePage />} />
      <Route path="/search" element={<PatientSearchPage />} />
      <Route path="/staff" element={<StaffPatientViewPage />} />
      <Route path="*" element={<div>Not found</div>} />
    </Routes>
    <ToastContainer />
  </BrowserRouter>
);

export default App;
