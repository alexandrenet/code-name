using Triad.Io.Domain.Common;

namespace Triad.Io.Domain.Onboarding;

public sealed class RegistrationRequest : AuditableEntity
{
    public string CountryCode { get; set; } = "BR";
    public string DocumentType { get; set; } = string.Empty;
    public string DocumentNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PreferredCulture { get; set; } = "en";
    public string Status { get; set; } = "PENDING_EMAIL_VERIFICATION";
    public string? ActivationTokenHash { get; set; }
    public DateTime? ActivationTokenExpiresAtUtc { get; set; }
    public string? PendingPasswordHash { get; set; }
    public string? AccountId { get; set; }
}
