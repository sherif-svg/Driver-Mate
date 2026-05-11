using DriveMate.Application.Common;
using DriveMate.Application.Interfaces.Persistence;
using DriveMate.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveMate.Api.Controllers;

[Authorize(Roles = "SuperAdmin,AnalyticsAdmin")]
[ApiController]
[Route("api/admin/[controller]")]
public class AdminAnalyticsController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public AdminAnalyticsController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    [HttpGet("top-cars")]
    public async Task<IActionResult> GetTopAddedCars(CancellationToken cancellationToken)
    {
        var topCars = await _uow.Repository<Vehicle>()
            .Query()
            .Include(v => v.Brand)
            .Include(v => v.Model)
            .GroupBy(v => new { v.BrandId, v.ModelId, BrandName = v.Brand!.Name, ModelName = v.Model!.Name })
            .Select(g => new
            {
                Brand = g.Key.BrandName,
                Model = g.Key.ModelName,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .Take(10)
            .ToListAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(topCars));
    }

    [HttpGet("top-parts")]
    public async Task<IActionResult> GetTopChangedParts(CancellationToken cancellationToken)
    {
        var topParts = await _uow.Repository<MaintenanceLog>()
            .Query()
            .Where(m => !string.IsNullOrEmpty(m.ChangedParts))
            .SelectMany(m => m.ChangedParts!.Split(',', StringSplitOptions.RemoveEmptyEntries))
            .GroupBy(p => p.Trim())
            .Select(g => new
            {
                Part = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .Take(10)
            .ToListAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(topParts));
    }

    [HttpGet("top-service-centers")]
    public async Task<IActionResult> GetMostVisitedServiceCenters(CancellationToken cancellationToken)
    {
        var topCenters = await _uow.Repository<Booking>()
            .Query()
            .Include(b => b.ServiceCenter)
            .GroupBy(b => new { b.ServiceCenterId, b.ServiceCenter!.Name })
            .Select(g => new
            {
                ServiceCenter = g.Key.Name,
                VisitCount = g.Count()
            })
            .OrderByDescending(x => x.VisitCount)
            .Take(10)
            .ToListAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(topCenters));
    }

    [HttpGet("audio-stats")]
    public async Task<IActionResult> GetAudioDatasetStats(CancellationToken cancellationToken)
    {
        var stats = await _uow.Repository<DiagnosticResult>()
            .Query()
            .GroupBy(d => DateOnly.FromDateTime(d.CreatedAt))
            .Select(g => new
            {
                Date = g.Key,
                Count = g.Count()
            })
            .OrderBy(x => x.Date)
            .ToListAsync(cancellationToken);

        var total = await _uow.Repository<DiagnosticResult>().Query().CountAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(new
        {
            TotalScans = total,
            DailyStats = stats
        }));
    }
}


