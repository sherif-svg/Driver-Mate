namespace DriveMate.Domain.Entities;

public enum OtpPurpose
{
    VerifyEmail = 0,
    ResetPassword = 1
}

public class EmailOtp
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public OtpPurpose Purpose { get; set; }
    public string CodeHash { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UsedAt { get; set; }
}

