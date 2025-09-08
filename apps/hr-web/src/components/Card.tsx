import React from 'react';

export interface CardProps {
  children: React.ReactNode;
  className?: string;
}

export const Card: React.FC<CardProps> = ({ children, className = '' }) => (
  <div className={`bg-beige-50 border border-olive-200 rounded-lg shadow p-6 ${className}`}>
    {children}
  </div>
);
