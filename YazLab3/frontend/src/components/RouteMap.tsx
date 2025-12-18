import React from 'react';
import { MapContainer, TileLayer, Marker, Popup, Polyline } from 'react-leaflet';
import L from 'leaflet';
import { RouteStop } from '../types';

interface RouteMapProps {
  stops: RouteStop[];
  routeName?: string;
}

// Leaflet marker icon fix
const defaultIcon = L.icon({
  iconUrl: 'https://unpkg.com/leaflet@1.9.4/dist/images/marker-icon.png',
  shadowUrl: 'https://unpkg.com/leaflet@1.9.4/dist/images/marker-shadow.png',
  iconSize: [25, 41],
  iconAnchor: [12, 41],
  popupAnchor: [1, -34],
  shadowSize: [41, 41],
});

export const RouteMap: React.FC<RouteMapProps> = ({ stops, routeName = 'Route' }) => {
  if (stops.length === 0) {
    return <div className="loading">Rota verisi yok</div>;
  }

  const center: [number, number] = [
    stops[0].latitude,
    stops[0].longitude,
  ];

  const polylinePoints: [number, number][] = stops.map(stop => [
    stop.latitude,
    stop.longitude,
  ]);

  return (
    <div className="map-container">
      <MapContainer center={center} zoom={10} style={{ height: '100%', width: '100%' }}>
        <TileLayer
          url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
          attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
        />
        <Polyline positions={polylinePoints} color="blue" weight={3} opacity={0.7} />
        {stops.map((stop, index) => (
          <Marker
            key={stop.id}
            position={[stop.latitude, stop.longitude]}
            icon={defaultIcon}
          >
            <Popup>
              <div>
                <strong>{index + 1}. {stop.stationName}</strong>
                <br />
                {stop.distanceFromPrevious > 0 && (
                  <>
                    Mesafe: {stop.distanceFromPrevious.toFixed(2)} km
                  </>
                )}
              </div>
            </Popup>
          </Marker>
        ))}
      </MapContainer>
    </div>
  );
};

export default RouteMap;
