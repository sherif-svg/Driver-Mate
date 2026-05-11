namespace DriveMate.Domain.Entities;

public enum UserRole
{
    User = 0,
    SuperAdmin = 1,
    ContentAdmin = 2,
    AnalyticsAdmin = 3
}

public class User
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? ProfileImageUrl { get; set; }
    public UserRole Role { get; set; } = UserRole.User;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public UserPreference? Preference { get; set; }
    public ICollection<DeviceSignature> DeviceSignatures { get; set; } = new List<DeviceSignature>();
    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}




