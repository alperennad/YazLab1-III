namespace CargoSystem.Models;

public class Station
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<Cargo>? Cargos { get; set; }
    public ICollection<Route>? Routes { get; set; }
}
