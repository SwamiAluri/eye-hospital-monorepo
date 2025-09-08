
import React from 'react';
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import { DashboardPage } from './pages/DashboardPage.js';

const App: React.FC = () => (
  <Router>
    <Routes>
      <Route path="/" element={<DashboardPage />} />
      {/* Add more routes here as needed */}
    </Routes>
  </Router>
);

export default App;
