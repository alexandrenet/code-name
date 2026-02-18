namespace Triad.Io.Api.Contracts;

public sealed class VerifyPasswordResetCodeResponse
{
    public string ResetId { get; set; } = string.Empty;
    public string ActivationToken { get; set; } = string.Empty;
    public string NextStep { get; set; } = "PASSWORD_SETUP";
}
