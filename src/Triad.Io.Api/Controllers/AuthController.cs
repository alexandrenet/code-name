using Triad.Io.Api.Contracts;
using Triad.Io.Api.Infrastructure.Mongo;
using Triad.Io.Api.Security;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace Triad.Io.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(MongoContext context, PasswordHasher passwordHasher, JwtTokenService tokenService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await context.Users.Find(x => x.Email == email && x.IsActive).FirstOrDefaultAsync(cancellationToken);
        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized("Invalid credentials.");
        }

        return Ok(tokenService.Create(user));
    }
}

