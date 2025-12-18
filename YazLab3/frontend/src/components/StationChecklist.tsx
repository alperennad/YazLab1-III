import React, { useState, useEffect } from 'react';
import { stationApi } from '../api/client';
import { Station } from '../types';

interface StationChecklistProps {
  onSelectStations: (stationIds: number[]) => void;
}

export const StationChecklist: React.FC<StationChecklistProps> = ({ onSelectStations }) => {
  const [stations, setStations] = useState<Station[]>([]);
  const [selectedStations, setSelectedStations] = useState<number[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    fetchStations();
  }, []);

  const fetchStations = async () => {
    try {
      const response = await stationApi.getAll();
      setStations(response.data);
    } catch (error) {
      console.error('İstasyonlar yüklenemedi:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleCheckChange = (stationId: number) => {
    const newSelected = selectedStations.includes(stationId)
      ? selectedStations.filter(id => id !== stationId)
      : [...selectedStations, stationId];

    setSelectedStations(newSelected);
    onSelectStations(newSelected);
  };

  if (loading) return <div className="loading">Yükleniyor...</div>;

  return (
    <div className="card">
      <h3>İstasyonları Seçin</h3>
      <div style={{ maxHeight: '400px', overflowY: 'auto' }}>
        {stations.map(station => (
          <div key={station.id} className="form-group">
            <label>
              <input
                type="checkbox"
                checked={selectedStations.includes(station.id)}
                onChange={() => handleCheckChange(station.id)}
              />
              {' '}{station.name}
            </label>
          </div>
        ))}
      </div>
      <div className="success" style={{ marginTop: '1rem' }}>
        Seçilen istasyon sayısı: {selectedStations.length}
      </div>
    </div>
  );
};

export default StationChecklist;
