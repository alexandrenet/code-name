namespace Triad.Io.Api.Options;

public sealed class OnboardingOptions
{
    public const string SectionName = "Onboarding";

    public string ActivationUrlBase { get; set; } = "http://localhost:5200/Account/Activate";
}
