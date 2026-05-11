using DriveMate.Application.Common;
using DriveMate.Application.Features.Auth.Dtos;
using DriveMate.Application.Interfaces.Persistence;
using DriveMate.Application.Interfaces.Security;
using DriveMate.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DriveMate.Application.Features.Auth.Commands;

public record RegisterCommand(RegisterRequestDto Request) : IRequest<ApiResponse<AuthResponseDto>>;
public record LoginCommand(LoginRequestDto Request) : IRequest<ApiResponse<AuthResponseDto>>;
public record RefreshTokenCommand(RefreshTokenRequestDto Request) : IRequest<ApiResponse<AuthResponseDto>>;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, ApiResponse<AuthResponseDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public RegisterCommandHandler(IUnitOfWork uow, IPasswordHasher passwordHasher, IJwtTokenService jwtTokenService)
    {
        _uow = uow;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<ApiResponse<AuthResponseDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var users = _uow.Repository<User>();

        if (await users.Query(u => u.Email == request.Request.Email).AnyAsync(cancellationToken))
        {
            return ApiResponse<AuthResponseDto>.Fail("Email already in use");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = request.Request.FullName,
            Email = request.Request.Email,
            PhoneNumber = request.Request.PhoneNumber,
            PasswordHash = _passwordHasher.HashPassword(request.Request.Password),
            Role = UserRole.User,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await users.AddAsync(user, cancellationToken);

        var refreshToken = _jwtTokenService.GenerateRefreshToken(user);
        await _uow.Repository<RefreshToken>().AddAsync(refreshToken, cancellationToken);

        await _uow.SaveChangesAsync(cancellationToken);

        var accessToken = _jwtTokenService.GenerateAccessToken(user);

        var dto = new AuthResponseDto(
            user.Id,
            user.FullName,
            user.Email,
            user.Role.ToString(),
            accessToken,
            refreshToken.Token);

        return ApiResponse<AuthResponseDto>.Ok(dto, "Registration successful");
    }
}

public class LoginCommandHandler : IRequestHandler<LoginCommand, ApiResponse<AuthResponseDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public LoginCommandHandler(IUnitOfWork uow, IPasswordHasher passwordHasher, IJwtTokenService jwtTokenService)
    {
        _uow = uow;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<ApiResponse<AuthResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var users = _uow.Repository<User>();

        var user = await users.Query(u => u.Email == request.Request.Email)
            .FirstOrDefaultAsync(cancellationToken);

        if (user is null || !_passwordHasher.VerifyPassword(request.Request.Password, user.PasswordHash))
        {
            return ApiResponse<AuthResponseDto>.Fail("Invalid credentials");
        }

        if (!user.IsActive)
        {
            return ApiResponse<AuthResponseDto>.Fail("User is inactive");
        }

        var refreshRepo = _uow.Repository<RefreshToken>();
        var refreshToken = _jwtTokenService.GenerateRefreshToken(user);
        await refreshRepo.AddAsync(refreshToken, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        var accessToken = _jwtTokenService.GenerateAccessToken(user);

        var dto = new AuthResponseDto(
            user.Id,
            user.FullName,
            user.Email,
            user.Role.ToString(),
            accessToken,
            refreshToken.Token);

        return ApiResponse<AuthResponseDto>.Ok(dto, "Login successful");
    }
}

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, ApiResponse<AuthResponseDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IJwtTokenService _jwtTokenService;

    public RefreshTokenCommandHandler(IUnitOfWork uow, IJwtTokenService jwtTokenService)
    {
        _uow = uow;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<ApiResponse<AuthResponseDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var refreshRepo = _uow.Repository<RefreshToken>();
        var userRepo = _uow.Repository<User>();

        var existing = await refreshRepo
            .Query(r => r.Token == request.Request.RefreshToken)
            .FirstOrDefaultAsync(cancellationToken);

        if (existing is null || !existing.IsActive)
        {
            return ApiResponse<AuthResponseDto>.Fail("Invalid refresh token");
        }

        var user = await userRepo.GetByIdAsync(existing.UserId, cancellationToken);
        if (user is null)
        {
            return ApiResponse<AuthResponseDto>.Fail("User not found for token");
        }

        existing.RevokedAt = DateTime.UtcNow;

        var newRefresh = _jwtTokenService.GenerateRefreshToken(user, existing.Token);
        await refreshRepo.AddAsync(newRefresh, cancellationToken);

        await _uow.SaveChangesAsync(cancellationToken);

        var accessToken = _jwtTokenService.GenerateAccessToken(user);

        var dto = new AuthResponseDto(
            user.Id,
            user.FullName,
            user.Email,
            user.Role.ToString(),
            accessToken,
            newRefresh.Token);

        return ApiResponse<AuthResponseDto>.Ok(dto, "Token refreshed");
    }
}




