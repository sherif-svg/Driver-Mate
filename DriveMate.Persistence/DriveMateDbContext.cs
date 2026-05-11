using DriveMate.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DriveMate.Persistence;

public class DriveMateDbContext : DbContext
{
    public DriveMateDbContext(DbContextOptions<DriveMateDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<UserPreference> UserPreferences => Set<UserPreference>();
    public DbSet<DeviceSignature> DeviceSignatures => Set<DeviceSignature>();
    public DbSet<EmailOtp> EmailOtps => Set<EmailOtp>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Model> Models => Set<Model>();
    public DbSet<ModelSpec> ModelSpecs => Set<ModelSpec>();
    public DbSet<ModelTag> ModelTags => Set<ModelTag>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<MaintenanceLog> MaintenanceLogs => Set<MaintenanceLog>();
    public DbSet<ServiceCenter> ServiceCenters => Set<ServiceCenter>();
    public DbSet<ServiceOffering> ServiceOfferings => Set<ServiceOffering>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<PostImage> PostImages => Set<PostImage>();
    public DbSet<DiagnosticResult> DiagnosticResults => Set<DiagnosticResult>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<EmailOtp>()
            .HasIndex(o => new { o.Email, o.Purpose, o.ExpiresAt });

        modelBuilder.Entity<User>()
            .HasOne(u => u.Preference)
            .WithOne(p => p.User!)
            .HasForeignKey<UserPreference>(p => p.UserId);

        modelBuilder.Entity<User>()
            .HasMany(u => u.DeviceSignatures)
            .WithOne(d => d.User!)
            .HasForeignKey(d => d.UserId);

        modelBuilder.Entity<User>()
            .HasMany(u => u.Vehicles)
            .WithOne(v => v.User!)
            .HasForeignKey(v => v.UserId);

        modelBuilder.Entity<User>()
            .HasMany(u => u.RefreshTokens)
            .WithOne(r => r.User!)
            .HasForeignKey(r => r.UserId);

        modelBuilder.Entity<Brand>()
            .HasMany(b => b.Models)
            .WithOne(m => m.Brand!)
            .HasForeignKey(m => m.BrandId);

        modelBuilder.Entity<Model>()
            .HasMany(m => m.Specs)
            .WithOne(s => s.Model!)
            .HasForeignKey(s => s.ModelId);

        modelBuilder.Entity<Model>()
            .HasMany(m => m.Tags)
            .WithOne(t => t.Model!)
            .HasForeignKey(t => t.ModelId);

        modelBuilder.Entity<Vehicle>()
            .HasMany(v => v.MaintenanceLogs)
            .WithOne(l => l.Vehicle!)
            .HasForeignKey(l => l.VehicleId);

        modelBuilder.Entity<ServiceCenter>()
            .HasMany(sc => sc.Services)
            .WithOne(s => s.ServiceCenter!)
            .HasForeignKey(s => s.ServiceCenterId);

        modelBuilder.Entity<ServiceCenter>()
            .HasMany(sc => sc.Bookings)
            .WithOne(b => b.ServiceCenter!)
            .HasForeignKey(b => b.ServiceCenterId);

        modelBuilder.Entity<Post>()
            .HasMany(p => p.Images)
            .WithOne(i => i.Post!)
            .HasForeignKey(i => i.PostId);

        modelBuilder.Entity<ServiceOffering>()
            .Property(s => s.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<DeviceSignature>()
            .Property(d => d.LastScanDate)
            .HasConversion(
                d => d.ToDateTime(TimeOnly.MinValue),
                dt => DateOnly.FromDateTime(dt));

        // Seed roles via users (default admins) will be added from Infrastructure seeder.
    }
}




