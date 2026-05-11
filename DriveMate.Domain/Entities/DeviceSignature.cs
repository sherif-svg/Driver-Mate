namespace DriveMate.Domain.Entities;

public class DeviceSignature
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string DeviceHash { get; set; } = string.Empty;
    public int DailyScanCount { get; set; }
    public DateOnly LastScanDate { get; set; }

    public User? User { get; set; }
}




