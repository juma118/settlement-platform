using SettlementPlatform.Domain.Entities;

namespace SettlementPlatform.Application.Common.Interfaces;

public interface IJwtTokenService
{
    (string token, DateTimeOffset expiresAt) CreateToken(User user);
}
