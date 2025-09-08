import { jsx as _jsx } from "react/jsx-runtime";
const base = 'px-4 py-2 rounded font-semibold transition-colors focus:outline-none focus:ring-2 focus:ring-olive-400';
const variants = {
    primary: 'bg-olive-600 text-beige-50 hover:bg-olive-700',
    secondary: 'bg-beige-400 text-olive-900 hover:bg-beige-500',
};
export const Button = ({ variant = 'primary', children, className = '', ...props }) => (_jsx("button", { className: `${base} ${variants[variant]} ${className}`, ...props, children: children }));
