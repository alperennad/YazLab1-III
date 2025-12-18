import React, { useState } from 'react';
import { BrowserRouter, Routes, Route, useNavigate } from 'react-router-dom';
import Navbar from './components/Navbar';

// Pages
import AdminDashboard from './pages/AdminDashboard';
import StationsPage from './pages/StationsPage';
import VehiclesPage from './pages/VehiclesPage';
import RoutesPage from './pages/RoutesPage';
import PlanRoutePage from './pages/PlanRoutePage';
import CargosPage from './pages/CargosPage';
import MapPage from './pages/MapPage';
import UserDashboard from './pages/UserDashboard';
import SendCargoPage from './pages/SendCargoPage';
import UserCargosPage from './pages/UserCargosPage';

// Styles
import './styles/index.css';
import './styles/layout.css';

const HomePage: React.FC = () => {
  const navigate = useNavigate();
  
  return (
    <div className="container">
      <div className="card" style={{ marginTop: '3rem', textAlign: 'center' }}>
        <h1>🚚 Kargo İşletme Sistemi</h1>
        <p style={{ fontSize: '1.1rem', marginBottom: '2rem' }}>
          Kocaeli Üniversitesi için Kargo Yönetim Platformu
        </p>
        <div className="grid">
          <button 
            onClick={() => navigate('/admin/dashboard')}
            style={{ width: '100%', cursor: 'pointer' }}
          >
            👨‍💼 Admin Paneline Git
          </button>
          <button 
            onClick={() => navigate('/user/dashboard')}
            style={{ width: '100%', cursor: 'pointer' }}
          >
            👤 Kullanıcı Paneline Git
          </button>
        </div>
      </div>
    </div>
  );
};

const App: React.FC = () => {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<HomePage />} />

        {/* Admin Routes */}
        <Route
          path="/admin/*"
          element={
            <>
              <Navbar userType="admin" />
              <Routes>
                <Route path="dashboard" element={<AdminDashboard />} />
                <Route path="stations" element={<StationsPage />} />
                <Route path="vehicles" element={<VehiclesPage />} />
                <Route path="routes" element={<RoutesPage />} />
                <Route path="plan-route" element={<PlanRoutePage />} />
                <Route path="cargos" element={<CargosPage />} />
                <Route path="map" element={<MapPage />} />
              </Routes>
            </>
          }
        />

        {/* User Routes */}
        <Route
          path="/user/*"
          element={
            <>
              <Navbar userType="user" />
              <Routes>
                <Route path="dashboard" element={<UserDashboard />} />
                <Route path="cargos" element={<UserCargosPage />} />
                <Route path="send-cargo" element={<SendCargoPage />} />
              </Routes>
            </>
          }
        />
      </Routes>
    </BrowserRouter>
  );
};

export default App;
