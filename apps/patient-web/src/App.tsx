import React from "react";
import { ProfilePage } from "./pages/ProfilePage";
import { PatientSearchPage } from "./pages/PatientSearchPage";
import { StaffPatientViewPage } from "./pages/StaffPatientViewPage";
import { ToastContainer } from "./components/ToastContainer";

// Simple navigation for demo
export const App: React.FC = () => {
  const [route, setRoute] = React.useState("profile");
  let page = null;
  if (route === "profile") page = <ProfilePage />;
  else if (route === "search") page = <PatientSearchPage />;
  else if (route === "staff") page = <StaffPatientViewPage />;
  else page = <div>Not found</div>;
  return (
    <>
      <nav>
        <button onClick={() => setRoute("profile")}>Profile</button>
        <button onClick={() => setRoute("search")}>Patient Search</button>
        <button onClick={() => setRoute("staff")}>Staff/Admin View</button>
      </nav>
      {page}
      <ToastContainer />
    </>
  );
};
