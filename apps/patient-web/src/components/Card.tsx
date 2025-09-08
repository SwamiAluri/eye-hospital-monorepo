import React from 'react';

interface CardProps {
  children: React.ReactNode;
  className?: string;
}

export const Card: React.FC<CardProps> = ({ children, className = '' }) => (
  <div className={`bg-beige border border-olive rounded-lg shadow p-6 ${className}`}>
    {children}
  </div>
);
