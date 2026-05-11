using DriveMate.Application.Common;
using DriveMate.Application.Features.Auth.Commands;
using DriveMate.Application.Features.Auth.Dtos;
using DriveMate.Application.Interfaces.Notifications;
using DriveMate.Application.Interfaces.Persistence;
using DriveMate.Application.Interfaces.Security;
using DriveMate.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DriveMate.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IEmailSender _emailSender;

    public AuthController(IMediator mediator, IUnitOfWork uow, IPasswordHasher passwordHasher, IEmailSender emailSender)
    {
        _mediator = mediator;
        _uow = uow;
        _passwordHasher = passwordHasher;
        _emailSender = emailSender;
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new RegisterCommand(dto), cancellationToken);
        return Ok(result);
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new LoginCommand(dto), cancellationToken);
        return Ok(result);
    }

    [HttpPost("refresh")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto dto, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new RefreshTokenCommand(dto), cancellationToken);
        return Ok(result);
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest dto, CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var userRepo = _uow.Repository<User>();
        var user = await userRepo.GetByIdAsync(userId, cancellationToken);

        if (user is null)
        {
            return NotFound(ApiResponse<object>.Fail("User not found"));
        }

        if (!_passwordHasher.VerifyPassword(dto.CurrentPassword, user.PasswordHash))
        {
            return BadRequest(ApiResponse<object>.Fail("Current password is incorrect"));
        }

        if (string.IsNullOrWhiteSpace(dto.NewPassword) || dto.NewPassword.Length < 8)
        {
            return BadRequest(ApiResponse<object>.Fail("New password must be at least 8 characters"));
        }

        user.PasswordHash = _passwordHasher.HashPassword(dto.NewPassword);
        userRepo.Update(user);
        await _uow.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object?>.Ok(null, "Password changed"));
    }

    [HttpPost("request-otp")]
    public async Task<IActionResult> RequestOtp([FromBody] RequestOtpRequest dto, CancellationToken cancellationToken)
    {
        var purpose = ParsePurpose(dto.Purpose);
        if (purpose is null)
        {
            return BadRequest(ApiResponse<object>.Fail("Invalid purpose. Use VerifyEmail or ResetPassword"));
        }

        var email = (dto.Email ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(email))
        {
            return BadRequest(ApiResponse<object>.Fail("Email is required"));
        }

        // If ResetPassword - only allow if user exists (avoid account enumeration by returning generic msg anyway)
        if (purpose == OtpPurpose.ResetPassword)
        {
            var exists = await _uow.Repository<User>().Query(u => u.Email.ToLower() == email).AnyAsync(cancellationToken);
            if (!exists)
            {
                return Ok(ApiResponse<object?>.Ok(null, "If the email exists, an OTP has been sent"));
            }
        }

        var code = GenerateOtpCode();
        var otpRepo = _uow.Repository<EmailOtp>();

        // Invalidate previous non-used OTPs for same email+purpose
        var previous = await otpRepo.Query(o =>
                o.Email.ToLower() == email &&
                o.Purpose == purpose.Value &&
                o.UsedAt == null &&
                o.ExpiresAt > DateTime.UtcNow)
            .ToListAsync(cancellationToken);

        foreach (var p in previous)
        {
            p.UsedAt = DateTime.UtcNow;
            otpRepo.Update(p);
        }

        var otp = new EmailOtp
        {
            Id = Guid.NewGuid(),
            Email = email,
            Purpose = purpose.Value,
            CodeHash = _passwordHasher.HashPassword(code),
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddMinutes(10)
        };

        await otpRepo.AddAsync(otp, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        var subject = purpose == OtpPurpose.VerifyEmail ? "Verify your email" : "Reset your password";
        var body = $"Your verification code is: {code}\nThis code expires in 10 minutes.";
        await _emailSender.SendAsync(email, subject, body, cancellationToken);

        return Ok(ApiResponse<object?>.Ok(null, "OTP sent"));
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest dto, CancellationToken cancellationToken)
    {
        var email = (dto.Email ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(email))
        {
            return BadRequest(ApiResponse<object>.Fail("Email is required"));
        }

        var otpRepo = _uow.Repository<EmailOtp>();
        var otp = await otpRepo.Query(o =>
                o.Email.ToLower() == email &&
                o.Purpose == OtpPurpose.ResetPassword &&
                o.UsedAt == null &&
                o.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (otp is null || !_passwordHasher.VerifyPassword(dto.Code, otp.CodeHash))
        {
            return BadRequest(ApiResponse<object>.Fail("Invalid or expired OTP"));
        }

        if (string.IsNullOrWhiteSpace(dto.NewPassword) || dto.NewPassword.Length < 8)
        {
            return BadRequest(ApiResponse<object>.Fail("New password must be at least 8 characters"));
        }

        var userRepo = _uow.Repository<User>();
        var user = await userRepo.Query(u => u.Email.ToLower() == email).FirstOrDefaultAsync(cancellationToken);
        if (user is null)
        {
            return BadRequest(ApiResponse<object>.Fail("User not found"));
        }

        user.PasswordHash = _passwordHasher.HashPassword(dto.NewPassword);
        userRepo.Update(user);

        otp.UsedAt = DateTime.UtcNow;
        otpRepo.Update(otp);

        await _uow.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object?>.Ok(null, "Password reset successful"));
    }

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest dto, CancellationToken cancellationToken)
    {
        var email = (dto.Email ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(email))
        {
            return BadRequest(ApiResponse<object>.Fail("Email is required"));
        }

        var otpRepo = _uow.Repository<EmailOtp>();

        var otp = await otpRepo.Query(o =>
                o.Email.ToLower() == email &&
                o.Purpose == OtpPurpose.ResetPassword &&
                o.UsedAt == null &&
                o.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (otp is null || !_passwordHasher.VerifyPassword(dto.Code, otp.CodeHash))
        {
            return BadRequest(ApiResponse<object>.Fail("Invalid or expired OTP"));
        }

        return Ok(ApiResponse<object?>.Ok(null, "OTP is valid."));
    }

    public record VerifyOtpRequest(string Email, string Code);

    private static string GenerateOtpCode()
    {
        var value = Random.Shared.Next(0, 100_000);
        return value.ToString("D5");
    }

    private static OtpPurpose? ParsePurpose(string? purpose)
    {
        if (string.Equals(purpose, "VerifyEmail", StringComparison.OrdinalIgnoreCase)) return OtpPurpose.VerifyEmail;
        if (string.Equals(purpose, "ResetPassword", StringComparison.OrdinalIgnoreCase)) return OtpPurpose.ResetPassword;
        return null;
    }

    public record ChangePasswordRequest(string CurrentPassword, string NewPassword);
    public record RequestOtpRequest(string Email, string Purpose);
    public record ResetPasswordRequest(string Email, string Code, string NewPassword);
}




