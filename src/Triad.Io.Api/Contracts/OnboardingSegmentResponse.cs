namespace Triad.Io.Api.Contracts;

public sealed record OnboardingSegmentResponse(
    string Id,
    string Name,
    string Description,
    bool IsBlank = false);
