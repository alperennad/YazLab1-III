import React, { useState } from 'react';
import { routeApi } from '../api/client';
import { Route } from '../types';
import RouteMap from '../components/RouteMap';
import Alert from '../components/Alert';

export const UserDashboard: React.FC = () => {
  const [routes, setRoutes] = useState<Route[]>([]);
  const [selectedRoute, setSelectedRoute] = useState<Route | null>(null);
  const [loading, setLoading] = useState(true);
  const [alert, setAlert] = useState<{ type: 'success' | 'error'; message: string } | null>(null);

  React.useEffect(() => {
    fetchRoutes();
  }, []);

  const fetchRoutes = async () => {
    try {
      const response = await routeApi.getAll();
      setRoutes(response.data);
    } catch (error) {
      setAlert({ type: 'error', message: 'Rotalar yüklenemedi' });
    } finally {
      setLoading(false);
    }
  };

  if (loading) return <div className="loading">Yükleniyor...</div>;

  return (
    <div className="container">
      <h1>Kullanıcı Dashboard</h1>

      {alert && (
        <Alert
          type={alert.type}
          message={alert.message}
          onClose={() => setAlert(null)}
        />
      )}

      {selectedRoute ? (
        <div>
          <button onClick={() => setSelectedRoute(null)}>← Geri Dön</button>
          <div className="card" style={{ marginTop: '1rem' }}>
            <h2>Rota #{selectedRoute.id} - {selectedRoute.vehicleName}</h2>
            <div className="grid">
              <div>
                <strong>Toplam Mesafe:</strong> {selectedRoute.totalDistance.toFixed(2)} km
              </div>
              <div>
                <strong>Toplam Ağırlık:</strong> {selectedRoute.totalWeight} kg
              </div>
              <div>
                <strong>Durum:</strong> {selectedRoute.status}
              </div>
            </div>
          </div>

          <RouteMap stops={selectedRoute.stops} routeName={`Route ${selectedRoute.id}`} />
        </div>
      ) : (
        <>
          <div className="dashboard-grid">
            <div className="stat-card">
              <h3>Toplam Rotalar</h3>
              <div className="value">{routes.length}</div>
            </div>
            <div className="stat-card">
              <h3>Planlanmış</h3>
              <div className="value">{routes.filter(r => r.status === 'Planned').length}</div>
            </div>
            <div className="stat-card">
              <h3>Devam Ediyor</h3>
              <div className="value">{routes.filter(r => r.status === 'InProgress').length}</div>
            </div>
            <div className="stat-card">
              <h3>Tamamlandı</h3>
              <div className="value">{routes.filter(r => r.status === 'Completed').length}</div>
            </div>
          </div>

          <div className="card" style={{ marginTop: '2rem' }}>
            <h3>Rotalar ({routes.length})</h3>
            <table>
              <thead>
                <tr>
                  <th>ID</th>
                  <th>Araç</th>
                  <th>Mesafe (km)</th>
                  <th>Durum</th>
                  <th>İşlem</th>
                </tr>
              </thead>
              <tbody>
                {routes.map(route => (
                  <tr key={route.id}>
                    <td>{route.id}</td>
                    <td>{route.vehicleName}</td>
                    <td>{route.totalDistance.toFixed(2)}</td>
                    <td>{route.status}</td>
                    <td>
                      <button onClick={() => setSelectedRoute(route)}>Görüntüle</button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </>
      )}
    </div>
  );
};

export default UserDashboard;
