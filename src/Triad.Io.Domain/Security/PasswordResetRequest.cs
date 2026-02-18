using Triad.Io.Domain.Common;

namespace Triad.Io.Domain.Security;

public sealed class PasswordResetRequest : AuditableEntity
{
    public string UserId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string CodeHash { get; set; } = string.Empty;
    public int Attempts { get; set; }
    public int MaxAttempts { get; set; } = 5;
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? ConsumedAtUtc { get; set; }
    public string Status { get; set; } = "PENDING_CODE_VERIFICATION";
    public string? ActivationTokenHash { get; set; }
    public DateTime? ActivationTokenExpiresAtUtc { get; set; }
}
