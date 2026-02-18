namespace Triad.Io.Web.ViewModels;

public sealed class SetPasswordViewModel
{
    public string? RegistrationId { get; set; }
    public string? ResetId { get; set; }
    public string? Mode { get; set; } = "registration";
    public string? ActivationToken { get; set; }
    public string? Password { get; set; }
    public string? ConfirmPassword { get; set; }
}
