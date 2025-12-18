import React, { useState, useEffect } from 'react';
import { cargoApi, routeApi } from '../api/client';
import { Cargo, Route } from '../types';
import RouteMap from '../components/RouteMap';
import Alert from '../components/Alert';

const DEMO_USER_ID = 'user_demo';

export const UserCargosPage: React.FC = () => {
  const [cargos, setCargos] = useState<Cargo[]>([]);
  const [routes, setRoutes] = useState<Route[]>([]);
  const [selectedCargo, setSelectedCargo] = useState<Cargo | null>(null);
  const [selectedCargoRoute, setSelectedCargoRoute] = useState<Route | null>(null);
  const [loading, setLoading] = useState(true);
  const [alert, setAlert] = useState<{ type: 'success' | 'error'; message: string } | null>(null);

  useEffect(() => {
    fetchData();
  }, []);

  const fetchData = async () => {
    try {
      const [cargosRes, routesRes] = await Promise.all([
        cargoApi.getByUser(DEMO_USER_ID),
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

  const handleSelectCargo = (cargo: Cargo) => {
    setSelectedCargo(cargo);
    // Find the route this cargo is assigned to
    // This would require the cargo to have a routeId in the future
    setSelectedCargoRoute(null);
  };

  if (loading) return <div className="loading">Yükleniyor...</div>;

  return (
    <div className="container">
      <h1>Kargolarım</h1>

      {alert && (
        <Alert
          type={alert.type}
          message={alert.message}
          onClose={() => setAlert(null)}
        />
      )}

      {selectedCargo ? (
        <div>
          <button onClick={() => setSelectedCargo(null)}>← Geri Dön</button>
          <div className="card" style={{ marginTop: '1rem' }}>
            <h2>Kargo #{selectedCargo.id} Detayları</h2>
            <div className="grid">
              <div>
                <strong>İstasyon:</strong> {selectedCargo.stationName}
              </div>
              <div>
                <strong>Ağırlık:</strong> {selectedCargo.weight} kg
              </div>
              <div>
                <strong>Miktar:</strong> {selectedCargo.quantity}
              </div>
              <div>
                <strong>Durum:</strong> {selectedCargo.status}
              </div>
            </div>

            {selectedCargo.status === 'Assigned' && (
              <div style={{ marginTop: '2rem' }}>
                <h3>📍 Rota Bilgisi</h3>
                <p>Kargonuz bir rotaya atanmış. Rota detayları admin panelinde görüntülenebilir.</p>
              </div>
            )}

            {selectedCargo.status === 'InTransit' && (
              <div style={{ marginTop: '2rem' }}>
                <div className="alert success">
                  ✓ Kargonuz şu anda taşınıyor!
                </div>
              </div>
            )}

            {selectedCargo.status === 'Delivered' && (
              <div style={{ marginTop: '2rem' }}>
                <div className="alert success">
                  ✓ Kargonuz başarıyla teslim edildi!
                </div>
              </div>
            )}
          </div>
        </div>
      ) : (
        <div className="card">
          <h3>Kargolarım ({cargos.length})</h3>

          {cargos.length === 0 ? (
            <p>Henüz kargo göndermemişsiniz.</p>
          ) : (
            <table>
              <thead>
                <tr>
                  <th>ID</th>
                  <th>İstasyon</th>
                  <th>Ağırlık (kg)</th>
                  <th>Miktar</th>
                  <th>Durum</th>
                  <th>İşlem</th>
                </tr>
              </thead>
              <tbody>
                {cargos.map(cargo => (
                  <tr key={cargo.id}>
                    <td>{cargo.id}</td>
                    <td>{cargo.stationName}</td>
                    <td>{cargo.weight}</td>
                    <td>{cargo.quantity}</td>
                    <td>
                      <span className={`status-badge status-${cargo.status.toLowerCase()}`}>
                        {cargo.status}
                      </span>
                    </td>
                    <td>
                      <button onClick={() => handleSelectCargo(cargo)}>Detay</button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>
      )}
    </div>
  );
};

export default UserCargosPage;
