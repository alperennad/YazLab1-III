namespace CargoSystem.Models;

public class Route
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public decimal TotalDistance { get; set; } // km
    public decimal FuelCost { get; set; }
    public decimal RentalCost { get; set; }
    public decimal TotalCost { get; set; }
    public int TotalWeight { get; set; } // kg
    public RouteStatus Status { get; set; } = RouteStatus.Planned;
    public DateTime PlannedDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public Vehicle? Vehicle { get; set; }
    public ICollection<RouteStop>? Stops { get; set; }
    public ICollection<Cargo>? Cargos { get; set; }
}

public enum RouteStatus
{
    Planned = 0,
    InProgress = 1,
    Completed = 2,
    Cancelled = 3
}
