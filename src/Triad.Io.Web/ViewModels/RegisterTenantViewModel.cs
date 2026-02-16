namespace Triad.Io.Web.ViewModels;

public sealed class RegisterTenantViewModel
{
    public string BusinessName { get; set; } = string.Empty;
    public string DocumentNumber { get; set; } = string.Empty;
    public bool IsLegalEntity { get; set; } = true;
    public string ContactName { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool EnableTwoFactor { get; set; } = true;
    public bool AcceptTrialAgreement { get; set; }
}

