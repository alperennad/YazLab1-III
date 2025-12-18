import React, { useState, useEffect } from 'react';
import { MapContainer, TileLayer, Marker, Popup, Polyline } from 'react-leaflet';
import L from 'leaflet';
import { routeApi, stationApi } from '../api/client';
import { Route, Station } from '../types';
import Alert from '../components/Alert';

const defaultIcon = L.icon({
  iconUrl: 'https://unpkg.com/leaflet@1.9.4/dist/images/marker-icon.png',
  shadowUrl: 'https://unpkg.com/leaflet@1.9.4/dist/images/marker-shadow.png',
  iconSize: [25, 41],
  iconAnchor: [12, 41],
  popupAnchor: [1, -34],
  shadowSize: [41, 41],
});

export const MapPage: React.FC = () => {
  const [routes, setRoutes] = useState<Route[]>([]);
  const [stations, setStations] = useState<Station[]>([]);
  const [loading, setLoading] = useState(true);
  const [alert, setAlert] = useState<{ type: 'success' | 'error'; message: string } | null>(null);

  useEffect(() => {
    fetchData();
  }, []);

  const fetchData = async () => {
    try {
      const [routesRes, stationsRes] = await Promise.all([
        routeApi.getAll(),
        stationApi.getAll(),
      ]);
      setRoutes(routesRes.data);
      setStations(stationsRes.data);
    } catch (error) {
      setAlert({ type: 'error', message: 'Veriler yüklenemedi' });
    } finally {
      setLoading(false);
    }
  };

  if (loading) return <div className="loading">Yükleniyor...</div>;

  const center: [number, number] = stations.length > 0
    ? [stations[0].latitude, stations[0].longitude]
    : [40.85, 29.7];

  const colors = ['#FF0000', '#00FF00', '#0000FF', '#FFFF00', '#FF00FF', '#00FFFF'];

  return (
    <div className="container">
      <h1>Harita Görünümü</h1>

      {alert && (
        <Alert
          type={alert.type}
          message={alert.message}
          onClose={() => setAlert(null)}
        />
      )}

      <div className="card">
        <h3>Tüm Rotalar ve İstasyonlar</h3>
      </div>

      <div className="map-container" style={{ height: '600px' }}>
        <MapContainer center={center} zoom={10} style={{ height: '100%', width: '100%' }}>
          <TileLayer
            url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
            attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
          />

          {/* Show all stations */}
          {stations.map(station => (
            <Marker
              key={`station-${station.id}`}
              position={[station.latitude, station.longitude]}
              icon={defaultIcon}
            >
              <Popup>
                <div>
                  <strong>📍 {station.name}</strong>
                  <br />
                  Lat: {station.latitude.toFixed(4)}
                  <br />
                  Lon: {station.longitude.toFixed(4)}
                </div>
              </Popup>
            </Marker>
          ))}

          {/* Show all routes */}
          {routes.map((route, routeIndex) => {
            const color = colors[routeIndex % colors.length];
            if (route.stops.length <= 1) return null;
            return (
              <Polyline
                key={`route-${route.id}`}
                positions={route.stops.map(stop => [stop.latitude, stop.longitude])}
                color={color}
                weight={3}
                opacity={0.7}
              />
            );
          })}
        </MapContainer>
      </div>

      <div className="card" style={{ marginTop: '2rem' }}>
        <h3>Rota Renk Kodu</h3>
        <div className="grid">
          {routes.map((route, index) => (
            <div key={route.id} style={{ display: 'flex', alignItems: 'center', gap: '0.5rem' }}>
              <div
                style={{
                  width: '20px',
                  height: '20px',
                  backgroundColor: colors[index % colors.length],
                  borderRadius: '3px',
                }}
              />
              <span>
                Rota {route.id} - {route.vehicleName} ({route.totalDistance.toFixed(0)} km)
              </span>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
};

export default MapPage;
