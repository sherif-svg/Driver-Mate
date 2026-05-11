using System.Security.Claims;
using DriveMate.Application.Common;
using DriveMate.Application.Interfaces.Persistence;
using DriveMate.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveMate.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public BookingsController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    [HttpPost]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDto dto, CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // Check if service center exists
        var serviceCenter = await _uow.Repository<ServiceCenter>()
            .GetByIdAsync(dto.ServiceCenterId, cancellationToken);

        if (serviceCenter == null)
        {
            return BadRequest(ApiResponse<object>.Fail("Service center not found"));
        }

        // Check for overlapping bookings
        var overlapping = await _uow.Repository<Booking>()
            .Query(b => b.ServiceCenterId == dto.ServiceCenterId &&
                       b.Status != "Cancelled" &&
                       ((b.StartTime <= dto.StartTime && b.EndTime > dto.StartTime) ||
                        (b.StartTime < dto.EndTime && b.EndTime >= dto.EndTime) ||
                        (b.StartTime >= dto.StartTime && b.EndTime <= dto.EndTime)))
            .AnyAsync(cancellationToken);

        if (overlapping)
        {
            return BadRequest(ApiResponse<object>.Fail("Time slot is already booked"));
        }

        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            ServiceCenterId = dto.ServiceCenterId,
            UserId = userId,
            VehicleId = dto.VehicleId,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Status = "Pending"
        };

        await _uow.Repository<Booking>().AddAsync(booking, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(new { booking.Id, booking.Status }, "Booking created successfully"));
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyBookings(int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var query = _uow.Repository<Booking>()
            .Query(b => b.UserId == userId)
            .Include(b => b.ServiceCenter)
            .Include(b => b.Vehicle)
            .OrderByDescending(b => b.StartTime);

        var (items, meta) = await PaginationExtensions.ToPagedAsync(query, pageNumber, pageSize, cancellationToken);

        var result = items.Select(b => new
        {
            b.Id,
            ServiceCenter = b.ServiceCenter?.Name,
            Vehicle = b.Vehicle?.PlateNumber,
            b.StartTime,
            b.EndTime,
            b.Status
        });

        return Ok(ApiResponse<object>.Ok(result, pagination: meta));
    }

    public record CreateBookingDto(Guid ServiceCenterId, Guid? VehicleId, DateTime StartTime, DateTime EndTime);
}


