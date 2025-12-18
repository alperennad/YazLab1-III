using CargoSystem.Dtos;
using CargoSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoSystem.Services;

public interface IVehicleService
{
    Task<List<VehicleDto>> GetAllVehiclesAsync();
    Task<VehicleDto?> GetVehicleByIdAsync(int id);
    Task<VehicleDto> CreateVehicleAsync(CreateVehicleDto dto);
    Task UpdateVehicleAsync(int id, CreateVehicleDto dto);
    Task DeleteVehicleAsync(int id);
}

public class VehicleService : IVehicleService
{
    private readonly CargoDbContext _context;

    public VehicleService(CargoDbContext context)
    {
        _context = context;
    }

    public async Task<List<VehicleDto>> GetAllVehiclesAsync()
    {
        return await _context.Vehicles
            .Select(v => new VehicleDto
            {
                Id = v.Id,
                Name = v.Name,
                Capacity = v.Capacity,
                RentalCost = v.RentalCost,
                IsRented = v.IsRented
            })
            .ToListAsync();
    }

    public async Task<VehicleDto?> GetVehicleByIdAsync(int id)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);
        return vehicle == null ? null : new VehicleDto
        {
            Id = vehicle.Id,
            Name = vehicle.Name,
            Capacity = vehicle.Capacity,
            RentalCost = vehicle.RentalCost,
            IsRented = vehicle.IsRented
        };
    }

    public async Task<VehicleDto> CreateVehicleAsync(CreateVehicleDto dto)
    {
        var vehicle = new Vehicle
        {
            Name = dto.Name,
            Capacity = dto.Capacity,
            RentalCost = dto.RentalCost,
            IsRented = true
        };

        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();

        return new VehicleDto
        {
            Id = vehicle.Id,
            Name = vehicle.Name,
            Capacity = vehicle.Capacity,
            RentalCost = vehicle.RentalCost,
            IsRented = vehicle.IsRented
        };
    }

    public async Task UpdateVehicleAsync(int id, CreateVehicleDto dto)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle == null)
            throw new KeyNotFoundException($"Vehicle with ID {id} not found");

        vehicle.Name = dto.Name;
        vehicle.Capacity = dto.Capacity;
        vehicle.RentalCost = dto.RentalCost;

        _context.Vehicles.Update(vehicle);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteVehicleAsync(int id)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle == null)
            throw new KeyNotFoundException($"Vehicle with ID {id} not found");

        _context.Vehicles.Remove(vehicle);
        await _context.SaveChangesAsync();
    }
}
