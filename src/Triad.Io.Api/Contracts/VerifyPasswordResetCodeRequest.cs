namespace Triad.Io.Api.Contracts;

public sealed class VerifyPasswordResetCodeRequest
{
    public string ResetId { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}
