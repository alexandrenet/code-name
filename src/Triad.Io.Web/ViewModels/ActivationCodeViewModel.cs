namespace Triad.Io.Web.ViewModels;

public sealed class ActivationCodeViewModel
{
    public string? RegistrationId { get; set; }
    public string? ResetId { get; set; }
    public string? Mode { get; set; } = "registration";
    public string? Code { get; set; }
}
