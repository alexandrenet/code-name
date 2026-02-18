namespace Triad.Io.Api.Contracts;

public sealed class StartRegistrationResponse
{
    public string RegistrationId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public bool EmailSent { get; set; }
    public string MaskedEmail { get; set; } = string.Empty;
}
