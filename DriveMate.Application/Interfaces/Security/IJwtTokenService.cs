using DriveMate.Domain.Entities;

namespace DriveMate.Application.Interfaces.Security;

public interface IJwtTokenService
{
    string GenerateAccessToken(User user);
    RefreshToken GenerateRefreshToken(User user, string? replacedByToken = null);
}




