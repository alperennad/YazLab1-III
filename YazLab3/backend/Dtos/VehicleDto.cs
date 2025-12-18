namespace CargoSystem.Dtos;

public class VehicleDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public decimal RentalCost { get; set; }
    public bool IsRented { get; set; }
}

public class CreateVehicleDto
{
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public decimal RentalCost { get; set; }
}
