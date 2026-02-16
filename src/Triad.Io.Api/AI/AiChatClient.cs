using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Triad.Io.Api.Options;
using Triad.Io.Domain.Agents;
using Microsoft.Extensions.Options;

namespace Triad.Io.Api.AI;

public sealed class AiChatClient(HttpClient httpClient, IOptions<AiProvidersOptions> options) : IAiChatClient
{
    private readonly AiProvidersOptions _options = options.Value;

    public async Task<string> GenerateResponseAsync(string tenantId, AiAgent agent, string message, CancellationToken cancellationToken)
    {
        var provider = ResolveProvider(agent.Provider, _options.DefaultProvider);

        return provider switch
        {
            "openai" => await CallOpenAiAsync(tenantId, agent, message, cancellationToken),
            _ => await CallGeminiAsync(tenantId, agent, message, cancellationToken)
        };
    }

    private static string ResolveProvider(string? provider, string defaultProvider)
    {
        var target = string.IsNullOrWhiteSpace(provider) ? defaultProvider : provider;
        var normalized = target.Trim().ToLowerInvariant();
        return normalized is "openai" or "gemini" ? normalized : "gemini";
    }

    private async Task<string> CallGeminiAsync(string tenantId, AiAgent agent, string message, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.Gemini.ApiKey))
        {
            return BuildFallback("Gemini API key is not configured.", tenantId, agent, message);
        }

        var endpoint = $"{_options.Gemini.BaseUrl.TrimEnd('/')}/v1beta/models/{_options.Gemini.Model}:generateContent?key={_options.Gemini.ApiKey}";
        var prompt = BuildPrompt(tenantId, agent, message);
        var payload = JsonSerializer.Serialize(new
        {
            contents = new[]
            {
                new
                {
                    parts = new[] { new { text = prompt } }
                }
            }
        });

        using var response = await httpClient.PostAsync(endpoint, new StringContent(payload, Encoding.UTF8, "application/json"), cancellationToken);
        var responseText = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return BuildFallback($"Gemini error {response.StatusCode}.", tenantId, agent, message, responseText);
        }

        using var json = JsonDocument.Parse(responseText);
        var text = json.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        return string.IsNullOrWhiteSpace(text) ? "No content returned by Gemini." : text;
    }

    private async Task<string> CallOpenAiAsync(string tenantId, AiAgent agent, string message, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.OpenAi.ApiKey))
        {
            return BuildFallback("OpenAI API key is not configured.", tenantId, agent, message);
        }

        var endpoint = $"{_options.OpenAi.BaseUrl.TrimEnd('/')}/v1/chat/completions";
        var systemPrompt = BuildSystemPrompt(tenantId, agent);

        var payload = JsonSerializer.Serialize(new
        {
            model = _options.OpenAi.Model,
            messages = new object[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = message }
            }
        });

        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
        {
            Content = new StringContent(payload, Encoding.UTF8, "application/json")
        };

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.OpenAi.ApiKey);

        using var response = await httpClient.SendAsync(request, cancellationToken);
        var responseText = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return BuildFallback($"OpenAI error {response.StatusCode}.", tenantId, agent, message, responseText);
        }

        using var json = JsonDocument.Parse(responseText);
        var text = json.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();

        return string.IsNullOrWhiteSpace(text) ? "No content returned by OpenAI." : text;
    }

    private static string BuildPrompt(string tenantId, AiAgent agent, string message)
    {
        var policy = agent.Policy;
        return $$"""
You are agent {{agent.Name}} for tenant {{tenantId}}.
Allowed actions: {{policy.AllowedActionsTemplate}}
Forbidden actions: {{policy.ForbiddenActionsTemplate}}
Knowledge base: {{policy.KnowledgeBaseSummary}}
User message: {{message}}
""";
    }

    private static string BuildSystemPrompt(string tenantId, AiAgent agent)
    {
        var policy = agent.Policy;
        return $$"""
You are agent {{agent.Name}} for tenant {{tenantId}}.
Only perform: {{policy.AllowedActionsTemplate}}.
Never perform: {{policy.ForbiddenActionsTemplate}}.
Use this knowledge context: {{policy.KnowledgeBaseSummary}}.
""";
    }

    private string BuildFallback(string reason, string tenantId, AiAgent agent, string message, string? providerRaw = null)
    {
        if (!_options.EnableFallbackResponses)
        {
            throw new InvalidOperationException(reason);
        }

        var detail = string.IsNullOrWhiteSpace(providerRaw) ? string.Empty : $" Provider response: {providerRaw}";
        return $"[{agent.Provider}] fallback: {reason} Tenant: {tenantId}. Message: {message}.{detail}";
    }
}

