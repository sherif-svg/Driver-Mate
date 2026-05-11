using DriveMate.Domain.Entities;

namespace DriveMate.Application.Features.Auth.Dtos;

public record RegisterRequestDto(
    string FullName,
    string Email,
    string Password,
    string? PhoneNumber);

public record LoginRequestDto(
    string Email,
    string Password);

public record AuthResponseDto(
    Guid UserId,
    string FullName,
    string Email,
    string Role,
    string AccessToken,
    string RefreshToken);

public record RefreshTokenRequestDto(string RefreshToken);




