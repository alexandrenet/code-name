using CodeName.Domain.Common;

namespace CodeName.Domain.Security;

public sealed class PermissionProfile : TenantScopedEntity
{
    public string Name { get; set; } = string.Empty;
    public List<string> Permissions { get; set; } = [];
}
