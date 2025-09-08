import React from 'react';
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import { HRDashboardPage } from './pages/HRDashboardPage';

const App: React.FC = () => (
  <Router>
    <Routes>
  <Route path="/" element={<HRDashboardPage />} />
      {/* Add more routes here as needed */}
    </Routes>
  </Router>
);

export default App;
