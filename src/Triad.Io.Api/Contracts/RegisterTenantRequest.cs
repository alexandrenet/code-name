namespace Triad.Io.Api.Contracts;

public sealed class RegisterTenantRequest
{
    public string BusinessName { get; set; } = string.Empty;
    public string DocumentNumber { get; set; } = string.Empty;
    public bool IsLegalEntity { get; set; }
    public string ContactName { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool EnableTwoFactor { get; set; }
    public bool AcceptTrialAgreement { get; set; }
}

