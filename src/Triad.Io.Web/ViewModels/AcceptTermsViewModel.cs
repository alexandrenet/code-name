namespace Triad.Io.Web.ViewModels;

public sealed class AcceptTermsViewModel
{
    public string RegistrationId { get; set; } = string.Empty;
    public string ActivationToken { get; set; } = string.Empty;
    public string TermsPdfUrl { get; set; } = string.Empty;
}
