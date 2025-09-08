import React from 'react';
import { Link } from 'react-router-dom';

export const Navbar: React.FC = () => (
  <nav className="bg-olive text-beige px-6 py-3 flex items-center justify-between shadow">
    <div className="font-bold text-xl tracking-tight">Health Portal</div>
    <div className="flex gap-6 items-center">
      <Link to="/profile" className="hover:underline">Profile</Link>
      <Link to="/search" className="hover:underline">Search</Link>
      <Link to="/logout" className="bg-beige text-olive px-3 py-1 rounded hover:bg-beige/80 ml-4">Logout</Link>
    </div>
  </nav>
);
