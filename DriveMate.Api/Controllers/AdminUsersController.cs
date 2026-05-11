using DriveMate.Application.Common;
using DriveMate.Application.Interfaces.Persistence;
using DriveMate.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveMate.Api.Controllers;

[Authorize(Roles = "SuperAdmin")]
[ApiController]
[Route("api/admin/[controller]")]
public class AdminUsersController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public AdminUsersController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllUsers(int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var query = _uow.Repository<User>()
            .Query()
            .OrderByDescending(u => u.CreatedAt);

        var (items, meta) = await PaginationExtensions.ToPagedAsync(query, pageNumber, pageSize, cancellationToken);

        var result = items.Select(u => new
        {
            u.Id,
            u.FullName,
            u.Email,
            Role = u.Role.ToString(),
            u.IsActive,
            u.CreatedAt
        });

        return Ok(ApiResponse<object>.Ok(result, pagination: meta));
    }

    [HttpPost("{id}/toggle-active")]
    public async Task<IActionResult> ToggleUserActive(Guid id, CancellationToken cancellationToken)
    {
        var user = await _uow.Repository<User>().GetByIdAsync(id, cancellationToken);
        if (user == null)
        {
            return NotFound(ApiResponse<object>.Fail("User not found"));
        }

        user.IsActive = !user.IsActive;
        _uow.Repository<User>().Update(user);
        await _uow.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(new { user.IsActive }, "User status updated"));
    }
}


