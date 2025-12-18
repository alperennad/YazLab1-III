namespace CargoSystem.Dtos;

public class RouteDto
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public string VehicleName { get; set; } = string.Empty;
    public decimal TotalDistance { get; set; }
    public decimal FuelCost { get; set; }
    public decimal RentalCost { get; set; }
    public decimal TotalCost { get; set; }
    public int TotalWeight { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<RouteStopDto> Stops { get; set; } = new();
}

public class RouteStopDto
{
    public int Id { get; set; }
    public int StationId { get; set; }
    public string StationName { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int Sequence { get; set; }
    public decimal DistanceFromPrevious { get; set; }
}

public class PlanRouteRequest
{
    public int VehicleId { get; set; }
    public List<int> StationIds { get; set; } = new();
    public DateTime PlannedDate { get; set; }
}
