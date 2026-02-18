using Triad.Io.Domain.Common;

namespace Triad.Io.Domain.Onboarding;

public sealed class EmailVerificationCode : AuditableEntity
{
    public string RegistrationId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string CodeHash { get; set; } = string.Empty;
    public int Attempts { get; set; }
    public int MaxAttempts { get; set; } = 5;
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? ConsumedAtUtc { get; set; }
}
