import { jsx as _jsx, jsxs as _jsxs } from "react/jsx-runtime";
import { Navbar } from '../components/Navbar';
import { Sidebar } from '../components/Sidebar';
import { PageLayout } from '../components/PageLayout';
import { Card } from '../components/Card';
import { Button } from '../components/Button';
const sidebarItems = [
    { label: 'Dashboard' },
    { label: 'Employees' },
    { label: 'Leave Requests' },
    { label: 'Settings' },
];
export const DashboardPage = () => (_jsxs(PageLayout, { navbar: _jsx(Navbar, { title: "HR Portal" }), sidebar: _jsx(Sidebar, { items: sidebarItems }), children: [_jsx("h1", { className: "text-2xl font-bold text-olive-800 mb-6", children: "Dashboard" }), _jsxs("div", { className: "grid grid-cols-1 md:grid-cols-2 gap-6", children: [_jsxs(Card, { children: [_jsx("h2", { className: "font-semibold text-lg mb-2", children: "Welcome" }), _jsx("p", { children: "This is your HR dashboard. Use the sidebar to navigate." }), _jsx(Button, { className: "mt-4", children: "Get Started" })] }), _jsxs(Card, { children: [_jsx("h2", { className: "font-semibold text-lg mb-2", children: "Quick Stats" }), _jsxs("ul", { className: "list-disc pl-5", children: [_jsx("li", { children: "Employees: 45" }), _jsx("li", { children: "Leave Requests: 7" })] })] })] })] }));
