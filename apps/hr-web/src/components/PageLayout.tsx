import React from 'react';

export interface PageLayoutProps {
  navbar?: React.ReactNode;
  sidebar?: React.ReactNode;
  children: React.ReactNode;
}

export const PageLayout: React.FC<PageLayoutProps> = ({ navbar, sidebar, children }) => (
  <div className="min-h-screen flex flex-col bg-beige-50">
    {navbar}
    <div className="flex flex-1">
      {sidebar}
      <main className="flex-1 p-8">{children}</main>
    </div>
  </div>
);
