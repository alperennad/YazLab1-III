using CargoSystem.Dtos;
using CargoSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoSystem.Services;

public interface ICargoService
{
    Task<List<CargoDto>> GetAllCargosAsync();
    Task<List<CargoDto>> GetCargosByStationAsync(int stationId);
    Task<List<CargoDto>> GetUserCargosAsync(string userId);
    Task<CargoDto?> GetCargoByIdAsync(int id);
    Task<CargoDto> CreateCargoAsync(CreateCargoDto dto);
    Task UpdateCargoStatusAsync(int id, CargoStatus status);
    Task DeleteCargoAsync(int id);
}

public class CargoService : ICargoService
{
    private readonly CargoDbContext _context;

    public CargoService(CargoDbContext context)
    {
        _context = context;
    }

    public async Task<List<CargoDto>> GetAllCargosAsync()
    {
        return await _context.Cargos
            .Include(c => c.Station)
            .Select(c => new CargoDto
            {
                Id = c.Id,
                StationId = c.StationId,
                StationName = c.Station!.Name,
                Weight = c.Weight,
                Quantity = c.Quantity,
                UserId = c.UserId,
                Status = c.Status.ToString()
            })
            .ToListAsync();
    }

    public async Task<List<CargoDto>> GetCargosByStationAsync(int stationId)
    {
        return await _context.Cargos
            .Where(c => c.StationId == stationId)
            .Include(c => c.Station)
            .Select(c => new CargoDto
            {
                Id = c.Id,
                StationId = c.StationId,
                StationName = c.Station!.Name,
                Weight = c.Weight,
                Quantity = c.Quantity,
                UserId = c.UserId,
                Status = c.Status.ToString()
            })
            .ToListAsync();
    }

    public async Task<List<CargoDto>> GetUserCargosAsync(string userId)
    {
        return await _context.Cargos
            .Where(c => c.UserId == userId)
            .Include(c => c.Station)
            .Select(c => new CargoDto
            {
                Id = c.Id,
                StationId = c.StationId,
                StationName = c.Station!.Name,
                Weight = c.Weight,
                Quantity = c.Quantity,
                UserId = c.UserId,
                Status = c.Status.ToString()
            })
            .ToListAsync();
    }

    public async Task<CargoDto?> GetCargoByIdAsync(int id)
    {
        var cargo = await _context.Cargos
            .Include(c => c.Station)
            .FirstOrDefaultAsync(c => c.Id == id);

        return cargo == null ? null : new CargoDto
        {
            Id = cargo.Id,
            StationId = cargo.StationId,
            StationName = cargo.Station!.Name,
            Weight = cargo.Weight,
            Quantity = cargo.Quantity,
            UserId = cargo.UserId,
            Status = cargo.Status.ToString()
        };
    }

    public async Task<CargoDto> CreateCargoAsync(CreateCargoDto dto)
    {
        var station = await _context.Stations.FindAsync(dto.StationId);
        if (station == null)
            throw new KeyNotFoundException($"Station with ID {dto.StationId} not found");

        var cargo = new Cargo
        {
            StationId = dto.StationId,
            Weight = dto.Weight,
            Quantity = dto.Quantity,
            UserId = dto.UserId,
            Status = CargoStatus.Pending
        };

        _context.Cargos.Add(cargo);
        await _context.SaveChangesAsync();

        return new CargoDto
        {
            Id = cargo.Id,
            StationId = cargo.StationId,
            StationName = station.Name,
            Weight = cargo.Weight,
            Quantity = cargo.Quantity,
            UserId = cargo.UserId,
            Status = cargo.Status.ToString()
        };
    }

    public async Task UpdateCargoStatusAsync(int id, CargoStatus status)
    {
        var cargo = await _context.Cargos.FindAsync(id);
        if (cargo == null)
            throw new KeyNotFoundException($"Cargo with ID {id} not found");

        cargo.Status = status;
        _context.Cargos.Update(cargo);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteCargoAsync(int id)
    {
        var cargo = await _context.Cargos.FindAsync(id);
        if (cargo == null)
            throw new KeyNotFoundException($"Cargo with ID {id} not found");

        _context.Cargos.Remove(cargo);
        await _context.SaveChangesAsync();
    }
}
