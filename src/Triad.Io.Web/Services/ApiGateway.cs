using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Triad.Io.Web.ViewModels;

namespace Triad.Io.Web.Services;

public sealed class ApiGateway(IHttpClientFactory clientFactory)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<(bool Success, string? Token, string? Role, string? TenantPrefix)> LoginAsync(LoginViewModel model)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        var payload = JsonSerializer.Serialize(new { email = model.Email, password = model.Password });
        using var response = await client.PostAsync("api/auth/login", new StringContent(payload, Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode)
        {
            return (false, null, null, null);
        }

        using var stream = await response.Content.ReadAsStreamAsync();
        var data = await JsonSerializer.DeserializeAsync<LoginResponseContract>(stream, JsonOptions);
        return (true, data?.AccessToken, data?.Role, data?.TenantPrefix);
    }

    public async Task<bool> RegisterTenantAsync(RegisterTenantViewModel model)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        var payload = JsonSerializer.Serialize(new
        {
            businessName = model.BusinessName,
            documentNumber = model.DocumentNumber,
            isLegalEntity = model.IsLegalEntity,
            contactName = model.ContactName,
            contactEmail = model.ContactEmail,
            password = model.Password,
            enableTwoFactor = model.EnableTwoFactor,
            acceptTrialAgreement = model.AcceptTrialAgreement
        });

        using var response = await client.PostAsync("api/onboarding/register", new StringContent(payload, Encoding.UTF8, "application/json"));
        return response.IsSuccessStatusCode;
    }

    public async Task<string?> SendChatAsync(string token, ChatViewModel model)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var payload = JsonSerializer.Serialize(new { agentId = model.AgentId, message = model.Message });
        using var response = await client.PostAsync("api/chat/send", new StringContent(payload, Encoding.UTF8, "application/json"));

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        using var stream = await response.Content.ReadAsStreamAsync();
        var data = await JsonSerializer.DeserializeAsync<ChatResponseContract>(stream, JsonOptions);
        return data?.Response;
    }

    private sealed class LoginResponseContract
    {
        public string AccessToken { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string TenantPrefix { get; set; } = string.Empty;
    }

    private sealed class ChatResponseContract
    {
        public string Response { get; set; } = string.Empty;
    }
}

