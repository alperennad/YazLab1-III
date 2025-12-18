using Microsoft.EntityFrameworkCore;
using CargoSystem.Models;

namespace CargoSystem.Data;

public class CargoDbContext : DbContext
{
    public CargoDbContext(DbContextOptions<CargoDbContext> options) : base(options)
    {
    }

    public DbSet<Station> Stations { get; set; }
    public DbSet<Vehicle> Vehicles { get; set; }
    public DbSet<Cargo> Cargos { get; set; }
    public DbSet<Route> Routes { get; set; }
    public DbSet<RouteStop> RouteStops { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Station
        modelBuilder.Entity<Station>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired();
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // Vehicle
        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired();
            entity.Property(e => e.Capacity).IsRequired();
            entity.Property(e => e.RentalCost).HasPrecision(10, 2);
        });

        // Cargo
        modelBuilder.Entity<Cargo>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Weight).IsRequired();
            entity.Property(e => e.Quantity).IsRequired();
            entity.Property(e => e.UserId).IsRequired();
            entity.HasOne(e => e.Station)
                .WithMany(s => s.Cargos)
                .HasForeignKey(e => e.StationId);
            entity.HasOne(e => e.Route)
                .WithMany(r => r.Cargos)
                .HasForeignKey(e => e.RouteId);
        });

        // Route
        modelBuilder.Entity<Route>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TotalDistance).HasPrecision(10, 2);
            entity.Property(e => e.FuelCost).HasPrecision(10, 2);
            entity.Property(e => e.RentalCost).HasPrecision(10, 2);
            entity.Property(e => e.TotalCost).HasPrecision(10, 2);
            entity.HasOne(e => e.Vehicle)
                .WithMany(v => v.Routes)
                .HasForeignKey(e => e.VehicleId);
        });

        // RouteStop
        modelBuilder.Entity<RouteStop>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Sequence).IsRequired();
            entity.Property(e => e.DistanceFromPrevious).HasPrecision(10, 2);
            entity.HasOne(e => e.Route)
                .WithMany(r => r.Stops)
                .HasForeignKey(e => e.RouteId);
            entity.HasOne(e => e.Station)
                .WithMany(s => s.Routes)
                .HasForeignKey(e => e.StationId);
        });

        // Seed data - Kocaeli İlçeleri
        var stations = new[]
        {
            new Station { Id = 1, Name = "Başiskele", Latitude = 40.7732, Longitude = 29.6833 },
            new Station { Id = 2, Name = "Çayırova", Latitude = 40.8245, Longitude = 29.7567 },
            new Station { Id = 3, Name = "Darıca", Latitude = 40.7833, Longitude = 29.8667 },
            new Station { Id = 4, Name = "Derince", Latitude = 40.7342, Longitude = 29.7667 },
            new Station { Id = 5, Name = "Dilovası", Latitude = 40.9167, Longitude = 29.9500 },
            new Station { Id = 6, Name = "Gebze", Latitude = 40.8950, Longitude = 29.4500 },
            new Station { Id = 7, Name = "Gölcük", Latitude = 40.6667, Longitude = 29.6333 },
            new Station { Id = 8, Name = "Kandıra", Latitude = 41.2833, Longitude = 29.5833 },
            new Station { Id = 9, Name = "Karamürsel", Latitude = 40.9500, Longitude = 29.5500 },
            new Station { Id = 10, Name = "Kartepe", Latitude = 40.7500, Longitude = 29.4333 },
            new Station { Id = 11, Name = "Körfez", Latitude = 40.6500, Longitude = 29.8333 },
            new Station { Id = 12, Name = "İzmit", Latitude = 40.7667, Longitude = 29.9333 }
        };

        modelBuilder.Entity<Station>().HasData(stations);

        // Seed vehicles - 3 default vehicles
        var vehicles = new[]
        {
            new Vehicle { Id = 1, Name = "Vehicle 1", Capacity = 500, RentalCost = 0, IsRented = false },
            new Vehicle { Id = 2, Name = "Vehicle 2", Capacity = 750, RentalCost = 0, IsRented = false },
            new Vehicle { Id = 3, Name = "Vehicle 3", Capacity = 1000, RentalCost = 0, IsRented = false }
        };

        modelBuilder.Entity<Vehicle>().HasData(vehicles);
    }
}
