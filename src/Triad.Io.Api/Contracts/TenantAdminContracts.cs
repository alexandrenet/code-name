namespace Triad.Io.Api.Contracts;

public sealed record TenantOverviewResponse(
    string AccountId,
    string DisplayName,
    string PlanCode,
    int TotalUsers,
    DateTime CreatedAt);

public sealed record UpdateTenantDisplayNameRequest(string DisplayName);

public sealed record UpdateSecuritySettingsRequest(
    int SessionTimeoutMinutes,
    bool RequirePasswordChange,
    int MinPasswordLength);

public sealed record DealStageConfigDto(string Name, string Color);

public sealed record UpdateCustomTypesRequest(
    List<string> ContactTypes,
    List<DealStageConfigDto> DealStages,
    List<string> ActivityTypes);

public sealed record TenantSecuritySettingsResponse(
    int SessionTimeoutMinutes,
    bool RequirePasswordChange,
    int MinPasswordLength);

public sealed record TenantCustomTypesResponse(
    List<string> ContactTypes,
    List<DealStageConfigDto> DealStages,
    List<string> ActivityTypes);
