using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Triad.Io.Web.ViewModels;

namespace Triad.Io.Web.Services;

public sealed class ApiGateway(IHttpClientFactory clientFactory)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<(bool Success, string? Token, string? Role, string? TenantPrefix, string? PreferredCulture, string? PreferredRegionCode)> LoginAsync(LoginViewModel model)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        var payload = JsonSerializer.Serialize(new { email = model.Email, password = model.Password });
        using var response = await client.PostAsync("api/auth/login", new StringContent(payload, Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode)
        {
            return (false, null, null, null, null, null);
        }

        using var stream = await response.Content.ReadAsStreamAsync();
        var data = await JsonSerializer.DeserializeAsync<LoginResponseContract>(stream, JsonOptions);
        return (true, data?.AccessToken, data?.Role, data?.TenantPrefix, data?.PreferredCulture, data?.PreferredRegionCode);
    }

    public async Task<(bool Success, string? RegistrationId, string? MaskedEmail, string? ErrorMessage)> StartRegistrationAsync(RegisterTenantViewModel model)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        var payload = JsonSerializer.Serialize(new
        {
            countryCode = model.CountryCode,
            documentType = model.DocumentType,
            documentNumber = model.DocumentNumber,
            fullName = model.FullName,
            phoneNumber = model.PhoneNumber,
            email = model.Email,
            culture = CultureInfo.CurrentUICulture.Name
        });

        try
        {
            using var response = await client.PostAsync("api/onboarding/register/start", new StringContent(payload, Encoding.UTF8, "application/json"));
            if (!response.IsSuccessStatusCode)
            {
                var error = (await response.Content.ReadAsStringAsync()).Trim();
                return (false, null, null, string.IsNullOrWhiteSpace(error) ? null : error);
            }

            using var stream = await response.Content.ReadAsStreamAsync();
            var data = await JsonSerializer.DeserializeAsync<StartRegistrationResponseContract>(stream, JsonOptions);
            return (true, data?.RegistrationId, data?.MaskedEmail, null);
        }
        catch (HttpRequestException)
        {
            return (false, null, null, "API_UNREACHABLE");
        }
    }

    public async Task<(bool Success, string? ActivationToken)> VerifyRegistrationCodeAsync(ActivationCodeViewModel model)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        var payload = JsonSerializer.Serialize(new
        {
            registrationId = model.RegistrationId,
            code = model.Code
        });

        using var response = await client.PostAsync("api/onboarding/register/verify-code", new StringContent(payload, Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode)
        {
            return (false, null);
        }

        using var stream = await response.Content.ReadAsStreamAsync();
        var data = await JsonSerializer.DeserializeAsync<VerifyCodeResponseContract>(stream, JsonOptions);
        return (true, data?.ActivationToken);
    }

    public async Task<bool> ForgotPasswordAsync(string email, string culture)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        var payload = JsonSerializer.Serialize(new
        {
            email,
            culture
        });

        using var response = await client.PostAsync("api/auth/password/forgot", new StringContent(payload, Encoding.UTF8, "application/json"));
        return response.IsSuccessStatusCode;
    }

    public async Task<(bool Success, string? ActivationToken, string? ErrorMessage)> VerifyPasswordResetCodeAsync(ActivationCodeViewModel model)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        var normalizedCode = new string((model.Code ?? string.Empty).Where(char.IsDigit).ToArray());
        var payload = JsonSerializer.Serialize(new
        {
            resetId = model.ResetId,
            code = normalizedCode
        });

        using var response = await client.PostAsync("api/auth/password/verify-code", new StringContent(payload, Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode)
        {
            var error = (await response.Content.ReadAsStringAsync()).Trim();
            return (false, null, string.IsNullOrWhiteSpace(error) ? null : error);
        }

        using var stream = await response.Content.ReadAsStreamAsync();
        var data = await JsonSerializer.DeserializeAsync<VerifyCodeResponseContract>(stream, JsonOptions);
        return (true, data?.ActivationToken, null);
    }

    public async Task<bool> SetRegistrationPasswordAsync(SetPasswordViewModel model)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        var payload = JsonSerializer.Serialize(new
        {
            registrationId = model.RegistrationId,
            activationToken = model.ActivationToken,
            password = model.Password,
            confirmPassword = model.ConfirmPassword
        });

        using var response = await client.PostAsync("api/onboarding/register/set-password", new StringContent(payload, Encoding.UTF8, "application/json"));
        return response.IsSuccessStatusCode;
    }

    public async Task<(bool Success, string? Token, string? Role, string? TenantPrefix, string? PreferredCulture, string? PreferredRegionCode)> SetPasswordResetAsync(SetPasswordViewModel model)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        var payload = JsonSerializer.Serialize(new
        {
            resetId = model.ResetId,
            activationToken = model.ActivationToken,
            password = model.Password,
            confirmPassword = model.ConfirmPassword
        });

        using var response = await client.PostAsync("api/auth/password/set", new StringContent(payload, Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode)
        {
            return (false, null, null, null, null, null);
        }

        using var stream = await response.Content.ReadAsStreamAsync();
        var data = await JsonSerializer.DeserializeAsync<LoginResponseContract>(stream, JsonOptions);
        return (true, data?.AccessToken, data?.Role, data?.TenantPrefix, data?.PreferredCulture, data?.PreferredRegionCode);
    }

    public async Task<(bool Success, string? Token, string? Role, string? TenantPrefix, string? PreferredCulture, string? PreferredRegionCode)> AcceptTermsAndCompleteAsync(AcceptTermsViewModel model)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        var payload = JsonSerializer.Serialize(new
        {
            registrationId = model.RegistrationId,
            activationToken = model.ActivationToken,
            termVersion = "v1.0"
        });

        using var response = await client.PostAsync("api/onboarding/register/accept-terms", new StringContent(payload, Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode)
        {
            return (false, null, null, null, null, null);
        }

        using var stream = await response.Content.ReadAsStreamAsync();
        var data = await JsonSerializer.DeserializeAsync<LoginResponseContract>(stream, JsonOptions);
        return (true, data?.AccessToken, data?.Role, data?.TenantPrefix, data?.PreferredCulture, data?.PreferredRegionCode);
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
        public string PreferredCulture { get; set; } = "en";
        public string PreferredRegionCode { get; set; } = "US";
    }

    private sealed class StartRegistrationResponseContract
    {
        public string RegistrationId { get; set; } = string.Empty;
        public string MaskedEmail { get; set; } = string.Empty;
    }

    private sealed class VerifyCodeResponseContract
    {
        public string ActivationToken { get; set; } = string.Empty;
    }

    private sealed class ChatResponseContract
    {
        public string Response { get; set; } = string.Empty;
    }
}
