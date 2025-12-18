namespace CargoSystem.Models;

public class Cargo
{
    public int Id { get; set; }
    public int StationId { get; set; }
    public int Weight { get; set; } // kg
    public int Quantity { get; set; }
    public string UserId { get; set; } = string.Empty;
    public CargoStatus Status { get; set; } = CargoStatus.Pending;
    public int? RouteId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public Station? Station { get; set; }
    public Route? Route { get; set; }
}

public enum CargoStatus
{
    Pending = 0,
    Assigned = 1,
    InTransit = 2,
    Delivered = 3,
    Rejected = 4
}
