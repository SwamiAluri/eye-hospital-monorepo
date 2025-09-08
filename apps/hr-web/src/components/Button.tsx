import React from 'react';

export interface ButtonProps extends React.ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: 'primary' | 'secondary';
  children: React.ReactNode;
}

const base =
  'px-4 py-2 rounded font-semibold transition-colors focus:outline-none focus:ring-2 focus:ring-olive-400';
const variants = {
  primary: 'bg-olive-600 text-beige-50 hover:bg-olive-700',
  secondary: 'bg-beige-400 text-olive-900 hover:bg-beige-500',
};

export const Button: React.FC<ButtonProps> = ({ variant = 'primary', children, className = '', ...props }) => (
  <button className={`${base} ${variants[variant]} ${className}`} {...props}>
    {children}
  </button>
);
