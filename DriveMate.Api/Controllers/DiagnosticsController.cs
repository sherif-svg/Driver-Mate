using System.Security.Claims;
using DriveMate.Application.Common;
using DriveMate.Application.Interfaces.AI;
using DriveMate.Application.Interfaces.Persistence;
using DriveMate.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveMate.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DiagnosticsController : ControllerBase
{
    private const int FreeDailyLimit = 5;

    private readonly IAudioStorageService _audioStorage;
    private readonly IUnitOfWork _uow;
    private readonly IHttpClientFactory _httpClientFactory;

    public DiagnosticsController(
        IAudioStorageService audioStorage,
        IUnitOfWork uow,
        IHttpClientFactory httpClientFactory)
    {
        _audioStorage = audioStorage;
        _uow = uow;
        _httpClientFactory = httpClientFactory;
    }

    [HttpPost("analyze")]
    [RequestSizeLimit(50_000_000)] // ~50MB
    public async Task<IActionResult> Analyze(IFormFile file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(ApiResponse<string>.Fail("Audio file is required"));
        }

        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role);

        var deviceHash = Request.Headers["X-Device-Hash"].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(deviceHash))
        {
            return BadRequest(ApiResponse<string>.Fail("X-Device-Hash header is required"));
        }

        if (!string.Equals(role, UserRole.SuperAdmin.ToString(), StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(role, UserRole.ContentAdmin.ToString(), StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(role, UserRole.AnalyticsAdmin.ToString(), StringComparison.OrdinalIgnoreCase))
        {
            var dsRepo = _uow.Repository<DeviceSignature>();
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var signature = await dsRepo
                .Query(d => d.UserId == userId && d.DeviceHash == deviceHash)
                .FirstOrDefaultAsync(cancellationToken);

            if (signature == null)
            {
                signature = new DeviceSignature
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    DeviceHash = deviceHash,
                    DailyScanCount = 0,
                    LastScanDate = today
                };
                await dsRepo.AddAsync(signature, cancellationToken);
            }

            if (signature.LastScanDate != today)
            {
                signature.LastScanDate = today;
                signature.DailyScanCount = 0;
            }

            if (signature.DailyScanCount >= FreeDailyLimit)
            {
                return StatusCode(StatusCodes.Status429TooManyRequests,
                    ApiResponse<string>.Fail("Daily AI sound scan limit reached for this device."));
            }

            signature.DailyScanCount++;
        }

        await _uow.SaveChangesAsync(cancellationToken);

        await using var stream = file.OpenReadStream();
        var path = await _audioStorage.SaveAsync(stream, file.FileName, cancellationToken);

        // Call external ML API (placeholder)
        var client = _httpClientFactory.CreateClient("Diagnostics");
        var resultText = $"Audio stored at {path}. Integrate with external ML API here.";

        var diagRepo = _uow.Repository<DiagnosticResult>();
        var diag = new DiagnosticResult
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            DeviceHash = deviceHash,
            AudioPath = path,
            Result = resultText,
            CreatedAt = DateTime.UtcNow
        };

        await diagRepo.AddAsync(diag, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<string>.Ok(resultText, "Analysis completed"));
    }

    [HttpGet("history")]
    public async Task<IActionResult> History(int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var repo = _uow.Repository<DiagnosticResult>();
        var query = repo.Query(d => d.UserId == userId).OrderByDescending(d => d.CreatedAt);

        var (items, meta) = await query.ToPagedAsync(pageNumber, pageSize, cancellationToken);
        return Ok(ApiResponse<object>.Ok(items, pagination: meta));
    }
}




