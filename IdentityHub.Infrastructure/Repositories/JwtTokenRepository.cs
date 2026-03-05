using IdentityHub.Application.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace IdentityHub.Infrastructure.Repositories;

public class JwtTokenRepository : IJwtTokenRepository
{
    private readonly string _secret;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly int _expireMinutes;
    private readonly UserManager<IdentityUser<Guid>> _userManager;

    public JwtTokenRepository(IConfiguration configuration, UserManager<IdentityUser<Guid>> userManager)
    {
        _secret = configuration["Jwt:Secret"]!;
        _issuer = configuration["Jwt:Issuer"]!;
        _audience = configuration["Jwt:Audience"]!;
        _userManager = userManager;

        if (string.IsNullOrWhiteSpace(_secret) || Encoding.UTF8.GetBytes(_secret).Length < 32)
            throw new Exception("JWT Secret must be at least 256 bits (32 bytes) long.");
    }

    public async Task<string> GenerateToken(Guid userId, int expireMinutes = 60)
    {
        var m_user = await _userManager.FindByIdAsync(userId.ToString());
        if (m_user == null) throw new ApplicationException();

        var userRoles = await _userManager.GetRolesAsync(m_user);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, m_user.Id.ToString()),
            new Claim("unique_name", m_user.UserName!),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var roleClaims = new List<Claim>();
        foreach (var role in userRoles)
        {
            roleClaims.Add(new Claim(ClaimTypes.Role, role));
        }

        var allClaims = claims.Concat(roleClaims);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: allClaims,
            expires: DateTime.UtcNow.AddMinutes(expireMinutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }


}