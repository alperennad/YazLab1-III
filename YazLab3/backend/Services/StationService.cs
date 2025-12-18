using CargoSystem.Dtos;
using CargoSystem.Models;

namespace CargoSystem.Services;

public interface IStationService
{
    Task<List<StationDto>> GetAllStationsAsync();
    Task<StationDto?> GetStationByIdAsync(int id);
    Task<StationDto> CreateStationAsync(CreateStationDto dto);
    Task UpdateStationAsync(int id, CreateStationDto dto);
    Task DeleteStationAsync(int id);
}

public class StationService : IStationService
{
    private readonly CargoDbContext _context;

    public StationService(CargoDbContext context)
    {
        _context = context;
    }

    public async Task<List<StationDto>> GetAllStationsAsync()
    {
        return await _context.Stations
            .Select(s => new StationDto
            {
                Id = s.Id,
                Name = s.Name,
                Latitude = s.Latitude,
                Longitude = s.Longitude
            })
            .ToListAsync();
    }

    public async Task<StationDto?> GetStationByIdAsync(int id)
    {
        var station = await _context.Stations.FindAsync(id);
        return station == null ? null : new StationDto
        {
            Id = station.Id,
            Name = station.Name,
            Latitude = station.Latitude,
            Longitude = station.Longitude
        };
    }

    public async Task<StationDto> CreateStationAsync(CreateStationDto dto)
    {
        var station = new Station
        {
            Name = dto.Name,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude
        };

        _context.Stations.Add(station);
        await _context.SaveChangesAsync();

        return new StationDto
        {
            Id = station.Id,
            Name = station.Name,
            Latitude = station.Latitude,
            Longitude = station.Longitude
        };
    }

    public async Task UpdateStationAsync(int id, CreateStationDto dto)
    {
        var station = await _context.Stations.FindAsync(id);
        if (station == null)
            throw new KeyNotFoundException($"Station with ID {id} not found");

        station.Name = dto.Name;
        station.Latitude = dto.Latitude;
        station.Longitude = dto.Longitude;

        _context.Stations.Update(station);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteStationAsync(int id)
    {
        var station = await _context.Stations.FindAsync(id);
        if (station == null)
            throw new KeyNotFoundException($"Station with ID {id} not found");

        _context.Stations.Remove(station);
        await _context.SaveChangesAsync();
    }
}
