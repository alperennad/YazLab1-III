import React, { useState, useEffect } from 'react';
import { cargoApi, stationApi, routeApi } from '../api/client';
import { Cargo, Route, Station } from '../types';
import Alert from '../components/Alert';

export const CargosPage: React.FC = () => {
  const [cargos, setCargos] = useState<Cargo[]>([]);
  const [routes, setRoutes] = useState<Route[]>([]);
  const [loading, setLoading] = useState(true);
  const [alert, setAlert] = useState<{ type: 'success' | 'error'; message: string } | null>(null);
  const [filterStatus, setFilterStatus] = useState<string>('');

  useEffect(() => {
    fetchData();
  }, []);

  const fetchData = async () => {
    try {
      const [cargosRes, routesRes] = await Promise.all([
        cargoApi.getAll(),
        routeApi.getAll(),
      ]);
      setCargos(cargosRes.data);
      setRoutes(routesRes.data);
    } catch (error) {
      setAlert({ type: 'error', message: 'Veriler yüklenemedi' });
    } finally {
      setLoading(false);
    }
  };

  const getRouteInfo = (cargoId: number) => {
    return routes.find(r => r.id === cargos.find(c => c.id === cargoId)?.id);
  };

  const filteredCargos = filterStatus
    ? cargos.filter(c => c.status === filterStatus)
    : cargos;

  const statusCounts = {
    'Pending': cargos.filter(c => c.status === 'Pending').length,
    'Assigned': cargos.filter(c => c.status === 'Assigned').length,
    'InTransit': cargos.filter(c => c.status === 'InTransit').length,
    'Delivered': cargos.filter(c => c.status === 'Delivered').length,
  };

  if (loading) return <div className="loading">Yükleniyor...</div>;

  return (
    <div className="container">
      <h1>Kargolar</h1>

      {alert && (
        <Alert
          type={alert.type}
          message={alert.message}
          onClose={() => setAlert(null)}
        />
      )}

      <div className="dashboard-grid">
        <div className="stat-card">
          <h3>Bekleyen</h3>
          <div className="value">{statusCounts.Pending}</div>
        </div>
        <div className="stat-card">
          <h3>Atanmış</h3>
          <div className="value">{statusCounts.Assigned}</div>
        </div>
        <div className="stat-card">
          <h3>Taşınıyor</h3>
          <div className="value">{statusCounts.InTransit}</div>
        </div>
        <div className="stat-card">
          <h3>Teslim Edildi</h3>
          <div className="value">{statusCounts.Delivered}</div>
        </div>
      </div>

      <div className="card" style={{ marginTop: '2rem' }}>
        <h3>Filtre</h3>
        <select value={filterStatus} onChange={e => setFilterStatus(e.target.value)}>
          <option value="">Tümü</option>
          <option value="Pending">Bekleyen</option>
          <option value="Assigned">Atanmış</option>
          <option value="InTransit">Taşınıyor</option>
          <option value="Delivered">Teslim Edildi</option>
        </select>
      </div>

      <div className="card" style={{ marginTop: '2rem' }}>
        <h3>Kargolar Listesi ({filteredCargos.length})</h3>
        <table>
          <thead>
            <tr>
              <th>ID</th>
              <th>İstasyon</th>
              <th>Ağırlık (kg)</th>
              <th>Miktar</th>
              <th>Kullanıcı ID</th>
              <th>Durum</th>
            </tr>
          </thead>
          <tbody>
            {filteredCargos.map(cargo => (
              <tr key={cargo.id}>
                <td>{cargo.id}</td>
                <td>{cargo.stationName}</td>
                <td>{cargo.weight}</td>
                <td>{cargo.quantity}</td>
                <td>{cargo.userId}</td>
                <td>
                  <span className={`status-badge status-${cargo.status.toLowerCase()}`}>
                    {cargo.status}
                  </span>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default CargosPage;
