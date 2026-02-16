namespace Triad.Io.Domain.Plans;

public sealed class SubscriptionPlan
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = string.Empty;
    public decimal MonthlyAmount { get; set; }
    public bool IsGeneric { get; set; }
    public List<string> EnabledFeatures { get; set; } = [];
}

