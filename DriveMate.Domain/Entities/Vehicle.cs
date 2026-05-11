namespace DriveMate.Domain.Entities;

public class Vehicle
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public int BrandId { get; set; }
    public int ModelId { get; set; }
    public int Year { get; set; }
    public string PlateNumber { get; set; } = string.Empty;
    public int CurrentMileage { get; set; }

    public User? User { get; set; }
    public Brand? Brand { get; set; }
    public Model? Model { get; set; }
    public ICollection<MaintenanceLog> MaintenanceLogs { get; set; } = new List<MaintenanceLog>();
}

public class MaintenanceLog
{
    public Guid Id { get; set; }
    public Guid VehicleId { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? ChangedParts { get; set; }
    public int Mileage { get; set; }

    public Vehicle? Vehicle { get; set; }
}




