using System.Security.Cryptography;
using Triad.Io.Api.Contracts;
using Triad.Io.Api.Infrastructure.Mongo;
using Triad.Io.Api.Options;
using Triad.Io.Api.Security;
using Triad.Io.Api.Services;
using Triad.Io.Domain.Security;
using Triad.Io.Api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Triad.Io.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(
    MongoContext context,
    PasswordHasher passwordHasher,
    JwtTokenService tokenService,
    IEmailSender emailSender,
    IOptions<OnboardingOptions> onboardingOptions,
    ILogger<AuthController> logger) : ControllerBase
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

    [Authorize]
    [HttpPost("password/change")]
    public async Task<ActionResult> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }
        var userEmail = User.GetUserEmail();
        var accountId = User.GetTenantId();
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty;
        var userAgent = Request.Headers.UserAgent.ToString();

        if (string.IsNullOrWhiteSpace(request.CurrentPassword))
        {
            return BadRequest("Current password is required.");
        }

        if (string.IsNullOrWhiteSpace(request.NewPassword) || request.NewPassword.Length < 8)
        {
            return BadRequest("New password must have at least 8 characters.");
        }

        if (!string.Equals(request.NewPassword, request.ConfirmPassword, StringComparison.Ordinal))
        {
            return BadRequest("Password and confirmation do not match.");
        }

        var user = await context.Users.Find(x => x.Id == userId && x.IsActive).FirstOrDefaultAsync(cancellationToken);
        if (user is null)
        {
            return NotFound("User not found.");
        }

        if (!passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            await context.SecurityAuditEvents.InsertOneAsync(new SecurityAuditEvent
            {
                UserId = userId,
                AccountId = accountId,
                UserEmail = userEmail,
                EventType = "PASSWORD_CHANGE",
                Status = "FAILED",
                IpAddress = ipAddress,
                UserAgent = userAgent,
                Details = "Current password mismatch."
            }, cancellationToken: cancellationToken);
            return Unauthorized("Current password is invalid.");
        }

        if (passwordHasher.Verify(request.NewPassword, user.PasswordHash))
        {
            return BadRequest("New password must be different from current password.");
        }

        var now = DateTime.UtcNow;
        var nextHash = passwordHasher.Hash(request.NewPassword);
        var update = Builders<UserAccount>.Update
            .Set(x => x.PasswordHash, nextHash)
            .Set(x => x.UpdatedAtUtc, now);
        await context.Users.UpdateOneAsync(x => x.Id == user.Id, update, cancellationToken: cancellationToken);

        await context.SecurityAuditEvents.InsertOneAsync(new SecurityAuditEvent
        {
            UserId = userId,
            AccountId = accountId,
            UserEmail = userEmail,
            EventType = "PASSWORD_CHANGE",
            Status = "SUCCESS",
            IpAddress = ipAddress,
            UserAgent = userAgent,
            Details = "Password changed by authenticated user."
        }, cancellationToken: cancellationToken);

        return NoContent();
    }

    [HttpPost("password/forgot")]
    public async Task<ActionResult<ForgotPasswordResponse>> ForgotPassword([FromBody] ForgotPasswordRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(email))
        {
            return BadRequest("E-mail is required.");
        }

        var user = await context.Users.Find(x => x.Email == email && x.IsActive).FirstOrDefaultAsync(cancellationToken);
        if (user is null)
        {
            return Ok(new ForgotPasswordResponse { EmailSent = true });
        }

        var reset = GeneratePasswordResetRequest(user.Id, user.Email);
        var resetLink = BuildResetLink(onboardingOptions.Value.ActivationUrlBase, reset.Entry.Id);
        var culture = NormalizeCulture(request.Culture);

        try
        {
            await emailSender.SendPasswordResetAsync(
                user.FullName,
                user.Email,
                resetLink,
                reset.PlainCode,
                culture,
                cancellationToken);

            await context.PasswordResetRequests.InsertOneAsync(reset.Entry, cancellationToken: cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to process password reset request for {Email}", email);
            return StatusCode(StatusCodes.Status500InternalServerError, "Could not process password reset.");
        }

        return Ok(new ForgotPasswordResponse { EmailSent = true });
    }

    [HttpPost("password/verify-code")]
    public async Task<ActionResult<VerifyPasswordResetCodeResponse>> VerifyPasswordResetCode([FromBody] VerifyPasswordResetCodeRequest request, CancellationToken cancellationToken)
    {
        var resetId = (request.ResetId ?? string.Empty).Trim();
        var code = NormalizeDigitsOnly(request.Code);
        if (string.IsNullOrWhiteSpace(resetId) || string.IsNullOrWhiteSpace(code))
        {
            return BadRequest("Reset id and verification code are required.");
        }

        var reset = await context.PasswordResetRequests.Find(x => x.Id == resetId).FirstOrDefaultAsync(cancellationToken);
        if (reset is null || reset.Status != "PENDING_CODE_VERIFICATION" || reset.ConsumedAtUtc is not null)
        {
            return Unauthorized("Invalid reset request.");
        }

        if (DateTime.UtcNow > reset.ExpiresAtUtc)
        {
            return StatusCode(StatusCodes.Status410Gone, "Verification code expired.");
        }

        if (reset.Attempts >= reset.MaxAttempts)
        {
            return StatusCode(StatusCodes.Status429TooManyRequests, "Too many attempts.");
        }

        if (!passwordHasher.Verify(code, reset.CodeHash))
        {
            var attemptsUpdate = Builders<PasswordResetRequest>.Update.Inc(x => x.Attempts, 1);
            await context.PasswordResetRequests.UpdateOneAsync(x => x.Id == reset.Id, attemptsUpdate, cancellationToken: cancellationToken);
            return Unauthorized("Invalid verification code.");
        }

        var consumedAt = DateTime.UtcNow;
        var activationToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();
        var update = Builders<PasswordResetRequest>.Update
            .Set(x => x.ConsumedAtUtc, consumedAt)
            .Set(x => x.Status, "PENDING_PASSWORD_SETUP")
            .Set(x => x.ActivationTokenHash, passwordHasher.Hash(activationToken))
            .Set(x => x.ActivationTokenExpiresAtUtc, consumedAt.AddMinutes(30))
            .Set(x => x.UpdatedAtUtc, consumedAt);
        await context.PasswordResetRequests.UpdateOneAsync(x => x.Id == reset.Id, update, cancellationToken: cancellationToken);

        return Ok(new VerifyPasswordResetCodeResponse
        {
            ResetId = resetId,
            ActivationToken = activationToken,
            NextStep = "PASSWORD_SETUP"
        });
    }

    [HttpPost("password/set")]
    public async Task<ActionResult<LoginResponse>> SetResetPassword([FromBody] SetPasswordResetRequest request, CancellationToken cancellationToken)
    {
        if (request.Password.Length < 8)
        {
            return BadRequest("Password must have at least 8 characters.");
        }

        if (!string.Equals(request.Password, request.ConfirmPassword, StringComparison.Ordinal))
        {
            return BadRequest("Password and confirmation do not match.");
        }

        var reset = await ValidateResetActivationSessionAsync(request.ResetId, request.ActivationToken, cancellationToken);
        if (reset is null || reset.Status != "PENDING_PASSWORD_SETUP")
        {
            return Unauthorized("Reset session is invalid.");
        }

        var user = await context.Users.Find(x => x.Id == reset.UserId && x.IsActive).FirstOrDefaultAsync(cancellationToken);
        if (user is null)
        {
            return NotFound("User not found.");
        }

        var now = DateTime.UtcNow;
        user.PasswordHash = passwordHasher.Hash(request.Password);
        var userUpdate = Builders<UserAccount>.Update
            .Set(x => x.PasswordHash, user.PasswordHash)
            .Set(x => x.UpdatedAtUtc, now);
        await context.Users.UpdateOneAsync(x => x.Id == user.Id, userUpdate, cancellationToken: cancellationToken);

        var resetUpdate = Builders<PasswordResetRequest>.Update
            .Set(x => x.Status, "COMPLETED")
            .Set(x => x.ActivationTokenHash, null)
            .Set(x => x.ActivationTokenExpiresAtUtc, null)
            .Set(x => x.UpdatedAtUtc, now);
        await context.PasswordResetRequests.UpdateOneAsync(x => x.Id == reset.Id, resetUpdate, cancellationToken: cancellationToken);

        return Ok(tokenService.Create(user));
    }

    private async Task<PasswordResetRequest?> ValidateResetActivationSessionAsync(string resetId, string activationToken, CancellationToken cancellationToken)
    {
        var normalizedResetId = resetId.Trim();
        var normalizedToken = activationToken.Trim();
        if (string.IsNullOrWhiteSpace(normalizedResetId) || string.IsNullOrWhiteSpace(normalizedToken))
        {
            return null;
        }

        var reset = await context.PasswordResetRequests.Find(x => x.Id == normalizedResetId).FirstOrDefaultAsync(cancellationToken);
        if (reset is null || string.IsNullOrWhiteSpace(reset.ActivationTokenHash) || reset.ActivationTokenExpiresAtUtc is null)
        {
            return null;
        }

        if (DateTime.UtcNow > reset.ActivationTokenExpiresAtUtc.Value)
        {
            return null;
        }

        return passwordHasher.Verify(normalizedToken, reset.ActivationTokenHash) ? reset : null;
    }

    private (PasswordResetRequest Entry, string PlainCode) GeneratePasswordResetRequest(string userId, string email)
    {
        var now = DateTime.UtcNow;
        var plainCode = RandomNumberGenerator.GetInt32(100_000, 1_000_000).ToString();
        var resetRequest = new PasswordResetRequest
        {
            UserId = userId,
            Email = email,
            CodeHash = passwordHasher.Hash(plainCode),
            ExpiresAtUtc = now.AddMinutes(15)
        };

        return (resetRequest, plainCode);
    }

    private static string BuildResetLink(string activationUrlBase, string resetId)
    {
        var separator = activationUrlBase.Contains('?') ? "&" : "?";
        return $"{activationUrlBase}{separator}mode=reset&resetId={Uri.EscapeDataString(resetId)}";
    }

    private static string NormalizeCulture(string? culture)
    {
        var normalized = (culture ?? "en").Trim();
        return normalized switch
        {
            "pt-BR" => "pt-BR",
            "pt" => "pt-BR",
            "es" => "es",
            "en" => "en",
            _ when normalized.StartsWith("pt", StringComparison.OrdinalIgnoreCase) => "pt-BR",
            _ when normalized.StartsWith("es", StringComparison.OrdinalIgnoreCase) => "es",
            _ => "en"
        };
    }

    private static string NormalizeDigitsOnly(string? raw)
    {
        return new string((raw ?? string.Empty).Where(char.IsDigit).ToArray());
    }
}
