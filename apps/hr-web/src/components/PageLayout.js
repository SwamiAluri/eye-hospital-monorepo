import { jsx as _jsx, jsxs as _jsxs } from "react/jsx-runtime";
export const PageLayout = ({ navbar, sidebar, children }) => (_jsxs("div", { className: "min-h-screen flex flex-col bg-beige-50", children: [navbar, _jsxs("div", { className: "flex flex-1", children: [sidebar, _jsx("main", { className: "flex-1 p-8", children: children })] })] }));
