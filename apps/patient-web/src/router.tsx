import React from "react";
import { ProfilePage } from "./pages/ProfilePage";
import { PatientSearchPage } from "./pages/PatientSearchPage";
import { StaffPatientViewPage } from "./pages/StaffPatientViewPage";
import { NotFoundPage } from "./pages/NotFoundPage";

export const routes = [
  { path: "/", element: <ProfilePage /> },
  { path: "/search", element: <PatientSearchPage /> },
  { path: "/staff", element: <StaffPatientViewPage /> },
  { path: "*", element: <NotFoundPage /> },
];
