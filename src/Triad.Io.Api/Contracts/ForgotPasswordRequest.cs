namespace Triad.Io.Api.Contracts;

public sealed class ForgotPasswordRequest
{
    public string Email { get; set; } = string.Empty;
    public string Culture { get; set; } = "en";
}
