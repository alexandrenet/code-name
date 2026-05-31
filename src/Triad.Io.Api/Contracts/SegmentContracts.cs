namespace Triad.Io.Api.Contracts;

public sealed record SegmentUpsertRequest(
    string Code,
    string Name,
    string Description,
    bool IsActive,
    bool IsDefault,
    string MatrixVersion,
    List<string> EnabledFeatures);
