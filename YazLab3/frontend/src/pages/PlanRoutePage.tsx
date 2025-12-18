import React, { useState, useEffect } from 'react';
import { routeApi, vehicleApi, stationApi, cargoApi } from '../api/client';
import { Vehicle, Station, Cargo } from '../types';
import StationChecklist from '../components/StationChecklist';
import Alert from '../components/Alert';

export const PlanRoutePage: React.FC = () => {
  const [vehicles, setVehicles] = useState<Vehicle[]>([]);
  const [selectedVehicle, setSelectedVehicle] = useState<number | null>(null);
  const [selectedStations, setSelectedStations] = useState<number[]>([]);
  const [pendingCargos, setPendingCargos] = useState<Cargo[]>([]);
  const [plannedDate, setPlannedDate] = useState(new Date().toISOString().split('T')[0]);
  const [loading, setLoading] = useState(true);
  const [planning, setPlanning] = useState(false);
  const [alert, setAlert] = useState<{ type: 'success' | 'error'; message: string } | null>(null);

  useEffect(() => {
    fetchData();
  }, []);

  const fetchData = async () => {
    try {
      const [vehiclesRes, cargosRes] = await Promise.all([
        vehicleApi.getAll(),
        cargoApi.getAll(),
      ]);
      setVehicles(vehiclesRes.data);
      setPendingCargos(cargosRes.data.filter(c => c.status === 'Pending'));
    } catch (error) {
      setAlert({ type: 'error', message: 'Veriler yüklenemedi' });
    } finally {
      setLoading(false);
    }
  };

  const handlePlanRoute = async () => {
    if (!selectedVehicle || selectedStations.length === 0) {
      setAlert({ type: 'error', message: 'Araç ve istasyonları seçin' });
      return;
    }

    setPlanning(true);
    try {
      const route = await routeApi.planRoute({
        vehicleId: selectedVehicle,
        stationIds: selectedStations,
        plannedDate: new Date(plannedDate).toISOString(),
      });

      setAlert({ type: 'success', message: 'Rota başarıyla planlandı!' });
      setSelectedStations([]);
      setSelectedVehicle(null);
      fetchData();
    } catch (error: any) {
      setAlert({
        type: 'error',
        message: error.response?.data?.message || 'Rota planlanırken hata oluştu',
      });
    } finally {
      setPlanning(false);
    }
  };

  if (loading) return <div className="loading">Yükleniyor...</div>;

  return (
    <div className="container">
      <h1>Rota Planlama</h1>

      {alert && (
        <Alert
          type={alert.type}
          message={alert.message}
          onClose={() => setAlert(null)}
        />
      )}

      <div className="grid">
        <div className="card">
          <h3>Araç Seçin</h3>
          <select
            value={selectedVehicle || ''}
            onChange={e => setSelectedVehicle(parseInt(e.target.value))}
          >
            <option value="">-- Araç Seçin --</option>
            {vehicles.map(vehicle => (
              <option key={vehicle.id} value={vehicle.id}>
                {vehicle.name} ({vehicle.capacity}kg) - 
                {vehicle.isRented ? ' Kiralanmış' : ' Sahibi'}
              </option>
            ))}
          </select>

          <div className="form-group" style={{ marginTop: '1rem' }}>
            <label>Planlanan Tarih</label>
            <input
              type="date"
              value={plannedDate}
              onChange={e => setPlannedDate(e.target.value)}
            />
          </div>

          <button
            onClick={handlePlanRoute}
            disabled={planning}
            style={{ marginTop: '1rem', width: '100%' }}
          >
            {planning ? '⏳ Planlıyor...' : '✓ Rotayı Planla'}
          </button>

          <div style={{ marginTop: '1rem' }}>
            <strong>Bekleyen Kargolar:</strong> {pendingCargos.length}
          </div>
        </div>

        <div>
          <StationChecklist onSelectStations={setSelectedStations} />
        </div>
      </div>
    </div>
  );
};

export default PlanRoutePage;
