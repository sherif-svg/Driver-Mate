namespace DriveMate.Domain.Entities;

public class UserPreference
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public bool NotificationsEnabled { get; set; } = true;
    public string Theme { get; set; } = "light";

    public User? User { get; set; }
}




