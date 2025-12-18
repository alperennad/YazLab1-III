namespace CargoSystem.Models;

public class Vehicle
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; } // kg
    public decimal RentalCost { get; set; }
    public bool IsRented { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<Route>? Routes { get; set; }
}
