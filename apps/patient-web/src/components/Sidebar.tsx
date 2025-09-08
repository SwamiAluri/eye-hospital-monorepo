import React from 'react';
import { Link } from 'react-router-dom';

export const Sidebar: React.FC = () => (
  <aside className="bg-olive text-beige w-60 min-h-screen flex flex-col py-8 px-4 gap-6 shadow-lg">
    <div className="font-bold text-2xl mb-8">Health Portal</div>
    <nav className="flex flex-col gap-4">
      <Link to="/dashboard" className="hover:underline">Dashboard</Link>
      <Link to="/profile" className="hover:underline">Profile</Link>
      <Link to="/appointments" className="hover:underline">Appointments</Link>
      <Link to="/billing" className="hover:underline">Billing</Link>
      <Link to="/search" className="hover:underline">Search</Link>
      <Link to="/logout" className="bg-beige text-olive px-3 py-1 rounded hover:bg-beige/80 mt-8">Logout</Link>
    </nav>
  </aside>
);
