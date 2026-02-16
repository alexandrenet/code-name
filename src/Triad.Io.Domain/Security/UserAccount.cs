using Triad.Io.Domain.Common;

namespace Triad.Io.Domain.Security;

public sealed class UserAccount : TenantScopedEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public bool TwoFactorEnabled { get; set; }
    public string? TwoFactorSecret { get; set; }
    public UserRole Role { get; set; } = UserRole.TenantUser;
    public List<string> PermissionProfileIds { get; set; } = [];
}

