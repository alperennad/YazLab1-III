namespace CargoSystem.Models;

public class RouteStop
{
    public int Id { get; set; }
    public int RouteId { get; set; }
    public int StationId { get; set; }
    public int Sequence { get; set; }
    public decimal DistanceFromPrevious { get; set; } // km
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public Route? Route { get; set; }
    public Station? Station { get; set; }
}
