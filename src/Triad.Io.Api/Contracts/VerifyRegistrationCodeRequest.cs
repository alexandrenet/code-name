namespace Triad.Io.Api.Contracts;

public sealed class VerifyRegistrationCodeRequest
{
    public string RegistrationId { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}
