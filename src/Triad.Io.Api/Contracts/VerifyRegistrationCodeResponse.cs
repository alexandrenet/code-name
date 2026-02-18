namespace Triad.Io.Api.Contracts;

public sealed class VerifyRegistrationCodeResponse
{
    public string RegistrationId { get; set; } = string.Empty;
    public string ActivationToken { get; set; } = string.Empty;
    public string NextStep { get; set; } = "PASSWORD_SETUP";
}
