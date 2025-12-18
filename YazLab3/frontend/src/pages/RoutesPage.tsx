import React, { useState, useEffect } from 'react';
import { routeApi, vehicleApi } from '../api/client';
import { Route, Vehicle } from '../types';
import RouteMap from '../components/RouteMap';
import Alert from '../components/Alert';

export const RoutesPage: React.FC = () => {
  const [routes, setRoutes] = useState<Route[]>([]);
  const [selectedRoute, setSelectedRoute] = useState<Route | null>(null);
  const [loading, setLoading] = useState(true);
  const [alert, setAlert] = useState<{ type: 'success' | 'error'; message: string } | null>(null);

  useEffect(() => {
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

  const handleStatusUpdate = async (routeId: number, newStatus: string) => {
    try {
      await routeApi.updateStatus(routeId, newStatus);
      setAlert({ type: 'success', message: 'Rota durumu güncellendi' });
      fetchRoutes();
    } catch (error) {
      setAlert({ type: 'error', message: 'Rota durumu güncellenemedi' });
    }
  };

  if (loading) return <div className="loading">Yükleniyor...</div>;

  return (
    <div className="container">
      <h1>Rotalar</h1>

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
            <h2>{selectedRoute.vehicleName} - Rota #{selectedRoute.id}</h2>
            <div className="grid">
              <div>
                <strong>Toplam Mesafe:</strong> {selectedRoute.totalDistance.toFixed(2)} km
              </div>
              <div>
                <strong>Yakıt Maliyeti:</strong> {selectedRoute.fuelCost.toFixed(2)} ₺
              </div>
              <div>
                <strong>Kiralama Maliyeti:</strong> {selectedRoute.rentalCost.toFixed(2)} ₺
              </div>
              <div>
                <strong>Toplam Maliyet:</strong> {selectedRoute.totalCost.toFixed(2)} ₺
              </div>
              <div>
                <strong>Toplam Ağırlık:</strong> {selectedRoute.totalWeight} kg
              </div>
              <div>
                <strong>Durum:</strong> {selectedRoute.status}
              </div>
            </div>

            <div style={{ marginTop: '1rem' }}>
              <select
                onChange={e => handleStatusUpdate(selectedRoute.id, e.target.value)}
                value={selectedRoute.status}
              >
                <option value="Planned">Planlandı</option>
                <option value="InProgress">Devam Ediyor</option>
                <option value="Completed">Tamamlandı</option>
                <option value="Cancelled">İptal Edildi</option>
              </select>
            </div>
          </div>

          <RouteMap stops={selectedRoute.stops} routeName={`Route ${selectedRoute.id}`} />

          <div className="card" style={{ marginTop: '1rem' }}>
            <h3>Duraklar</h3>
            <table>
              <thead>
                <tr>
                  <th>Sıra</th>
                  <th>İstasyon</th>
                  <th>Önceki Durağa Uzaklık (km)</th>
                </tr>
              </thead>
              <tbody>
                {selectedRoute.stops.map((stop, index) => (
                  <tr key={stop.id}>
                    <td>{stop.sequence}</td>
                    <td>{stop.stationName}</td>
                    <td>{stop.distanceFromPrevious.toFixed(2)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      ) : (
        <div className="card">
          <h3>Rotalar Listesi ({routes.length})</h3>
          <table>
            <thead>
              <tr>
                <th>ID</th>
                <th>Araç</th>
                <th>Mesafe (km)</th>
                <th>Toplam Maliyet (₺)</th>
                <th>Ağırlık (kg)</th>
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
                  <td>{route.totalCost.toFixed(2)}</td>
                  <td>{route.totalWeight}</td>
                  <td>{route.status}</td>
                  <td>
                    <button onClick={() => setSelectedRoute(route)}>Görüntüle</button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
};

export default RoutesPage;
