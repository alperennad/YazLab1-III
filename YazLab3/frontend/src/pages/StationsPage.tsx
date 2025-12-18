import React, { useState, useEffect } from 'react';
import { stationApi } from '../api/client';
import { Station } from '../types';
import Alert from '../components/Alert';

export const StationsPage: React.FC = () => {
  const [stations, setStations] = useState<Station[]>([]);
  const [loading, setLoading] = useState(true);
  const [alert, setAlert] = useState<{ type: 'success' | 'error'; message: string } | null>(null);
  const [isFormOpen, setIsFormOpen] = useState(false);
  const [formData, setFormData] = useState({ name: '', latitude: 0, longitude: 0 });

  useEffect(() => {
    fetchStations();
  }, []);

  const fetchStations = async () => {
    try {
      const response = await stationApi.getAll();
      setStations(response.data);
    } catch (error) {
      setAlert({ type: 'error', message: 'İstasyonlar yüklenemedi' });
    } finally {
      setLoading(false);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!formData.name) {
      setAlert({ type: 'error', message: 'İstasyon adı gerekli' });
      return;
    }

    try {
      await stationApi.create(formData);
      setAlert({ type: 'success', message: 'İstasyon başarıyla eklendi' });
      setFormData({ name: '', latitude: 0, longitude: 0 });
      setIsFormOpen(false);
      fetchStations();
    } catch (error) {
      setAlert({ type: 'error', message: 'İstasyon eklenirken hata oluştu' });
    }
  };

  const handleDelete = async (id: number) => {
    if (window.confirm('Bu istasyonu silmek istediğinize emin misiniz?')) {
      try {
        await stationApi.delete(id);
        setAlert({ type: 'success', message: 'İstasyon silindi' });
        fetchStations();
      } catch (error) {
        setAlert({ type: 'error', message: 'İstasyon silinemedi' });
      }
    }
  };

  if (loading) return <div className="loading">Yükleniyor...</div>;

  return (
    <div className="container">
      <h1>İstasyonlar Yönetimi</h1>

      {alert && (
        <Alert
          type={alert.type}
          message={alert.message}
          onClose={() => setAlert(null)}
        />
      )}

      <button onClick={() => setIsFormOpen(!isFormOpen)}>
        {isFormOpen ? '❌ Formu Kapat' : '➕ Yeni İstasyon'}
      </button>

      {isFormOpen && (
        <div className="card" style={{ marginTop: '1rem' }}>
          <h3>Yeni İstasyon Ekle</h3>
          <form onSubmit={handleSubmit}>
            <div className="form-group">
              <label>İstasyon Adı *</label>
              <input
                type="text"
                value={formData.name}
                onChange={e => setFormData({ ...formData, name: e.target.value })}
                required
              />
            </div>
            <div className="form-group">
              <label>Latitude</label>
              <input
                type="number"
                step="0.0001"
                value={formData.latitude}
                onChange={e => setFormData({ ...formData, latitude: parseFloat(e.target.value) })}
              />
            </div>
            <div className="form-group">
              <label>Longitude</label>
              <input
                type="number"
                step="0.0001"
                value={formData.longitude}
                onChange={e => setFormData({ ...formData, longitude: parseFloat(e.target.value) })}
              />
            </div>
            <button type="submit">İstasyon Ekle</button>
          </form>
        </div>
      )}

      <div className="card" style={{ marginTop: '2rem' }}>
        <h3>İstasyonlar Listesi ({stations.length})</h3>
        <table>
          <thead>
            <tr>
              <th>ID</th>
              <th>Adı</th>
              <th>Latitude</th>
              <th>Longitude</th>
              <th>İşlemler</th>
            </tr>
          </thead>
          <tbody>
            {stations.map(station => (
              <tr key={station.id}>
                <td>{station.id}</td>
                <td>{station.name}</td>
                <td>{station.latitude.toFixed(4)}</td>
                <td>{station.longitude.toFixed(4)}</td>
                <td>
                  <button
                    className="danger"
                    onClick={() => handleDelete(station.id)}
                  >
                    Sil
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default StationsPage;
