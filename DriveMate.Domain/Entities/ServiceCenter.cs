namespace DriveMate.Domain.Entities;

public class ServiceCenter
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string? Phone { get; set; }

    public ICollection<ServiceOffering> Services { get; set; } = new List<ServiceOffering>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}

public class ServiceOffering
{
    public Guid Id { get; set; }
    public Guid ServiceCenterId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }

    public ServiceCenter? ServiceCenter { get; set; }
}

public class Booking
{
    public Guid Id { get; set; }
    public Guid ServiceCenterId { get; set; }
    public Guid UserId { get; set; }
    public Guid? VehicleId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Status { get; set; } = "Pending"; // Pending/Confirmed/Cancelled/Completed

    public ServiceCenter? ServiceCenter { get; set; }
    public User? User { get; set; }
    public Vehicle? Vehicle { get; set; }
}




