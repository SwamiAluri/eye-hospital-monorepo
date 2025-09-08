import React from 'react';

export interface SidebarProps {
  items: { label: string; icon?: React.ReactNode; onClick?: () => void }[];
  className?: string;
}

export const Sidebar: React.FC<SidebarProps> = ({ items, className = '' }) => (
  <aside className={`bg-olive-800 text-beige-50 w-56 min-h-screen p-4 ${className}`}>
    <ul>
      {items.map((item, idx) => (
        <li
          key={item.label}
          className="flex items-center gap-2 px-3 py-2 rounded hover:bg-olive-700 cursor-pointer mb-2"
          onClick={item.onClick}
        >
          {item.icon}
          <span>{item.label}</span>
        </li>
      ))}
    </ul>
  </aside>
);
