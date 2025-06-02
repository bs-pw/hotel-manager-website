import React from 'react';
import ReactDOM from 'react-dom/client';
import 'bootstrap/dist/css/bootstrap.min.css';
import "./styles.css"
import MainLayout from './components/layout/MainLayout';
import 'bootstrap-icons/font/bootstrap-icons.css';


const div = document.getElementById('root');
if (!div) {
  throw new Error("Root not found");
}

const root = ReactDOM.createRoot(div);
root.render(
  <React.StrictMode>
    <MainLayout />
  </React.StrictMode>
);