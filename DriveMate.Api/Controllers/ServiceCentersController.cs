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
public class ServiceCentersController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public ServiceCentersController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] double? latitude,
        [FromQuery] double? longitude,
        [FromQuery] double? radiusKm = 10,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var query = _uow.Repository<ServiceCenter>().Query();

        if (latitude.HasValue && longitude.HasValue)
        {
            // Simple distance calculation (Haversine formula approximation)
            query = query.Where(sc =>
                Math.Abs(sc.Latitude - latitude.Value) <= radiusKm / 111.0 &&
                Math.Abs(sc.Longitude - longitude.Value) <= radiusKm / (111.0 * Math.Cos(latitude.Value * Math.PI / 180.0)))
                .OrderBy(sc => Math.Sqrt(
                    Math.Pow(sc.Latitude - latitude.Value, 2) +
                    Math.Pow(sc.Longitude - longitude.Value, 2)));
        }

        var (items, meta) = await PaginationExtensions.ToPagedAsync(
            query.Include(sc => sc.Services),
            pageNumber,
            pageSize,
            cancellationToken);

        var result = items.Select(sc => new
        {
            sc.Id,
            sc.Name,
            sc.Address,
            sc.Latitude,
            sc.Longitude,
            sc.Phone,
            ServicesCount = sc.Services.Count,
            Services = sc.Services.Select(s => new { s.Name, s.Price })
        });

        return Ok(ApiResponse<object>.Ok(result, pagination: meta));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDetails(Guid id, CancellationToken cancellationToken)
    {
        var center = await _uow.Repository<ServiceCenter>()
            .Query(sc => sc.Id == id)
            .Include(sc => sc.Services)
            .FirstOrDefaultAsync(cancellationToken);

        if (center == null)
        {
            return NotFound(ApiResponse<object>.Fail("Service center not found"));
        }

        var result = new
        {
            center.Id,
            center.Name,
            center.Address,
            center.Latitude,
            center.Longitude,
            center.Phone,
            Services = center.Services.Select(s => new
            {
                s.Id,
                s.Name,
                s.Description,
                s.Price
            })
        };

        return Ok(ApiResponse<object>.Ok(result));
    }
}


