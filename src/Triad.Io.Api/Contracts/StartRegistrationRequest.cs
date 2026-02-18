namespace Triad.Io.Api.Contracts;

public sealed class StartRegistrationRequest
{
    public string CountryCode { get; set; } = "BR";
    public string DocumentType { get; set; } = string.Empty;
    public string DocumentNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Culture { get; set; } = "en";
}
