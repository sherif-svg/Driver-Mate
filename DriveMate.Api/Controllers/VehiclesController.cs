using System.Security.Claims;
using DriveMate.Application.Common;
using DriveMate.Application.Interfaces.Persistence;
using DriveMate.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveMate.Api.Controllers;

[Authorize(Roles = "User,SuperAdmin,ContentAdmin,AnalyticsAdmin")]
[ApiController]
[Route("api/[controller]")]
public class VehiclesController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public VehiclesController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    [HttpPost]
    public async Task<IActionResult> AddVehicle([FromBody] AddVehicleDto dto, CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var brandRepo = _uow.Repository<Brand>();
        var modelRepo = _uow.Repository<Model>();

        // 1. البحث عن الماركة بالاسم، ولو مش موجودة ننشئها
        var brandName = dto.BrandName.Trim();
        var brand = await brandRepo.Query()
            .FirstOrDefaultAsync(b => b.Name.ToLower() == brandName.ToLower(), cancellationToken);

        if (brand == null)
        {
            brand = new Brand { Name = brandName };
            await brandRepo.AddAsync(brand, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);
        }

        // 2. البحث عن الموديل بالاسم تحت هذه الماركة، ولو مش موجود ننشئه
        var modelName = dto.ModelName.Trim();
        var model = await modelRepo.Query()
            .FirstOrDefaultAsync(m => m.BrandId == brand.Id && m.Name.ToLower() == modelName.ToLower(), cancellationToken);

        if (model == null)
        {
            model = new Model { BrandId = brand.Id, Name = modelName };
            await modelRepo.AddAsync(model, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);
        }

        // 3. إضافة السيارة
        var vehicle = new Vehicle
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            BrandId = brand.Id,
            ModelId = model.Id,
            Year = dto.Year,
            PlateNumber = dto.PlateNumber,
            CurrentMileage = dto.CurrentMileage
        };

        await _uow.Repository<Vehicle>().AddAsync(vehicle, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(new { vehicle.Id }, "Vehicle added successfully"));
    }

    public record AddVehicleDto(string BrandName, string ModelName, int Year, string PlateNumber, int CurrentMileage);

    [HttpGet("my")]
    public async Task<IActionResult> GetMyVehicles(int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var query = _uow.Repository<Vehicle>()
            .Query(v => v.UserId == userId)
            .Include(v => v.Brand)
            .Include(v => v.Model)
            .OrderByDescending(v => v.CurrentMileage);

        var (items, meta) = await PaginationExtensions.ToPagedAsync(query, pageNumber, pageSize, cancellationToken);

        var result = items.Select(v => new
        {
            v.Id,
            Brand = v.Brand?.Name,
            Model = v.Model?.Name,
            v.Year,
            v.PlateNumber,
            v.CurrentMileage
        });

        return Ok(ApiResponse<object>.Ok(result, pagination: meta));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetVehicle(Guid id, CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var vehicle = await _uow.Repository<Vehicle>()
            .Query(v => v.Id == id)
            .Include(v => v.Brand)
            .Include(v => v.Model)
            .FirstOrDefaultAsync(cancellationToken);

        if (vehicle == null)
        {
            return NotFound(ApiResponse<object>.Fail("Vehicle not found"));
        }

        if (!CanAccessVehicle(vehicle, userId))
        {
            return Forbid();
        }

        var payload = new
        {
            vehicle.Id,
            vehicle.UserId,
            Brand = vehicle.Brand?.Name,
            Model = vehicle.Model?.Name,
            vehicle.Year,
            vehicle.PlateNumber,
            vehicle.CurrentMileage
        };

        return Ok(ApiResponse<object>.Ok(payload));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateVehicle(Guid id, [FromBody] UpdateVehicleDto dto, CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var vehicle = await _uow.Repository<Vehicle>().GetByIdAsync(id, cancellationToken);
        if (vehicle == null)
        {
            return NotFound(ApiResponse<object>.Fail("Vehicle not found"));
        }

        if (!CanAccessVehicle(vehicle, userId))
        {
            return Forbid();
        }

        vehicle.BrandId = dto.BrandId;
        vehicle.ModelId = dto.ModelId;
        vehicle.Year = dto.Year;
        vehicle.PlateNumber = dto.PlateNumber;
        vehicle.CurrentMileage = dto.CurrentMileage;

        _uow.Repository<Vehicle>().Update(vehicle);
        await _uow.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object?>.Ok(null, "Vehicle updated"));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteVehicle(Guid id, CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var vehicle = await _uow.Repository<Vehicle>().GetByIdAsync(id, cancellationToken);
        if (vehicle == null)
        {
            return NotFound(ApiResponse<object>.Fail("Vehicle not found"));
        }

        if (!CanAccessVehicle(vehicle, userId))
        {
            return Forbid();
        }

        var hasBookings = await _uow.Repository<Booking>()
            .Query(b => b.VehicleId == id)
            .AnyAsync(cancellationToken);
        if (hasBookings)
        {
            return Conflict(ApiResponse<object>.Fail("Cannot delete a vehicle that has bookings. Cancel or reassign those bookings first."));
        }

        _uow.Repository<Vehicle>().Remove(vehicle);
        await _uow.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object?>.Ok(null, "Vehicle deleted"));
    }

    private bool CanAccessVehicle(Vehicle vehicle, Guid userId)
    {
        if (vehicle.UserId == userId)
        {
            return true;
        }

        return User.IsInRole(nameof(UserRole.SuperAdmin))
               || User.IsInRole(nameof(UserRole.ContentAdmin))
               || User.IsInRole(nameof(UserRole.AnalyticsAdmin));
    }


    public record UpdateVehicleDto(int BrandId, int ModelId, int Year, string PlateNumber, int CurrentMileage);
}
