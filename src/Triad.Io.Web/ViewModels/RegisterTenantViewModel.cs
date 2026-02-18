using System.ComponentModel.DataAnnotations;

namespace Triad.Io.Web.ViewModels;

public sealed class RegisterTenantViewModel
{
    [Required]
    public string CountryCode { get; set; } = "BR";

    [Required]
    public string DocumentType { get; set; } = "CPF";

    [Required]
    public string DocumentNumber { get; set; } = string.Empty;

    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}
