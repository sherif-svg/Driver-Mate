using System.IO;
using System.Security.Claims;
using DriveMate.Application.Common;
using DriveMate.Application.Interfaces.Persistence;
using DriveMate.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveMate.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly IWebHostEnvironment _env;

    public UserController(IUnitOfWork uow, IWebHostEnvironment env)
    {
        _uow = uow;
        _env = env;
    }

    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile(CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var user = await _uow.Repository<User>()
            .Query(u => u.Id == userId)
            .Include(u => u.Preference)
            .FirstOrDefaultAsync(cancellationToken);

        if (user == null)
        {
            return NotFound(ApiResponse<object>.Fail("User not found"));
        }

        var result = new
        {
            user.Id,
            user.FullName,
            user.Email,
            user.PhoneNumber,
            user.ProfileImageUrl,
            Role = user.Role.ToString(),
            Preference = user.Preference != null ? new
            {
                user.Preference.NotificationsEnabled,
                user.Preference.Theme
            } : null
        };

        return Ok(ApiResponse<object>.Ok(result));
    }

    [HttpPut("profile")]
    [RequestSizeLimit(10_000_000)] // ~10MB
    public async Task<IActionResult> UpdateProfile([FromForm] UpdateProfileForm dto, CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var user = await _uow.Repository<User>()
            .Query(u => u.Id == userId)
            .FirstOrDefaultAsync(cancellationToken);

        if (user == null)
        {
            return NotFound(ApiResponse<object>.Fail("User not found"));
        }

        if (!string.IsNullOrWhiteSpace(dto.FullName))
        {
            user.FullName = dto.FullName.Trim();
        }

        if (dto.PhoneNumber is not null)
        {
            user.PhoneNumber = string.IsNullOrWhiteSpace(dto.PhoneNumber) ? null : dto.PhoneNumber.Trim();
        }

        if (dto.ProfileImage is not null && dto.ProfileImage.Length > 0)
        {
            var uploadDir = Path.Combine(_env.ContentRootPath, "Storage", "Profile");
            Directory.CreateDirectory(uploadDir);

            var safeExt = Path.GetExtension(dto.ProfileImage.FileName).ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(safeExt) || safeExt.Length > 10) safeExt = ".jpg";

            var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            if (!allowed.Contains(safeExt))
            {
                return BadRequest(ApiResponse<object>.Fail("Profile image must be jpg, jpeg, png, gif, or webp."));
            }

            var fileName = $"{Guid.NewGuid():N}{safeExt}";
            var fullPath = Path.Combine(uploadDir, fileName);

            await using (var stream = System.IO.File.Create(fullPath))
            {
                await dto.ProfileImage.CopyToAsync(stream, cancellationToken);
            }

            var relativeUrl = $"/storage/profile/{fileName}";
            user.ProfileImageUrl = $"{Request.Scheme}://{Request.Host}{relativeUrl}";
        }

        _uow.Repository<User>().Update(user);
        await _uow.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(new
        {
            user.Id,
            user.FullName,
            user.Email,
            user.PhoneNumber,
            user.ProfileImageUrl
        }, "Profile updated"));
    }

    public record UpdateProfileForm(string? FullName, string? PhoneNumber, IFormFile? ProfileImage);
}


