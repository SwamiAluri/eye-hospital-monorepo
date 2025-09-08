import React from 'react';

export interface NavbarProps {
  title: string;
  children?: React.ReactNode;
}

export const Navbar: React.FC<NavbarProps> = ({ title, children }) => (
  <nav className="bg-olive-700 text-beige-50 px-6 py-3 flex items-center justify-between shadow">
    <span className="font-bold text-lg tracking-wide">{title}</span>
    <div>{children}</div>
  </nav>
);
