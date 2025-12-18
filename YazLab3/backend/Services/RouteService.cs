using CargoSystem.Dtos;
using CargoSystem.Models;
using CargoSystem.Data;
using Microsoft.EntityFrameworkCore;

namespace CargoSystem.Services;

public interface IRouteService
{
    Task<List<RouteDto>> GetAllRoutesAsync();
    Task<RouteDto?> GetRouteByIdAsync(int id);
    Task<RouteDto?> PlanRouteAsync(int vehicleId, List<int> stationIds, DateTime plannedDate);
    Task UpdateRouteStatusAsync(int routeId, RouteStatus status);
    Task<List<RouteDto>> GetVehicleRoutesAsync(int vehicleId);
    Task<RouteStatisticsDto> GetRoutesStatisticsAsync();
}

public class RouteService : IRouteService
{
    private readonly CargoDbContext _context;
    private readonly IRoutingAlgorithm _routingAlgorithm;
    private readonly ICargoService _cargoService;

    public RouteService(
        CargoDbContext context,
        IRoutingAlgorithm routingAlgorithm,
        ICargoService cargoService)
    {
        _context = context;
        _routingAlgorithm = routingAlgorithm;
        _cargoService = cargoService;
    }

    public async Task<List<RouteDto>> GetAllRoutesAsync()
    {
        return await _context.Routes
            .Include(r => r.Vehicle)
            .Include(r => r.Stops)
            .ThenInclude(s => s.Station)
            .Select(r => new RouteDto
            {
                Id = r.Id,
                VehicleId = r.VehicleId,
                VehicleName = r.Vehicle!.Name,
                TotalDistance = r.TotalDistance,
                FuelCost = r.FuelCost,
                RentalCost = r.RentalCost,
                TotalCost = r.TotalCost,
                TotalWeight = r.TotalWeight,
                Status = r.Status.ToString(),
                Stops = r.Stops!
                    .OrderBy(s => s.Sequence)
                    .Select(s => new RouteStopDto
                    {
                        Id = s.Id,
                        StationId = s.StationId,
                        StationName = s.Station!.Name,
                        Latitude = s.Station.Latitude,
                        Longitude = s.Station.Longitude,
                        Sequence = s.Sequence,
                        DistanceFromPrevious = s.DistanceFromPrevious
                    })
                    .ToList()
            })
            .ToListAsync();
    }

    public async Task<RouteDto?> GetRouteByIdAsync(int id)
    {
        var route = await _context.Routes
            .Include(r => r.Vehicle)
            .Include(r => r.Stops)
            .ThenInclude(s => s.Station)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (route == null)
            return null;

        return new RouteDto
        {
            Id = route.Id,
            VehicleId = route.VehicleId,
            VehicleName = route.Vehicle!.Name,
            TotalDistance = route.TotalDistance,
            FuelCost = route.FuelCost,
            RentalCost = route.RentalCost,
            TotalCost = route.TotalCost,
            TotalWeight = route.TotalWeight,
            Status = route.Status.ToString(),
            Stops = route.Stops!
                .OrderBy(s => s.Sequence)
                .Select(s => new RouteStopDto
                {
                    Id = s.Id,
                    StationId = s.StationId,
                    StationName = s.Station!.Name,
                    Latitude = s.Station.Latitude,
                    Longitude = s.Station.Longitude,
                    Sequence = s.Sequence,
                    DistanceFromPrevious = s.DistanceFromPrevious
                })
                .ToList()
        };
    }

    public async Task<RouteDto?> PlanRouteAsync(int vehicleId, List<int> stationIds, DateTime plannedDate)
    {
        var vehicle = await _context.Vehicles.FindAsync(vehicleId);
        if (vehicle == null)
            throw new KeyNotFoundException($"Vehicle with ID {vehicleId} not found");

        // İstasyonları getir
        var stations = await _context.Stations
            .Where(s => stationIds.Contains(s.Id))
            .ToListAsync();

        if (stations.Count == 0)
            throw new InvalidOperationException("No valid stations provided");

        // Rotayı optimize et
        var optimizedRoute = _routingAlgorithm.OptimizeRoute(stations);

        // Mesafeleri ve maliyetleri hesapla
        var route = new Route
        {
            VehicleId = vehicleId,
            PlannedDate = plannedDate,
            Status = RouteStatus.Planned
        };

        var totalDistance = 0.0;
        var previousStation = optimizedRoute[0];

        for (int i = 1; i < optimizedRoute.Count; i++)
        {
            var currentStation = optimizedRoute[i];
            var distance = _routingAlgorithm.CalculateDistance(previousStation, currentStation);
            totalDistance += distance;

            var stop = new RouteStop
            {
                StationId = currentStation.Id,
                Sequence = i,
                DistanceFromPrevious = (decimal)distance
            };

            route.Stops!.Add(stop);
            previousStation = currentStation;
        }

        route.TotalDistance = (decimal)totalDistance;
        route.FuelCost = route.TotalDistance; // 1 unit per km
        route.RentalCost = vehicle.IsRented ? vehicle.RentalCost : 0;
        route.TotalCost = route.FuelCost + route.RentalCost;

        // Kargolar listesini ekle
        var cargoList = await _context.Cargos
            .Where(c => stationIds.Contains(c.StationId) && c.Status == CargoStatus.Pending)
            .ToListAsync();

        route.TotalWeight = cargoList.Sum(c => c.Weight);
        
        foreach (var cargo in cargoList)
        {
            cargo.RouteId = route.Id;
            cargo.Status = CargoStatus.Assigned;
        }

        _context.Routes.Add(route);
        _context.Cargos.UpdateRange(cargoList);
        await _context.SaveChangesAsync();

        return await GetRouteByIdAsync(route.Id);
    }

    public async Task UpdateRouteStatusAsync(int routeId, RouteStatus status)
    {
        var route = await _context.Routes.FindAsync(routeId);
        if (route == null)
            throw new KeyNotFoundException($"Route with ID {routeId} not found");

        route.Status = status;

        // Kargolar'ın statusunu güncelle
        var cargos = await _context.Cargos
            .Where(c => c.RouteId == routeId)
            .ToListAsync();

        var newCargoStatus = status == RouteStatus.Completed ? CargoStatus.Delivered :
                            status == RouteStatus.InProgress ? CargoStatus.InTransit :
                            CargoStatus.Assigned;

        foreach (var cargo in cargos)
        {
            cargo.Status = newCargoStatus;
        }

        _context.Routes.Update(route);
        _context.Cargos.UpdateRange(cargos);
        await _context.SaveChangesAsync();
    }

    public async Task<List<RouteDto>> GetVehicleRoutesAsync(int vehicleId)
    {
        return await _context.Routes
            .Where(r => r.VehicleId == vehicleId)
            .Include(r => r.Vehicle)
            .Include(r => r.Stops)
            .ThenInclude(s => s.Station)
            .Select(r => new RouteDto
            {
                Id = r.Id,
                VehicleId = r.VehicleId,
                VehicleName = r.Vehicle!.Name,
                TotalDistance = r.TotalDistance,
                FuelCost = r.FuelCost,
                RentalCost = r.RentalCost,
                TotalCost = r.TotalCost,
                TotalWeight = r.TotalWeight,
                Status = r.Status.ToString(),
                Stops = r.Stops!
                    .OrderBy(s => s.Sequence)
                    .Select(s => new RouteStopDto
                    {
                        Id = s.Id,
                        StationId = s.StationId,
                        StationName = s.Station!.Name,
                        Latitude = s.Station.Latitude,
                        Longitude = s.Station.Longitude,
                        Sequence = s.Sequence,
                        DistanceFromPrevious = s.DistanceFromPrevious
                    })
                    .ToList()
            })
            .ToListAsync();
    }

    public async Task<RouteStatisticsDto> GetRoutesStatisticsAsync()
    {
        var routes = await _context.Routes
            .Include(r => r.Vehicle)
            .Include(r => r.Cargos)
            .ToListAsync();

        return new RouteStatisticsDto
        {
            TotalRoutes = routes.Count,
            TotalDistance = routes.Sum(r => (double)r.TotalDistance),
            TotalCost = routes.Sum(r => r.TotalCost),
            AverageCost = routes.Count > 0 ? routes.Average(r => r.TotalCost) : 0,
            CompletedRoutes = routes.Count(r => r.Status == RouteStatus.Completed),
            TotalCargoWeight = routes.Sum(r => r.TotalWeight)
        };
    }
}

public class RouteStatisticsDto
{
    public int TotalRoutes { get; set; }
    public double TotalDistance { get; set; }
    public decimal TotalCost { get; set; }
    public decimal AverageCost { get; set; }
    public int CompletedRoutes { get; set; }
    public int TotalCargoWeight { get; set; }
}
