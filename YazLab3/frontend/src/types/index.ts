export interface Station {
  id: number;
  name: string;
  latitude: number;
  longitude: number;
}

export interface Vehicle {
  id: number;
  name: string;
  capacity: number;
  rentalCost: number;
  isRented: boolean;
}

export interface Cargo {
  id: number;
  stationId: number;
  stationName: string;
  weight: number;
  quantity: number;
  userId: string;
  status: string;
}

export interface RouteStop {
  id: number;
  stationId: number;
  stationName: string;
  latitude: number;
  longitude: number;
  sequence: number;
  distanceFromPrevious: number;
}

export interface Route {
  id: number;
  vehicleId: number;
  vehicleName: string;
  totalDistance: number;
  fuelCost: number;
  rentalCost: number;
  totalCost: number;
  totalWeight: number;
  status: string;
  stops: RouteStop[];
}

export interface RouteStatistics {
  totalRoutes: number;
  totalDistance: number;
  totalCost: number;
  averageCost: number;
  completedRoutes: number;
  totalCargoWeight: number;
}
