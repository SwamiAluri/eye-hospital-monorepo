import React from "react";
import { ToastContainer as RToastContainer } from "react-toastify";
import "react-toastify/dist/ReactToastify.css";

export const ToastContainer = () => <RToastContainer position="top-center" autoClose={3000} />;
