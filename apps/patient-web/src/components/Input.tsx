import React from 'react';

interface InputProps extends React.InputHTMLAttributes<HTMLInputElement> {
  label?: string;
}

export const Input: React.FC<InputProps> = ({ label, className = '', ...props }) => (
  <label className="block mb-2">
    {label && <span className="block text-olive font-medium mb-1">{label}</span>}
    <input
      className={`w-full px-3 py-2 border border-olive rounded bg-beige text-olive focus:outline-none focus:ring-2 focus:ring-olive ${className}`}
      {...props}
    />
  </label>
);
