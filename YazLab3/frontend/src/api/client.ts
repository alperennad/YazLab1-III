import axios from 'axios';
import { Station, Vehicle, Cargo, Route, RouteStatistics } from '../types';

const API_BASE_URL = 'http://localhost:5000/api';

const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Stations
export const stationApi = {
  getAll: () => apiClient.get<Station[]>('/stations'),
  getById: (id: number) => apiClient.get<Station>(`/stations/${id}`),
  create: (data: Omit<Station, 'id'>) => apiClient.post<Station>('/stations', data),
  update: (id: number, data: Omit<Station, 'id'>) => apiClient.put(`/stations/${id}`, data),
  delete: (id: number) => apiClient.delete(`/stations/${id}`),
};

// Vehicles
export const vehicleApi = {
  getAll: () => apiClient.get<Vehicle[]>('/vehicles'),
  getById: (id: number) => apiClient.get<Vehicle>(`/vehicles/${id}`),
  create: (data: Omit<Vehicle, 'id'>) => apiClient.post<Vehicle>('/vehicles', data),
  update: (id: number, data: Omit<Vehicle, 'id'>) => apiClient.put(`/vehicles/${id}`, data),
  delete: (id: number) => apiClient.delete(`/vehicles/${id}`),
};

// Cargos
export const cargoApi = {
  getAll: () => apiClient.get<Cargo[]>('/cargos'),
  getById: (id: number) => apiClient.get<Cargo>(`/cargos/${id}`),
  getByStation: (stationId: number) => apiClient.get<Cargo[]>(`/cargos/station/${stationId}`),
  getByUser: (userId: string) => apiClient.get<Cargo[]>(`/cargos/user/${userId}`),
  create: (data: Omit<Cargo, 'id'>) => apiClient.post<Cargo>('/cargos', data),
  updateStatus: (id: number, status: string) => apiClient.put(`/cargos/${id}/status/${status}`),
  delete: (id: number) => apiClient.delete(`/cargos/${id}`),
};

// Routes
export const routeApi = {
  getAll: () => apiClient.get<Route[]>('/routes'),
  getById: (id: number) => apiClient.get<Route>(`/routes/${id}`),
  getByVehicle: (vehicleId: number) => apiClient.get<Route[]>(`/routes/vehicle/${vehicleId}`),
  planRoute: (data: { vehicleId: number; stationIds: number[]; plannedDate: string }) =>
    apiClient.post<Route>('/routes/plan', data),
  updateStatus: (id: number, status: string) => apiClient.put(`/routes/${id}/status/${status}`),
  getStatistics: () => apiClient.get<RouteStatistics>('/routes/statistics'),
};

export default apiClient;
