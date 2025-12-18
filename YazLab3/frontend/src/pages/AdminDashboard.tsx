import React, { useState, useEffect } from 'react';
import { stationApi, cargoApi, vehicleApi, routeApi } from '../api/client';
import { Station, Cargo, Vehicle, RouteStatistics } from '../types';

export const AdminDashboard: React.FC = () => {
  const [stats, setStats] = useState<RouteStatistics | null>(null);
  const [stations, setStations] = useState<Station[]>([]);
  const [cargos, setCargos] = useState<Cargo[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    fetchDashboardData();
  }, []);

  const fetchDashboardData = async () => {
    try {
      const [statsRes, stationsRes, cargosRes] = await Promise.all([
        routeApi.getStatistics(),
        stationApi.getAll(),
        cargoApi.getAll(),
      ]);

      setStats(statsRes.data);
      setStations(stationsRes.data);
      setCargos(cargosRes.data);
    } catch (error) {
      console.error('Dashboard verisi yüklenemedi:', error);
    } finally {
      setLoading(false);
    }
  };

  if (loading) return <div className="loading">Yükleniyor...</div>;

  return (
    <div className="container">
      <h1>Admin Dashboard</h1>

      <div className="dashboard-grid">
        <div className="stat-card">
          <h3>Toplam Rotalar</h3>
          <div className="value">{stats?.totalRoutes || 0}</div>
        </div>
        <div className="stat-card">
          <h3>Toplam Mesafe (km)</h3>
          <div className="value">{(stats?.totalDistance || 0).toFixed(0)}</div>
        </div>
        <div className="stat-card">
          <h3>Toplam Maliyet</h3>
          <div className="value">{(stats?.totalCost || 0).toFixed(2)} ₺</div>
        </div>
        <div className="stat-card">
          <h3>Tamamlanan Rotalar</h3>
          <div className="value">{stats?.completedRoutes || 0}</div>
        </div>
        <div className="stat-card">
          <h3>Toplam Kargo Ağırlığı (kg)</h3>
          <div className="value">{stats?.totalCargoWeight || 0}</div>
        </div>
        <div className="stat-card">
          <h3>Ortalama Rota Maliyeti</h3>
          <div className="value">{(stats?.averageCost || 0).toFixed(2)} ₺</div>
        </div>
      </div>

      <div className="grid">
        <div className="card">
          <h3>İstasyonlar ({stations.length})</h3>
          <p>Sistem'de tanımlı istasyonlar mevcuttur.</p>
        </div>
        <div className="card">
          <h3>Bekleyen Kargolar ({cargos.filter(c => c.status === 'Pending').length})</h3>
          <p>Rota planlamasına bekleyen kargolar mevcuttur.</p>
        </div>
      </div>
    </div>
  );
};

export default AdminDashboard;
