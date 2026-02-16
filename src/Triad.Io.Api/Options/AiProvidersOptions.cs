namespace Triad.Io.Api.Options;

public sealed class AiProvidersOptions
{
    public const string SectionName = "AiProviders";

    public string DefaultProvider { get; set; } = "Gemini";
    public bool EnableFallbackResponses { get; set; } = true;
    public GeminiOptions Gemini { get; set; } = new();
    public OpenAiOptions OpenAi { get; set; } = new();
}

public sealed class GeminiOptions
{
    public string BaseUrl { get; set; } = "https://generativelanguage.googleapis.com";
    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "gemini-1.5-flash";
}

public sealed class OpenAiOptions
{
    public string BaseUrl { get; set; } = "https://api.openai.com";
    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "gpt-4o-mini";
}

