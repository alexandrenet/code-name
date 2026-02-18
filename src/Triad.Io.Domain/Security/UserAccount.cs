using Triad.Io.Domain.Common;

namespace Triad.Io.Domain.Security;

public sealed class UserAccount : TenantScopedEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PreferredCulture { get; set; } = "en";
    public string PreferredRegionCode { get; set; } = "US";
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public UserRole Role { get; set; } = UserRole.TenantUser;
    public List<string> PermissionProfileIds { get; set; } = [];
}

