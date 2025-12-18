import React from 'react';
import { Link } from 'react-router-dom';

interface NavbarProps {
  userType: 'admin' | 'user';
}

export const Navbar: React.FC<NavbarProps> = ({ userType }) => {
  return (
    <header>
      <div className="container">
        <h1>🚚 Kargo İşletme Sistemi</h1>
        <nav>
          {userType === 'admin' ? (
            <>
              <Link to="/admin/dashboard" className="nav-link">Dashboard</Link>
              <Link to="/admin/stations" className="nav-link">İstasyonlar</Link>
              <Link to="/admin/vehicles" className="nav-link">Araçlar</Link>
              <Link to="/admin/routes" className="nav-link">Rotalar</Link>
              <Link to="/admin/plan-route" className="nav-link">Rota Planla</Link>
              <Link to="/admin/cargos" className="nav-link">Kargolar</Link>
              <Link to="/admin/map" className="nav-link">Harita</Link>
            </>
          ) : (
            <>
              <Link to="/user/dashboard" className="nav-link">Dashboard</Link>
              <Link to="/user/cargos" className="nav-link">Kargolarım</Link>
              <Link to="/user/send-cargo" className="nav-link">Kargo Gönder</Link>
            </>
          )}
        </nav>
      </div>
    </header>
  );
};

export default Navbar;
