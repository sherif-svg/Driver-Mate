using DriveMate.Application.Interfaces.Security;
using DriveMate.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DriveMate.Persistence.Seeders;

public class DatabaseSeeder
{
    private readonly DriveMateDbContext _context;
    private readonly IPasswordHasher _passwordHasher;

    public DatabaseSeeder(DriveMateDbContext context, IPasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task SeedAsync()
    {
        if (await _context.Users.AnyAsync())
        {
            return; // Already seeded
        }

        var users = new List<User>
        {
            new User
            {
                Id = Guid.NewGuid(),
                FullName = "Super Admin",
                Email = "superadmin@drivemate.local",
                PasswordHash = _passwordHasher.HashPassword("SuperAdmin@123"),
                Role = UserRole.SuperAdmin,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Id = Guid.NewGuid(),
                FullName = "Content Admin",
                Email = "contentadmin@drivemate.local",
                PasswordHash = _passwordHasher.HashPassword("ContentAdmin@123"),
                Role = UserRole.ContentAdmin,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Id = Guid.NewGuid(),
                FullName = "Analytics Admin",
                Email = "analyticsadmin@drivemate.local",
                PasswordHash = _passwordHasher.HashPassword("AnalyticsAdmin@123"),
                Role = UserRole.AnalyticsAdmin,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Id = Guid.NewGuid(),
                FullName = "Test User",
                Email = "user@drivemate.local",
                PasswordHash = _passwordHasher.HashPassword("User@123"),
                Role = UserRole.User,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        await _context.Users.AddRangeAsync(users);
        await _context.SaveChangesAsync();

        Console.WriteLine("✅ Database seeded successfully!");
        Console.WriteLine("SuperAdmin: superadmin@drivemate.local / SuperAdmin@123");
        Console.WriteLine("ContentAdmin: contentadmin@drivemate.local / ContentAdmin@123");
        Console.WriteLine("AnalyticsAdmin: analyticsadmin@drivemate.local / AnalyticsAdmin@123");
        Console.WriteLine("User: user@drivemate.local / User@123");
    }
}


