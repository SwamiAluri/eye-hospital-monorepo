import React from 'react';
import { Navbar } from './Navbar';
import { Sidebar } from './Sidebar';

interface PageLayoutProps {
  children: React.ReactNode;
}

export const PageLayout: React.FC<PageLayoutProps> = ({ children }) => (
  <div className="min-h-screen flex flex-col bg-beige">
    <Navbar />
    <div className="flex flex-1">
      <Sidebar />
      <main className="flex-1 p-8">{children}</main>
    </div>
  </div>
);
