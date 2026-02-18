namespace Triad.Io.Api.Contracts;

public sealed class SetRegistrationPasswordRequest
{
    public string RegistrationId { get; set; } = string.Empty;
    public string ActivationToken { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}
