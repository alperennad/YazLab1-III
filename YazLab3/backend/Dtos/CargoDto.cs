namespace CargoSystem.Dtos;

public class CargoDto
{
    public int Id { get; set; }
    public int StationId { get; set; }
    public string StationName { get; set; } = string.Empty;
    public int Weight { get; set; }
    public int Quantity { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public class CreateCargoDto
{
    public int StationId { get; set; }
    public int Weight { get; set; }
    public int Quantity { get; set; }
    public string UserId { get; set; } = string.Empty;
}
