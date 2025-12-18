import React, { useState, useEffect } from 'react';
import { cargoApi, stationApi } from '../api/client';
import { Cargo, Station } from '../types';
import Alert from '../components/Alert';

// Demo user ID
const DEMO_USER_ID = 'user_demo';

export const SendCargoPage: React.FC = () => {
  const [stations, setStations] = useState<Station[]>([]);
  const [loading, setLoading] = useState(true);
  const [alert, setAlert] = useState<{ type: 'success' | 'error'; message: string } | null>(null);
  const [formData, setFormData] = useState({
    stationId: '',
    weight: 0,
    quantity: 0,
  });
  const [submitting, setSubmitting] = useState(false);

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

    if (!formData.stationId || formData.weight <= 0 || formData.quantity <= 0) {
      setAlert({ type: 'error', message: 'Lütfen tüm alanları doldurun' });
      return;
    }

    setSubmitting(true);
    try {
      await cargoApi.create({
        stationId: parseInt(formData.stationId),
        weight: formData.weight,
        quantity: formData.quantity,
        userId: DEMO_USER_ID,
      });

      setAlert({ type: 'success', message: 'Kargo başarıyla gönderildi!' });
      setFormData({ stationId: '', weight: 0, quantity: 0 });
    } catch (error) {
      setAlert({ type: 'error', message: 'Kargo gönderilirken hata oluştu' });
    } finally {
      setSubmitting(false);
    }
  };

  if (loading) return <div className="loading">Yükleniyor...</div>;

  return (
    <div className="container">
      <h1>Kargo Gönder</h1>

      {alert && (
        <Alert
          type={alert.type}
          message={alert.message}
          onClose={() => setAlert(null)}
        />
      )}

      <div className="card">
        <h3>Yeni Kargo Gönderimi</h3>
        <form onSubmit={handleSubmit}>
          <div className="form-group">
            <label>Hedef İstasyon *</label>
            <select
              value={formData.stationId}
              onChange={e => setFormData({ ...formData, stationId: e.target.value })}
              required
            >
              <option value="">-- İstasyon Seçin --</option>
              {stations.map(station => (
                <option key={station.id} value={station.id}>
                  {station.name}
                </option>
              ))}
            </select>
          </div>

          <div className="form-group">
            <label>Kargo Ağırlığı (kg) *</label>
            <input
              type="number"
              min="1"
              value={formData.weight}
              onChange={e => setFormData({ ...formData, weight: parseInt(e.target.value) })}
              required
            />
          </div>

          <div className="form-group">
            <label>Kargo Miktar *</label>
            <input
              type="number"
              min="1"
              value={formData.quantity}
              onChange={e => setFormData({ ...formData, quantity: parseInt(e.target.value) })}
              required
            />
          </div>

          <button type="submit" disabled={submitting}>
            {submitting ? '⏳ Gönderiliyor...' : '📤 Kargo Gönder'}
          </button>
        </form>
      </div>

      <div className="card" style={{ marginTop: '2rem' }}>
        <h3>📝 Bilgi</h3>
        <p>
          Kargo göndermek için hedef istasyonu, ağırlığını ve miktarını seçin.
          Kargo başarıyla kaydedildikten sonra admin tarafından planlanmış rotaya atanacaktır.
        </p>
      </div>
    </div>
  );
};

export default SendCargoPage;
