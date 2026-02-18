using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Triad.Io.Api.Options;
using Triad.Io.Api.Contracts;
using Triad.Io.Domain.Security;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Triad.Io.Api.Security;

public sealed class JwtTokenService(IOptions<JwtOptions> options)
{
    private readonly JwtOptions _jwt = options.Value;

    public LoginResponse Create(UserAccount user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SigningKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwt.ExpirationMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new("tenant_id", user.AccountId),
            new("tenant_prefix", user.TenantPrefix),
            new(ClaimTypes.Role, user.Role.ToString())
        };

        var token = new JwtSecurityToken(
            _jwt.Issuer,
            _jwt.Audience,
            claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new LoginResponse
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAtUtc = expiresAt,
            Role = user.Role.ToString(),
            TenantId = user.AccountId,
            TenantPrefix = user.TenantPrefix,
            PreferredCulture = user.PreferredCulture,
            PreferredRegionCode = user.PreferredRegionCode
        };
    }
}

