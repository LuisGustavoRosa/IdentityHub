namespace IdentityHub.Application.Interfaces;

public interface IJwtTokenRepository
{
    Task<string> GenerateToken(Guid userId, int expireMinutes = 60);

}
