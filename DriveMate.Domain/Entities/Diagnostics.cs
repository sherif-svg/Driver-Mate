namespace DriveMate.Domain.Entities;

public class DiagnosticResult
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string DeviceHash { get; set; } = string.Empty;
    public string AudioPath { get; set; } = string.Empty;
    public string Result { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class RefreshToken
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? RevokedAt { get; set; }
    public string? ReplacedByToken { get; set; }

    public bool IsActive => RevokedAt == null && DateTime.UtcNow <= ExpiresAt;
    public User? User { get; set; }
}




