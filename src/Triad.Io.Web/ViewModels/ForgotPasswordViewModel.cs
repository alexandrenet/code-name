using System.ComponentModel.DataAnnotations;

namespace Triad.Io.Web.ViewModels;

public sealed class ForgotPasswordViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}
