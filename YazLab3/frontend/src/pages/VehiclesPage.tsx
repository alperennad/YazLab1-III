import React, { useState, useEffect } from 'react';
import { vehicleApi } from '../api/client';
import { Vehicle } from '../types';
import Alert from '../components/Alert';

export const VehiclesPage: React.FC = () => {
  const [vehicles, setVehicles] = useState<Vehicle[]>([]);
  const [loading, setLoading] = useState(true);
  const [alert, setAlert] = useState<{ type: 'success' | 'error'; message: string } | null>(null);
  const [isFormOpen, setIsFormOpen] = useState(false);
  const [formData, setFormData] = useState({ name: '', capacity: 500, rentalCost: 200 });

  useEffect(() => {
    fetchVehicles();
  }, []);

  const fetchVehicles = async () => {
    try {
      const response = await vehicleApi.getAll();
      setVehicles(response.data);
    } catch (error) {
      setAlert({ type: 'error', message: 'Araçlar yüklenemedi' });
    } finally {
      setLoading(false);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!formData.name) {
      setAlert({ type: 'error', message: 'Araç adı gerekli' });
      return;
    }

    try {
      await vehicleApi.create(formData);
      setAlert({ type: 'success', message: 'Araç başarıyla eklendi' });
      setFormData({ name: '', capacity: 500, rentalCost: 200 });
      setIsFormOpen(false);
      fetchVehicles();
    } catch (error) {
      setAlert({ type: 'error', message: 'Araç eklenirken hata oluştu' });
    }
  };

  const handleDelete = async (id: number) => {
    if (window.confirm('Bu aracı silmek istediğinize emin misiniz?')) {
      try {
        await vehicleApi.delete(id);
        setAlert({ type: 'success', message: 'Araç silindi' });
        fetchVehicles();
      } catch (error) {
        setAlert({ type: 'error', message: 'Araç silinemedi' });
      }
    }
  };

  if (loading) return <div className="loading">Yükleniyor...</div>;

  return (
    <div className="container">
      <h1>Araçlar Yönetimi</h1>

      {alert && (
        <Alert
          type={alert.type}
          message={alert.message}
          onClose={() => setAlert(null)}
        />
      )}

      <button onClick={() => setIsFormOpen(!isFormOpen)}>
        {isFormOpen ? '❌ Formu Kapat' : '➕ Yeni Araç'}
      </button>

      {isFormOpen && (
        <div className="card" style={{ marginTop: '1rem' }}>
          <h3>Yeni Araç Ekle</h3>
          <form onSubmit={handleSubmit}>
            <div className="form-group">
              <label>Araç Adı *</label>
              <input
                type="text"
                value={formData.name}
                onChange={e => setFormData({ ...formData, name: e.target.value })}
                required
              />
            </div>
            <div className="form-group">
              <label>Kapasitesi (kg)</label>
              <input
                type="number"
                value={formData.capacity}
                onChange={e => setFormData({ ...formData, capacity: parseInt(e.target.value) })}
              />
            </div>
            <div className="form-group">
              <label>Kiralama Maliyeti (₺)</label>
              <input
                type="number"
                value={formData.rentalCost}
                onChange={e => setFormData({ ...formData, rentalCost: parseInt(e.target.value) })}
              />
            </div>
            <button type="submit">Araç Ekle</button>
          </form>
        </div>
      )}

      <div className="card" style={{ marginTop: '2rem' }}>
        <h3>Araçlar Listesi ({vehicles.length})</h3>
        <table>
          <thead>
            <tr>
              <th>ID</th>
              <th>Adı</th>
              <th>Kapasitesi (kg)</th>
              <th>Kiralama Maliyeti (₺)</th>
              <th>Durum</th>
              <th>İşlemler</th>
            </tr>
          </thead>
          <tbody>
            {vehicles.map(vehicle => (
              <tr key={vehicle.id}>
                <td>{vehicle.id}</td>
                <td>{vehicle.name}</td>
                <td>{vehicle.capacity}</td>
                <td>{vehicle.rentalCost}</td>
                <td>{vehicle.isRented ? '🔴 Kiralanmış' : '🟢 Sahibi'}</td>
                <td>
                  <button
                    className="danger"
                    onClick={() => handleDelete(vehicle.id)}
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

export default VehiclesPage;
