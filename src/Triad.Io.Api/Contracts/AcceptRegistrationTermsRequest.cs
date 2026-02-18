namespace Triad.Io.Api.Contracts;

public sealed class AcceptRegistrationTermsRequest
{
    public string RegistrationId { get; set; } = string.Empty;
    public string ActivationToken { get; set; } = string.Empty;
    public string TermVersion { get; set; } = "v1.0";
}
