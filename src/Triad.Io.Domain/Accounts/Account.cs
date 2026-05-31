namespace Triad.Io.Domain.Accounts;

public sealed class Account
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public bool IsActive { get; set; } = true;
    public string Prefix { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string CountryCode { get; set; } = "BR";
    public string DocumentType { get; set; } = string.Empty;
    public string DocumentNumber { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string SegmentCode { get; set; } = "blank";
    public string SegmentMatrixVersion { get; set; } = "2026.05-v2";
    public string SegmentProvisioningStatus { get; set; } = "NOT_STARTED";
    public DateTime? SegmentProvisionedAtUtc { get; set; }
}
