using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using Triad.Io.Web.ViewModels;

namespace Triad.Io.Web.Services;

public sealed class ApiGateway(IHttpClientFactory clientFactory, IHttpContextAccessor? httpContextAccessor = null)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<(bool Success, string? Token, string? Role, string? PreferredCulture, string? PreferredRegionCode)> LoginAsync(LoginViewModel model)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        var payload = JsonSerializer.Serialize(new { email = model.Email, password = model.Password });
        using var response = await client.PostAsync("api/auth/login", new StringContent(payload, Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode)
        {
            return (false, null, null, null, null);
        }

        using var stream = await response.Content.ReadAsStreamAsync();
        var data = await JsonSerializer.DeserializeAsync<LoginResponseContract>(stream, JsonOptions);
        if (data is not null && !string.IsNullOrEmpty(data.RefreshToken))
        {
            httpContextAccessor?.HttpContext?.Session.SetString("refresh_token", data.RefreshToken);
        }
        return (true, data?.AccessToken, data?.Role, data?.PreferredCulture, data?.PreferredRegionCode);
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

    public async Task<UserProfileDto?> GetMyProfileAsync(string token)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.GetAsync("api/users/me/profile");
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<UserProfileDto>(stream, JsonOptions);
    }

    public async Task<UserProfileDto?> UpdateMyProfileAsync(string token, string displayName)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var payload = JsonSerializer.Serialize(new { displayName });
        using var response = await client.PutAsync("api/users/me/profile", new StringContent(payload, Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<UserProfileDto>(stream, JsonOptions);
    }

    public async Task<(bool Success, string? Error)> ChangeMyPasswordAsync(string token, string currentPassword, string newPassword, string confirmPassword)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var payload = JsonSerializer.Serialize(new
        {
            currentPassword,
            newPassword,
            confirmPassword
        });

        using var response = await client.PostAsync("api/users/me/change-password", new StringContent(payload, Encoding.UTF8, "application/json"));
        if (response.IsSuccessStatusCode)
        {
            return (true, null);
        }

        var error = (await response.Content.ReadAsStringAsync()).Trim();
        if (!string.IsNullOrWhiteSpace(error))
        {
            try
            {
                using var doc = JsonDocument.Parse(error);
                if (doc.RootElement.TryGetProperty("error", out var err) && err.ValueKind == JsonValueKind.String)
                {
                    error = err.GetString();
                }
            }
            catch
            {
                // keep the raw body when it is not JSON
            }
        }

        if (string.IsNullOrWhiteSpace(error))
        {
            error = $"HTTP {(int)response.StatusCode}";
        }

        return (false, error);
    }

    public async Task<string?> GetGoogleCalendarAuthorizationUrlAsync(string token)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.GetAsync("api/integrations/google/auth");
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        using var stream = await response.Content.ReadAsStreamAsync();
        var data = await JsonSerializer.DeserializeAsync<GoogleOAuthUrlResponseContract>(stream, JsonOptions);
        return data?.AuthorizationUrl;
    }

    public async Task<bool> DisconnectGoogleCalendarAsync(string token)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.DeleteAsync("api/integrations/google/disconnect");
        return response.IsSuccessStatusCode;
    }

    public async Task<(bool Success, int EligibleActivities, int SyncedActivities, int SkippedActivities, int FailedActivities)> SyncGoogleCalendarAsync(string token)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.PostAsync("api/integrations/google/sync", null);
        if (!response.IsSuccessStatusCode)
        {
            return (false, 0, 0, 0, 0);
        }

        using var stream = await response.Content.ReadAsStreamAsync();
        var data = await JsonSerializer.DeserializeAsync<GoogleCalendarSyncResponseContract>(stream, JsonOptions);
        return (true, data?.EligibleActivities ?? 0, data?.SyncedActivities ?? 0, data?.SkippedActivities ?? 0, data?.FailedActivities ?? 0);
    }

    public async Task<(bool Success, string? Token, string? Role, string? PreferredCulture, string? PreferredRegionCode)> SetPasswordResetAsync(SetPasswordViewModel model)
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
            return (false, null, null, null, null);
        }

        using var stream = await response.Content.ReadAsStreamAsync();
        var data = await JsonSerializer.DeserializeAsync<LoginResponseContract>(stream, JsonOptions);
        return (true, data?.AccessToken, data?.Role, data?.PreferredCulture, data?.PreferredRegionCode);
    }

    public async Task<(bool Success, string? Token, string? Role, string? PreferredCulture, string? PreferredRegionCode)> AcceptTermsAndCompleteAsync(AcceptTermsViewModel model)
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
            return (false, null, null, null, null);
        }

        using var stream = await response.Content.ReadAsStreamAsync();
        var data = await JsonSerializer.DeserializeAsync<LoginResponseContract>(stream, JsonOptions);
        return (true, data?.AccessToken, data?.Role, data?.PreferredCulture, data?.PreferredRegionCode);
    }

    public async Task<(bool Success, string? Response, string? Error, bool RequiresConfirmation, string? PendingCommandJson, List<ChatQuickReplyViewModel> QuickReplies)> SendChatAsync(string token, ChatViewModel model, IReadOnlyList<ChatHistoryItemViewModel>? history = null, CancellationToken cancellationToken = default)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var historyEntries = (history ?? [])
            .Where(x => !x.IsError && !string.IsNullOrWhiteSpace(x.Content))
            .Select(x => new { role = x.Role, content = x.Content })
            .ToList();

        var payload = JsonSerializer.Serialize(new
        {
            agentId = model.AgentId,
            message = model.Message,
            model = model.SelectedModel,
            actionId = model.ActionId,
            confirmation = model.Confirmation,
            pendingCommandJson = model.PendingCommandJson,
            history = historyEntries
        });
        using var response = await client.PostAsync("api/chat/send", new StringContent(payload, Encoding.UTF8, "application/json"), cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var error = (await response.Content.ReadAsStringAsync(cancellationToken)).Trim();
            if (string.IsNullOrWhiteSpace(error))
            {
                error = $"HTTP {(int)response.StatusCode}";
            }

            return (false, null, error, false, null, []);
        }

        using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var data = await JsonSerializer.DeserializeAsync<ChatResponseContract>(stream, JsonOptions, cancellationToken);
        return (
            true,
            data?.Response,
            null,
            data?.RequiresConfirmation ?? false,
            data?.PendingCommandJson,
            data?.QuickReplies?.Select(x => new ChatQuickReplyViewModel
            {
                Label = x.Label,
                Message = x.Message,
                ActionId = x.ActionId,
                Confirmation = x.Confirmation,
                PendingCommandJson = x.PendingCommandJson
            }).ToList() ?? []);
    }

    public async Task<List<ChatModelOptionViewModel>> GetChatModelsAsync(string token)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.GetAsync("api/chat/models");
        if (!response.IsSuccessStatusCode)
        {
            return [];
        }

        using var stream = await response.Content.ReadAsStreamAsync();
        var data = await JsonSerializer.DeserializeAsync<ChatModelsResponseContract>(stream, JsonOptions);
        return data?.Models?
            .Where(x => !string.IsNullOrWhiteSpace(x.Model))
            .Select(x => new ChatModelOptionViewModel
            {
                Value = x.Model,
                Label = $"{x.Provider} - {x.Model}"
            })
            .ToList() ?? [];
    }

    public async Task<List<ChatAgentOptionViewModel>> GetChatAgentsAsync(string token)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.GetAsync("api/chat/agents");
        if (!response.IsSuccessStatusCode)
        {
            return [];
        }

        using var stream = await response.Content.ReadAsStreamAsync();
        var data = await JsonSerializer.DeserializeAsync<List<ChatAgentContract>>(stream, JsonOptions);
        return data?
            .Where(x => !string.IsNullOrWhiteSpace(x.Id))
            .Select(x => new ChatAgentOptionViewModel
            {
                Value = x.Id,
                Label = string.IsNullOrWhiteSpace(x.Provider) ? x.Name : $"{x.Name} ({x.Provider})"
            })
            .ToList() ?? [];
    }

    public async Task<List<ChatHistoryItemViewModel>> GetChatHistoryAsync(string token, string agentId)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.GetAsync($"api/chat/history/{agentId}");
        if (!response.IsSuccessStatusCode)
        {
            return [];
        }

        using var stream = await response.Content.ReadAsStreamAsync();
        var data = await JsonSerializer.DeserializeAsync<List<ChatHistoryItemContract>>(stream, JsonOptions);
        return data?
            .Select(x => new ChatHistoryItemViewModel
            {
                Role = x.Role,
                Content = x.Content,
                IsError = x.IsError,
                QuickReplies = x.QuickReplies?.Select(qr => new ChatQuickReplyViewModel
                {
                    Label = qr.Label,
                    Message = qr.Message,
                    ActionId = qr.ActionId,
                    Confirmation = qr.Confirmation,
                    PendingCommandJson = qr.PendingCommandJson
                }).ToList() ?? []
            })
            .ToList() ?? [];
    }

    private sealed class LoginResponseContract
    {
        public string AccessToken { get; set; } = string.Empty;
        public string? RefreshToken { get; set; }
        public string Role { get; set; } = string.Empty;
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
        public bool RequiresConfirmation { get; set; }
        public string PendingCommandJson { get; set; } = string.Empty;
        public List<ChatQuickReplyContract> QuickReplies { get; set; } = [];
    }

    private sealed class ChatQuickReplyContract
    {
        public string Label { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string ActionId { get; set; } = string.Empty;
        public string Confirmation { get; set; } = string.Empty;
        public string PendingCommandJson { get; set; } = string.Empty;
    }

    private sealed class ChatModelsResponseContract
    {
        public List<ChatModelContract> Models { get; set; } = [];
    }

    private sealed class ChatModelContract
    {
        public string Provider { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
    }

    private sealed class ChatAgentContract
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Provider { get; set; } = string.Empty;
    }

    private sealed class ChatHistoryItemContract
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public bool IsError { get; set; }
        public DateTime TimestampUtc { get; set; }
        public List<ChatQuickReplyContract>? QuickReplies { get; set; }
    }

    // ── CRM DTOs ─────────────────────────────────────────────────────────────

    public async Task<List<ContactResponse>> GetContactsAsync(string token, int page = 1, string? search = null)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var url = $"api/crm/contacts?page={page}&pageSize=50";
        if (!string.IsNullOrWhiteSpace(search)) url += $"&q={Uri.EscapeDataString(search)}";
        using var response = await client.GetAsync(url);
        if (!response.IsSuccessStatusCode) return [];
        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<List<ContactResponse>>(stream, JsonOptions) ?? [];
    }

    public async Task<ContactResponse?> CreateContactAsync(string token, CreateContactRequest request)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var payload = JsonSerializer.Serialize(request, JsonOptions);
        using var response = await client.PostAsync("api/crm/contacts", new StringContent(payload, Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode) return null;
        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<ContactResponse>(stream, JsonOptions);
    }

    public async Task<ContactResponse?> UpdateContactAsync(string token, string id, UpdateContactRequest request)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var payload = JsonSerializer.Serialize(request, JsonOptions);
        using var response = await client.PutAsync($"api/crm/contacts/{id}", new StringContent(payload, Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode) return null;
        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<ContactResponse>(stream, JsonOptions);
    }

    public async Task<bool> DeleteContactAsync(string token, string id)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.DeleteAsync($"api/crm/contacts/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<List<CompanyResponse>> GetCompaniesAsync(string token, int page = 1, string? search = null)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var url = $"api/crm/companies?page={page}&pageSize=50";
        if (!string.IsNullOrWhiteSpace(search)) url += $"&q={Uri.EscapeDataString(search)}";
        using var response = await client.GetAsync(url);
        if (!response.IsSuccessStatusCode) return [];
        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<List<CompanyResponse>>(stream, JsonOptions) ?? [];
    }

    public async Task<CompanyResponse?> CreateCompanyAsync(string token, CreateCompanyRequest request)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var payload = JsonSerializer.Serialize(request, JsonOptions);
        using var response = await client.PostAsync("api/crm/companies", new StringContent(payload, Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode) return null;
        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<CompanyResponse>(stream, JsonOptions);
    }

    public async Task<CompanyResponse?> UpdateCompanyAsync(string token, string id, UpdateCompanyRequest request)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var payload = JsonSerializer.Serialize(request, JsonOptions);
        using var response = await client.PutAsync($"api/crm/companies/{id}", new StringContent(payload, Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode) return null;
        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<CompanyResponse>(stream, JsonOptions);
    }

    public async Task<bool> DeleteCompanyAsync(string token, string id)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.DeleteAsync($"api/crm/companies/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<CrmDashboardSummary?> GetCrmDashboardSummaryAsync(string token)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.GetAsync("api/crm/dashboard/summary");
        if (!response.IsSuccessStatusCode) return null;
        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<CrmDashboardSummary>(stream, JsonOptions);
    }

    // ── Pipeline / Deals ─────────────────────────────────────────────────────

    public async Task<Dictionary<string, List<DealResponse>>> GetDealsGroupedAsync(string token)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.GetAsync("api/crm/deals");
        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            throw new UnauthorizedAccessException("plan_blocked");
        if (!response.IsSuccessStatusCode) return [];
        using var stream = await response.Content.ReadAsStreamAsync();
        var list = await JsonSerializer.DeserializeAsync<List<DealResponse>>(stream, JsonOptions) ?? [];
        return list.GroupBy(d => d.Stage).ToDictionary(g => g.Key, g => g.ToList());
    }

    public async Task<DealResponse?> CreateDealAsync(string token, CreateDealRequest request)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var payload = JsonSerializer.Serialize(request, JsonOptions);
        using var response = await client.PostAsync("api/crm/deals", new StringContent(payload, Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode) return null;
        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<DealResponse>(stream, JsonOptions);
    }

    public async Task<DealResponse?> UpdateDealAsync(string token, string id, UpdateDealRequest request)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var payload = JsonSerializer.Serialize(request, JsonOptions);
        using var response = await client.PutAsync($"api/crm/deals/{id}", new StringContent(payload, Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode) return null;
        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<DealResponse>(stream, JsonOptions);
    }

    public async Task<bool> MoveDealStageAsync(string token, string id, string newStage)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var payload = JsonSerializer.Serialize(new { stage = newStage }, JsonOptions);
        using var response = await client.PatchAsync($"api/crm/deals/{id}/stage", new StringContent(payload, Encoding.UTF8, "application/json"));
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteDealAsync(string token, string id)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.DeleteAsync($"api/crm/deals/{id}");
        return response.IsSuccessStatusCode;
    }

    // ── Team ─────────────────────────────────────────────────────────────────

    public async Task<TeamListResponse?> GetTeamAsync(string token)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.GetAsync("api/account/team");
        if (!response.IsSuccessStatusCode) return null;
        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<TeamListResponse>(stream, JsonOptions);
    }

    public async Task<(bool Success, string? Error)> InviteUserAsync(string token, InviteUserRequest request)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var payload = JsonSerializer.Serialize(request, JsonOptions);
        using var response = await client.PostAsync("api/account/invite", new StringContent(payload, Encoding.UTF8, "application/json"));
        if (response.StatusCode == System.Net.HttpStatusCode.PaymentRequired)
            return (false, "limit_reached");
        if (!response.IsSuccessStatusCode) return (false, null);
        return (true, null);
    }

    public async Task<bool> RemoveTeamMemberAsync(string token, string userId)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.DeleteAsync($"api/account/team/{userId}");
        return response.IsSuccessStatusCode;
    }

    // ── Dashboard Summary ─────────────────────────────────────────────────────

    public async Task<DashboardSummaryDto?> GetDashboardSummaryAsync(string token)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.GetAsync("api/account/dashboard/summary");
        if (!response.IsSuccessStatusCode) return null;
        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<DashboardSummaryDto>(stream, JsonOptions);
    }

    public async Task<DashboardWidgetSummaryDto?> GetDashboardWidgetSummaryAsync(string token)
    {
        try {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return await client.GetFromJsonAsync<DashboardWidgetSummaryDto>("api/dashboard/summary");
        }
        catch { return null; }
    }

    // ── ERP / Products ────────────────────────────────────────────────────────

    public async Task<List<ProductResponse>> GetProductsAsync(string token, int page = 1, string? search = null, string? category = null)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var url = $"api/erp/products?page={page}&pageSize=50";
        if (!string.IsNullOrWhiteSpace(search)) url += $"&q={Uri.EscapeDataString(search)}";
        if (!string.IsNullOrWhiteSpace(category)) url += $"&category={Uri.EscapeDataString(category)}";
        using var response = await client.GetAsync(url);
        if (!response.IsSuccessStatusCode) return [];
        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<List<ProductResponse>>(stream, JsonOptions) ?? [];
    }

    public async Task<(ProductResponse? Product, string? Error)> CreateProductAsync(string token, CreateProductRequest request)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var payload = JsonSerializer.Serialize(request, JsonOptions);
        using var response = await client.PostAsync("api/erp/products", new StringContent(payload, Encoding.UTF8, "application/json"));
        if (response.StatusCode == System.Net.HttpStatusCode.Conflict) return (null, "sku_exists");
        if (!response.IsSuccessStatusCode) return (null, null);
        using var stream = await response.Content.ReadAsStreamAsync();
        var product = await JsonSerializer.DeserializeAsync<ProductResponse>(stream, JsonOptions);
        return (product, null);
    }

    public async Task<ProductResponse?> UpdateProductAsync(string token, string id, UpdateProductRequest request)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var payload = JsonSerializer.Serialize(request, JsonOptions);
        using var response = await client.PutAsync($"api/erp/products/{id}", new StringContent(payload, Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode) return null;
        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<ProductResponse>(stream, JsonOptions);
    }

    public async Task<bool> DeleteProductAsync(string token, string id)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.DeleteAsync($"api/erp/products/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> MoveStockAsync(string token, string productId, StockMoveRequest request)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var payload = JsonSerializer.Serialize(request, JsonOptions);
        using var response = await client.PostAsync($"api/erp/products/{productId}/stock/move", new StringContent(payload, Encoding.UTF8, "application/json"));
        return response.IsSuccessStatusCode;
    }

    public async Task<List<StockMovementResponse>> GetStockMovementsAsync(string token, string productId, int page = 1)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.GetAsync($"api/erp/products/{productId}/stock/movements?page={page}&pageSize=50");
        if (!response.IsSuccessStatusCode) return [];
        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<List<StockMovementResponse>>(stream, JsonOptions) ?? [];
    }

    // ── Notifications ─────────────────────────────────────────────────────────

    public async Task<List<NotificationResponse>> GetNotificationsAsync(string token, int page = 1)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.GetAsync($"api/notifications?page={page}&pageSize=50");
        if (!response.IsSuccessStatusCode) return [];
        using var stream = await response.Content.ReadAsStreamAsync();
        var paged = await JsonSerializer.DeserializeAsync<PagedNotificationResponse>(stream, JsonOptions);
        return paged?.Items?.ToList() ?? [];
    }

    private sealed class PagedNotificationResponse
    {
        public NotificationResponse[] Items { get; set; } = [];
        public int Page { get; set; }
        public int PageSize { get; set; }
        public long Total { get; set; }
    }

    public async Task<int> GetUnreadNotificationCountAsync(string token)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        try
        {
            using var response = await client.GetAsync("api/notifications/unread/count");
            if (!response.IsSuccessStatusCode) return 0;
            using var stream = await response.Content.ReadAsStreamAsync();
            using var doc = await JsonSerializer.DeserializeAsync<System.Text.Json.JsonDocument>(stream, JsonOptions);
            if (doc is not null && doc.RootElement.TryGetProperty("count", out var countEl) && countEl.TryGetInt32(out var count))
                return count;
        }
        catch { }
        return 0;
    }

    public async Task<bool> MarkNotificationReadAsync(string token, string id)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.PatchAsync($"api/notifications/{id}/read", new StringContent("{}", Encoding.UTF8, "application/json"));
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> MarkAllNotificationsReadAsync(string token)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.PatchAsync("api/notifications/read-all", new StringContent("{}", Encoding.UTF8, "application/json"));
        return response.IsSuccessStatusCode;
    }

    // ── ERP / Orders ──────────────────────────────────────────────────────────

    public async Task<List<OrderResponse>> GetOrdersAsync(string token, int page = 1, string? status = null)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var url = $"api/erp/orders?page={page}&pageSize=50";
        if (!string.IsNullOrWhiteSpace(status)) url += $"&status={Uri.EscapeDataString(status)}";
        using var response = await client.GetAsync(url);
        if (!response.IsSuccessStatusCode) return [];
        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<List<OrderResponse>>(stream, JsonOptions) ?? [];
    }

    public async Task<OrderResponse?> CreateOrderAsync(string token, CreateOrderRequest request)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var payload = JsonSerializer.Serialize(request, JsonOptions);
        using var response = await client.PostAsync("api/erp/orders", new StringContent(payload, Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode) return null;
        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<OrderResponse>(stream, JsonOptions);
    }

    public async Task<OrderResponse?> UpdateOrderAsync(string token, string id, UpdateOrderRequest request)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var payload = JsonSerializer.Serialize(request, JsonOptions);
        using var response = await client.PutAsync($"api/erp/orders/{id}", new StringContent(payload, Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode) return null;
        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<OrderResponse>(stream, JsonOptions);
    }

    public async Task<(OrderResponse? Order, List<StockErrorItem>? Errors)> ConfirmOrderAsync(string token, string id)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.PostAsync($"api/erp/orders/{id}/confirm", new StringContent("{}", Encoding.UTF8, "application/json"));
        if (response.StatusCode == HttpStatusCode.OK)
        {
            using var stream = await response.Content.ReadAsStreamAsync();
            var order = await JsonSerializer.DeserializeAsync<OrderResponse>(stream, JsonOptions);
            return (order, null);
        }
        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            try
            {
                using var stream = await response.Content.ReadAsStreamAsync();
                var errors = await JsonSerializer.DeserializeAsync<List<StockErrorItem>>(stream, JsonOptions);
                return (null, errors);
            }
            catch { }
        }
        return (null, null);
    }

    public async Task<OrderResponse?> ShipOrderAsync(string token, string id)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.PostAsync($"api/erp/orders/{id}/ship", new StringContent("{}", Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode) return null;
        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<OrderResponse>(stream, JsonOptions);
    }

    public async Task<OrderResponse?> DeliverOrderAsync(string token, string id)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.PostAsync($"api/erp/orders/{id}/deliver", new StringContent("{}", Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode) return null;
        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<OrderResponse>(stream, JsonOptions);
    }

    public async Task<OrderResponse?> CancelOrderAsync(string token, string id)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.PostAsync($"api/erp/orders/{id}/cancel", new StringContent("{}", Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode) return null;
        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<OrderResponse>(stream, JsonOptions);
    }

    public async Task<bool> DeleteOrderAsync(string token, string id)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.DeleteAsync($"api/erp/orders/{id}");
        return response.IsSuccessStatusCode;
    }

    // ── ERP Dashboard ─────────────────────────────────────────────────────────

    public async Task<ErpDashboardSummaryDto?> GetErpDashboardSummaryAsync(string token)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.GetAsync("api/erp/dashboard/summary");
        if (!response.IsSuccessStatusCode) return null;
        using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<ErpDashboardSummaryDto>(stream, JsonOptions);
    }

    // ── Branding ──────────────────────────────────────────────────────────────

    public async Task<BrandingContract?> GetBrandingAsync(string token)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        try
        {
            using var response = await client.GetAsync("api/account/branding");
            if (!response.IsSuccessStatusCode) return null;
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<BrandingContract>(stream, JsonOptions);
        }
        catch { return null; }
    }

    public async Task<bool> UpdateBrandingAsync(string token, string? brandName, string? logoUrl, string? primaryColor, string? secondaryColor, string? customDomain)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        try
        {
            var payload = JsonSerializer.Serialize(new { brandName, logoUrl, primaryColor, secondaryColor, customDomain }, JsonOptions);
            using var response = await client.PutAsync("api/account/branding", new StringContent(payload, Encoding.UTF8, "application/json"));
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    // ── CRM Activities ────────────────────────────────────────────────────────

    public async Task<List<ActivityItem>> GetActivitiesByDateRangeAsync(string token, DateTime from, DateTime to)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.GetAsync($"api/crm/activities?from={from:O}&to={to:O}");
            if (!response.IsSuccessStatusCode) return [];
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<List<ActivityItem>>(stream, JsonOptions) ?? [];
        }
        catch { return []; }
    }

    public async Task<bool> CompleteActivityAsync(string token, string id)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.PostAsync($"api/crm/activities/{id}/complete", null);
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    // ── Executive Dashboard ───────────────────────────────────────────────────

    public async Task<ExecutiveSummaryResponse?> GetExecutiveSummaryAsync(string token)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.GetAsync("api/dashboard/executive");
            if (!response.IsSuccessStatusCode) return null;
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<ExecutiveSummaryResponse>(stream, JsonOptions);
        }
        catch { return null; }
    }

    // ── Team Productivity ─────────────────────────────────────────────────────

    public async Task<List<TeamProductivityItem>> GetTeamProductivityAsync(string token, int days = 30)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.GetAsync($"api/reports/team-productivity?days={days}");
            if (!response.IsSuccessStatusCode) return [];
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<List<TeamProductivityItem>>(stream, JsonOptions) ?? [];
        }
        catch { return []; }
    }

    // ── Contact CSV Import ────────────────────────────────────────────────────

    public async Task<ContactImportResultItem?> ImportContactsAsync(string token, IBrowserFile file)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var content = new MultipartFormDataContent();
            var stream = file.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024);
            var fileContent = new StreamContent(stream);
            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("text/csv");
            content.Add(fileContent, "file", file.Name);
            using var response = await client.PostAsync("api/crm/contacts/import", content);
            if (!response.IsSuccessStatusCode) return null;
            using var respStream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<ContactImportResultItem>(respStream, JsonOptions);
        }
        catch { return null; }
    }

    // ── CRM Analytics ─────────────────────────────────────────────────────────

    public async Task<FunnelResponse?> GetCrmFunnelAsync(string token)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        try
        {
            using var response = await client.GetAsync("api/crm/analytics/funnel");
            if (!response.IsSuccessStatusCode) return null;
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<FunnelResponse>(stream, JsonOptions);
        }
        catch { return null; }
    }

    public async Task<ContactsGrowthResponse?> GetContactsGrowthAsync(string token)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        try
        {
            using var response = await client.GetAsync("api/crm/analytics/contacts-growth");
            if (!response.IsSuccessStatusCode) return null;
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<ContactsGrowthResponse>(stream, JsonOptions);
        }
        catch { return null; }
    }

    public async Task<WinRateResponse?> GetWinRateAsync(string token)
    {
        using var client = clientFactory.CreateClient("ApiClient");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        try
        {
            using var response = await client.GetAsync("api/crm/analytics/win-rate");
            if (!response.IsSuccessStatusCode) return null;
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<WinRateResponse>(stream, JsonOptions);
        }
        catch { return null; }
    }

    // ── Global Search ─────────────────────────────────────────────────────────

    public async Task<List<SearchResultItem>> SearchAsync(string token, string query)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.GetAsync($"api/search?q={Uri.EscapeDataString(query)}&limit=10");
            if (!response.IsSuccessStatusCode) return [];
            using var stream = await response.Content.ReadAsStreamAsync();
            var result = await JsonSerializer.DeserializeAsync<SearchResponse>(stream, JsonOptions);
            return result?.Results ?? [];
        }
        catch { return []; }
    }

    // ── Subscription ─────────────────────────────────────────────────────────

    public async Task<SubscriptionInfo?> GetSubscriptionAsync(string token)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.GetAsync("api/account/subscription");
            if (!response.IsSuccessStatusCode) return null;
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<SubscriptionInfo>(stream, JsonOptions);
        }
        catch { return null; }
    }

    public async Task<bool> RequestUpgradeAsync(string token, string plan, string? notes)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var payload = JsonSerializer.Serialize(new { requestedPlan = plan, notes }, JsonOptions);
            using var response = await client.PostAsync("api/account/subscription/upgrade-request",
                new StringContent(payload, Encoding.UTF8, "application/json"));
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    // ── Tenant Admin ─────────────────────────────────────────────────────────

    public async Task<TenantOverviewDto?> GetTenantOverviewAsync(string token)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.GetAsync("api/admin/tenant/overview");
            if (!response.IsSuccessStatusCode) return null;
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<TenantOverviewDto>(stream, JsonOptions);
        }
        catch { return null; }
    }

    public async Task<TenantOverviewDto?> UpdateTenantDisplayNameAsync(string token, string displayName)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var payload = JsonSerializer.Serialize(new { displayName }, JsonOptions);
            using var response = await client.PutAsync("api/admin/tenant/display-name",
                new StringContent(payload, Encoding.UTF8, "application/json"));
            if (!response.IsSuccessStatusCode) return null;
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<TenantOverviewDto>(stream, JsonOptions);
        }
        catch { return null; }
    }

    public async Task<TenantSecurityDto?> GetTenantSecurityAsync(string token)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.GetAsync("api/admin/tenant/security");
            if (!response.IsSuccessStatusCode) return null;
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<TenantSecurityDto>(stream, JsonOptions);
        }
        catch { return null; }
    }

    public async Task<bool> UpdateTenantSecurityAsync(string token, TenantSecurityDto settings)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var payload = JsonSerializer.Serialize(settings, JsonOptions);
            using var response = await client.PutAsync("api/admin/tenant/security",
                new StringContent(payload, Encoding.UTF8, "application/json"));
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<TenantCustomTypesDto?> GetTenantCustomTypesAsync(string token)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.GetAsync("api/admin/tenant/custom-types");
            if (!response.IsSuccessStatusCode) return null;
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<TenantCustomTypesDto>(stream, JsonOptions);
        }
        catch { return null; }
    }

    public async Task<bool> UpdateTenantCustomTypesAsync(string token, TenantCustomTypesDto types)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var payload = JsonSerializer.Serialize(types, JsonOptions);
            using var response = await client.PutAsync("api/admin/tenant/custom-types",
                new StringContent(payload, Encoding.UTF8, "application/json"));
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    // ── Super Admin ───────────────────────────────────────────────────────────

    public async Task<List<TenantSummaryDto>> GetTenantsAsync(string token)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.GetAsync("api/superadmin/tenants");
            if (!response.IsSuccessStatusCode) return [];
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<List<TenantSummaryDto>>(stream, JsonOptions) ?? [];
        }
        catch { return []; }
    }

    public async Task<bool> SuspendTenantAsync(string token, string id)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.PostAsync($"api/superadmin/tenants/{id}/suspend", null);
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<bool> ActivateTenantAsync(string token, string id)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.PostAsync($"api/superadmin/tenants/{id}/activate", null);
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<List<FeatureFlagDto>> GetFeatureFlagsAsync(string token)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.GetAsync("api/superadmin/feature-flags");
            if (!response.IsSuccessStatusCode) return [];
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<List<FeatureFlagDto>>(stream, JsonOptions) ?? [];
        }
        catch { return []; }
    }

    public async Task<FeatureFlagDto?> CreateFeatureFlagAsync(string token, string key, string description, bool enabledGlobally)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var payload = JsonSerializer.Serialize(new { key, description, enabledGlobally }, JsonOptions);
            using var response = await client.PostAsync("api/superadmin/feature-flags", new StringContent(payload, Encoding.UTF8, "application/json"));
            if (!response.IsSuccessStatusCode) return null;
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<FeatureFlagDto>(stream, JsonOptions);
        }
        catch { return null; }
    }

    public async Task<bool> UpdateFeatureFlagAsync(string token, string id, string key, string description, bool enabledGlobally, List<string> enabledForAccountIds, List<string> disabledForAccountIds)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var payload = JsonSerializer.Serialize(new { key, description, enabledGlobally, enabledForAccountIds, disabledForAccountIds }, JsonOptions);
            using var response = await client.PutAsync($"api/superadmin/feature-flags/{id}", new StringContent(payload, Encoding.UTF8, "application/json"));
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<bool> DeleteFeatureFlagAsync(string token, string id)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.DeleteAsync($"api/superadmin/feature-flags/{id}");
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<List<AdBannerDto>> GetSuperAdminBannersAsync(string token)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.GetAsync("api/superadmin/ads/banners");
            if (!response.IsSuccessStatusCode) return [];
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<List<AdBannerDto>>(stream, JsonOptions) ?? [];
        }
        catch { return []; }
    }

    public async Task<AdBannerDto?> CreateBannerAsync(string token, AdBannerDto dto)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var payload = JsonSerializer.Serialize(new { dto.Title, dto.ImageUrl, dto.LinkUrl, dto.Position, dto.IsActive, dto.TargetPlanCodes }, JsonOptions);
            using var response = await client.PostAsync("api/superadmin/ads/banners", new StringContent(payload, Encoding.UTF8, "application/json"));
            if (!response.IsSuccessStatusCode) return null;
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<AdBannerDto>(stream, JsonOptions);
        }
        catch { return null; }
    }

    public async Task<bool> UpdateBannerAsync(string token, string id, AdBannerDto dto)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var payload = JsonSerializer.Serialize(new { dto.Title, dto.ImageUrl, dto.LinkUrl, dto.Position, dto.IsActive, dto.TargetPlanCodes }, JsonOptions);
            using var response = await client.PutAsync($"api/superadmin/ads/banners/{id}", new StringContent(payload, Encoding.UTF8, "application/json"));
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<bool> DeleteBannerAsync(string token, string id)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.DeleteAsync($"api/superadmin/ads/banners/{id}");
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    // ── Onboarding ────────────────────────────────────────────────────────────

    public async Task<bool> CompleteOnboardingAsync(string token)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.PostAsync("api/account/onboarding/complete", null);
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    // ── Ads ───────────────────────────────────────────────────────────────────

    public async Task<List<AdBannerDto>> GetActiveBannersAsync(string token)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.GetAsync("api/ads/banners");
            if (!response.IsSuccessStatusCode) return [];
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<List<AdBannerDto>>(stream, JsonOptions) ?? [];
        }
        catch { return []; }
    }

    public async Task TrackBannerImpressionAsync(string token, string bannerId)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            await client.PostAsync($"api/ads/banners/{bannerId}/impression", null);
        }
        catch { }
    }

    public async Task TrackBannerClickAsync(string token, string bannerId)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            await client.PostAsync($"api/ads/banners/{bannerId}/click", null);
        }
        catch { }
    }

    // ── Auth / Refresh & Logout ───────────────────────────────────────────────

    private async Task<(string AccessToken, string RefreshToken)?> TryRefreshTokenAsync()
    {
        var refreshToken = httpContextAccessor?.HttpContext?.Session.GetString("refresh_token");
        if (string.IsNullOrEmpty(refreshToken)) return null;

        using var client = clientFactory.CreateClient("ApiClient");
        var payload = JsonSerializer.Serialize(new { refreshToken });
        using var response = await client.PostAsync("api/auth/refresh",
            new StringContent(payload, Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode) return null;

        using var stream = await response.Content.ReadAsStreamAsync();
        var data = await JsonSerializer.DeserializeAsync<LoginResponseContract>(stream, JsonOptions);
        if (data is null) return null;

        httpContextAccessor!.HttpContext!.Session.SetString("access_token", data.AccessToken);
        httpContextAccessor.HttpContext.Session.SetString("refresh_token", data.RefreshToken ?? string.Empty);
        return (data.AccessToken, data.RefreshToken ?? string.Empty);
    }

    public async Task LogoutAsync(string accessToken)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            await client.PostAsync("api/auth/logout", null);
        }
        catch { }
        finally
        {
            httpContextAccessor?.HttpContext?.Session.Clear();
        }
    }

    // ── ERP Financial Report ──────────────────────────────────────────────────

    public async Task<FinancialReportResponse?> GetErpFinancialReportAsync(string token, int year)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.GetAsync($"api/erp/reports/financial?year={year}");
            if (!response.IsSuccessStatusCode) return null;
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<FinancialReportResponse>(stream, JsonOptions);
        }
        catch { return null; }
    }

    // ── Billing / Stripe ──────────────────────────────────────────────────────

    public async Task<CheckoutResponse?> CreateCheckoutSessionAsync(string token, string planCode)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var payload = JsonSerializer.Serialize(new CheckoutRequest(planCode), JsonOptions);
            using var response = await client.PostAsync("api/billing/checkout",
                new StringContent(payload, Encoding.UTF8, "application/json"));
            if (!response.IsSuccessStatusCode) return null;
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<CheckoutResponse>(stream, JsonOptions);
        }
        catch { return null; }
    }

    // ── User Activity Feed ────────────────────────────────────────────────────

    public async Task<List<UserActivityItemDto>> GetMyActivityAsync(string token, int limit = 20)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.GetAsync($"api/users/me/activity?limit={limit}");
            if (!response.IsSuccessStatusCode) return [];
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<List<UserActivityItemDto>>(stream, JsonOptions) ?? [];
        }
        catch { return []; }
    }

    // ── Super Admin Analytics ─────────────────────────────────────────────────

    public async Task<PlatformOverviewResponse?> GetSuperAdminAnalyticsAsync(string token)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.GetAsync("api/superadmin/analytics/overview");
            if (!response.IsSuccessStatusCode) return null;
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<PlatformOverviewResponse>(stream, JsonOptions);
        }
        catch { return null; }
    }

    // ── Email Templates ───────────────────────────────────────────────────────

    public async Task<List<EmailTemplateDto>?> GetEmailTemplatesAsync()
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            using var response = await client.GetAsync("api/admin/email-templates");
            if (!response.IsSuccessStatusCode) return null;
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<List<EmailTemplateDto>>(stream, JsonOptions);
        }
        catch { return null; }
    }

    public async Task<bool> UpdateEmailTemplateAsync(string key, string subject, string body)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            var payload = JsonSerializer.Serialize(new { Subject = subject, Body = body }, JsonOptions);
            using var response = await client.PutAsync($"api/admin/email-templates/{key}", new StringContent(payload, Encoding.UTF8, "application/json"));
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    // ── Inbound Webhooks ──────────────────────────────────────────────────────

    public async Task<List<InboundWebhookDto>?> GetInboundWebhooksAsync()
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            using var response = await client.GetAsync("api/webhooks/inbound");
            if (!response.IsSuccessStatusCode) return null;
            using var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<List<InboundWebhookDto>>(stream, JsonOptions);
        }
        catch { return null; }
    }

    public async Task<bool> CreateInboundWebhookAsync(string name)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            var payload = JsonSerializer.Serialize(new { Name = name, NameField = "name", EmailField = "email", PhoneField = "phone" }, JsonOptions);
            using var response = await client.PostAsync("api/webhooks/inbound", new StringContent(payload, Encoding.UTF8, "application/json"));
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<bool> ToggleInboundWebhookAsync(string id)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            using var response = await client.PatchAsync($"api/webhooks/inbound/{id}/toggle", new StringContent("{}", Encoding.UTF8, "application/json"));
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<bool> DeleteInboundWebhookAsync(string id)
    {
        try
        {
            using var client = clientFactory.CreateClient("ApiClient");
            using var response = await client.DeleteAsync($"api/webhooks/inbound/{id}");
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }
}

// ── CRM public record types (web layer) ──────────────────────────────────────

public sealed record ContactResponse(string Id, string Name, string? Email, string? Phone, string? CompanyId, string? CompanyName, string[] Tags, string? Notes, string Type, DateTime CreatedAtUtc);
public sealed record CompanyResponse(string Id, string Name, string? TaxId, string? Website, string? Phone, string? Email, string[] Tags, string? Notes, DateTime CreatedAtUtc);
public sealed record CreateContactRequest(string Name, string Type, string? Email, string? Phone, string? CompanyId, string[] Tags, string? Notes);
public sealed record UpdateContactRequest(string? Name, string? Type, string? Email, string? Phone, string? CompanyId, string[]? Tags, string? Notes);
public sealed record CreateCompanyRequest(string Name, string? TaxId, string? Website, string? Phone, string? Email, string[] Tags, string? Notes);
public sealed record UpdateCompanyRequest(string? Name, string? TaxId, string? Website, string? Phone, string? Email, string[]? Tags, string? Notes);
public sealed record CrmDashboardSummary(long TotalContacts, int ContactLimit, double ContactLimitPercent, bool IsBasicPlan, long TotalCompanies, long RecentActivityCount, List<RecentContactItem> RecentContacts);
public sealed record RecentContactItem(string Id, string Name, string? Email, DateTime CreatedAtUtc);

// ── Pipeline / Deal DTOs ──────────────────────────────────────────────────────
public sealed record DealResponse(string Id, string Title, decimal Value, string Currency,
    string Stage, int ProbabilityPercent, string? ContactId, string? CompanyId,
    DateTime? ExpectedCloseDate, string? AssignedToUserId, string? Notes,
    DateTime CreatedAtUtc, DateTime? UpdatedAtUtc);
public sealed record CreateDealRequest(string Title, decimal Value, string Currency, string Stage,
    int ProbabilityPercent, string? ContactId, string? CompanyId,
    DateTime? ExpectedCloseDate, string? AssignedToUserId, string? Notes);
public sealed record UpdateDealRequest(string? Title, decimal? Value, string? Currency, string? Stage,
    int? ProbabilityPercent, string? ContactId, string? CompanyId,
    DateTime? ExpectedCloseDate, string? AssignedToUserId, string? Notes);

// ── Team DTOs ─────────────────────────────────────────────────────────────────
public sealed record TeamMemberDto(string UserId, string Name, string Email, string Role, DateTime JoinedAt);
public sealed record TeamListResponse(List<TeamMemberDto> Users, int Count, int MaxAllowed, string PlanName);
public sealed record InviteUserRequest(string Email, string Role);
public sealed record InviteResponse(string InvitationId, string InviteeEmail, DateTime ExpiresAt);

// ── Dashboard Summary DTO ─────────────────────────────────────────────────────
public sealed record DashboardSummaryDto(
    int AiMessagesThisMonth, int AiMessagesLimit,
    long CrmContactsCount, string ActivePlanName,
    DateTime? PlanExpiresAt, bool IsExpired);

// ── Dashboard Widget Summary ──────────────────────────────────────────────────
public record DashboardWidgetSummaryDto(
    int TotalContacts,
    int OpenDealsCount,
    decimal OpenDealsValue,
    string DealsCurrency,
    int OrdersThisMonth,
    decimal RevenueThisMonth,
    string OrdersCurrency,
    int PendingNotificationsCount);

// ── ERP / Products DTOs ───────────────────────────────────────────────────────
public sealed record ProductResponse(string Id, string Name, string SKU, string? Description, string? Category, decimal UnitPrice, string Currency, int StockQuantity, int MinStockAlert, bool IsActive, DateTime CreatedAtUtc, DateTime? UpdatedAtUtc);
public sealed record CreateProductRequest(string Name, string SKU, string? Description, string? Category, decimal UnitPrice, string Currency, int StockQuantity, int MinStockAlert);
public sealed record UpdateProductRequest(string? Name, string? Description, string? Category, decimal? UnitPrice, string? Currency, int? MinStockAlert, bool? IsActive);
public sealed record StockMoveRequest(string Type, int Quantity, string? Reason, string? ReferenceId);
public sealed record StockMovementResponse(string Id, string ProductId, string Type, int Quantity, string? Reason, DateTime CreatedAtUtc);

// ── Notifications DTOs ────────────────────────────────────────────────────────
public sealed record NotificationResponse(string Id, string Title, string Body, string Type, bool IsRead, string? Link, DateTime CreatedAtUtc);

// ── ERP / Orders DTOs ─────────────────────────────────────────────────────────
public sealed record OrderItemRequest(string ProductId, int Quantity);
public sealed record CreateOrderRequest(string? ContactId, string? CompanyId, string Currency, string? Notes, List<OrderItemRequest> Items);
public sealed record UpdateOrderRequest(string? ContactId, string? CompanyId, string? Currency, string? Notes, List<OrderItemRequest>? Items);
public sealed record OrderItemResponse(string ProductId, string ProductName, string SKU, int Quantity, decimal UnitPrice, decimal Total);
public sealed record OrderResponse(string Id, string OrderNumber, string? ContactId, string? CompanyId, string Status, List<OrderItemResponse> Items, decimal Total, string Currency, string? Notes, DateTime CreatedAtUtc, DateTime? UpdatedAtUtc, DateTime? ConfirmedAt, DateTime? ShippedAt, DateTime? DeliveredAt);
public sealed record StockErrorItem(string ProductId, string ProductName, int Required, int Available);

// ── ERP Dashboard DTOs ────────────────────────────────────────────────────────
public sealed record TopSellingProductDto(string ProductId, string ProductName, string SKU, int TotalQuantitySold, decimal TotalRevenue);
public sealed record ErpDashboardSummaryDto(long TotalProducts, long LowStockCount, long TotalOrdersThisMonth, decimal RevenueThisMonth, long PendingOrdersCount, List<TopSellingProductDto> TopSellingProducts);

// ── Branding DTOs ─────────────────────────────────────────────────────────────
public sealed record BrandingContract(string? BrandName, string? LogoUrl, string? PrimaryColor, string? SecondaryColor, string? CustomDomain);
internal sealed record GoogleOAuthUrlResponseContract(string AuthorizationUrl);
internal sealed record GoogleCalendarSyncResponseContract(int EligibleActivities, int SyncedActivities, int SkippedActivities, int FailedActivities);

// ── CRM Analytics DTOs ────────────────────────────────────────────────────────
public sealed record FunnelResponse(List<FunnelStageItem> Stages);
public sealed record FunnelStageItem(string Stage, int Count, decimal TotalValue);
public sealed record ContactsGrowthResponse(List<string> Months, List<int> Counts);
public sealed record WinRateResponse(int TotalDeals, int WonDeals, int LostDeals, double WinRate, decimal AvgDealValue);

// ── Global Search DTOs ────────────────────────────────────────────────────────
public sealed record SearchResultItem(string Type, string Id, string Label, string Subtitle, string Href);
public sealed record SearchResponse(List<SearchResultItem> Results);

// ── CRM Activity DTOs ─────────────────────────────────────────────────────────
public sealed record ActivityItem(string Id, string Title, string Type, string Status, string? ScheduledAt, string? ContactName);

// ── Executive Dashboard DTOs ──────────────────────────────────────────────────
public sealed record ExecutiveSummaryResponse(
    int ActiveContacts,
    decimal WonDealsValue30d,
    decimal OrdersRevenue30d,
    int PendingOrders,
    int LowStockProducts,
    List<MonthlyRevenuePoint> MonthlyRevenue);
public sealed record MonthlyRevenuePoint(string Month, decimal Revenue);

// ── Team Productivity DTOs ────────────────────────────────────────────────────
public sealed record TeamProductivityItem(string UserId, string FullName, int TotalActivities, int CompletedActivities, int PendingTasks);

// ── Contact CSV Import DTOs ───────────────────────────────────────────────────
public sealed record ContactImportResultItem(int Imported, List<ImportErrorItem> Errors);
public sealed record ImportErrorItem(int Line, string Message);

// ── Subscription DTOs ────────────────────────────────────────────────────────
public sealed record SubscriptionInfo(string PlanCode, DateTime? TrialEndsAt, int ContactsUsed, int ContactsLimit, int UsersUsed, int UsersLimit, string BillingEmail, List<PlanOption> AvailablePlans);
public sealed record PlanOption(string Code, string Name, string Description, decimal PriceMonthly, int ContactsLimit, int UsersLimit, List<string> Features);
public sealed record UserProfileDto(string UserId, string DisplayName, string Email, bool IsTotpEnabled, string PreferredCulture, string PreferredRegionCode);

// ── Tenant Admin DTOs ─────────────────────────────────────────────────────────
public sealed record TenantOverviewDto(string AccountId, string DisplayName, string PlanCode, int TotalUsers, DateTime CreatedAt);
public sealed record TenantSecurityDto(int SessionTimeoutMinutes, bool RequirePasswordChange, int MinPasswordLength);
public sealed record DealStageDto(string Name, string Color);
public sealed record TenantCustomTypesDto(List<string> ContactTypes, List<DealStageDto> DealStages, List<string> ActivityTypes);

// ── Super Admin DTOs ──────────────────────────────────────────────────────────
public sealed class TenantSummaryDto
{
    public string Id { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string ContactEmail { get; set; } = "";
    public string PlanCode { get; set; } = "";
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public long UserCount { get; set; }
}

public sealed class FeatureFlagDto
{
    public string Id { get; set; } = "";
    public string Key { get; set; } = "";
    public string Description { get; set; } = "";
    public bool EnabledGlobally { get; set; }
    public List<string> EnabledForAccountIds { get; set; } = [];
    public List<string> DisabledForAccountIds { get; set; } = [];
    public DateTime UpdatedAt { get; set; }
}

public sealed class AdBannerDto
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public string LinkUrl { get; set; } = "";
    public string Position { get; set; } = "Top";
    public bool IsActive { get; set; } = true;
    public List<string> TargetPlanCodes { get; set; } = ["basic"];
    public int ImpressionCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

// ── ERP Financial Report DTOs ─────────────────────────────────────────────────
public record FinancialReportResponse(
    int Year,
    List<MonthlyRevenueItem> MonthlyRevenue,
    StatusBreakdownItem StatusBreakdown,
    decimal AverageTicket,
    string AverageTicketFormatted,
    decimal TotalRevenue,
    string TotalRevenueFormatted,
    List<TopProductItem> TopProducts);

public record MonthlyRevenueItem(int Month, string MonthName, decimal Revenue, string RevenueFormatted, int OrderCount);
public record StatusBreakdownItem(int Draft, int Confirmed, int Shipped, int Delivered, int Cancelled);
public record TopProductItem(string ProductId, string ProductName, decimal TotalRevenue, string TotalRevenueFormatted, int QuantitySold);

// ── User Activity Feed DTOs ───────────────────────────────────────────────────
public sealed record UserActivityItemDto(string Id, string Action, string Details, string IpAddress, DateTime Timestamp);

// ── Billing / Stripe DTOs ─────────────────────────────────────────────────────
public sealed record CheckoutRequest(string PlanCode);

// ── Email Templates ──────────────────────────────────────────────────────────
public class EmailTemplateDto
{
    public string TemplateKey { get; set; } = "";
    public string SubjectTemplate { get; set; } = "";
    public string BodyTemplate { get; set; } = "";
    public string[]? Variables { get; set; }
}

// ── Inbound Webhooks ─────────────────────────────────────────────────────────
public class InboundWebhookDto
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string WebhookKey { get; set; } = "";
    public bool IsActive { get; set; }
}

// ── Super Admin Analytics ────────────────────────────────────────────────────
public record PlatformOverviewResponse(
    int TotalTenants, int ActiveTenantsLast30Days, int TotalUsers,
    Dictionary<string, int> PlanDistribution,
    List<TenantVolumeItem> Top10TenantsByVolume,
    List<MonthlyGrowthItem> MonthlyGrowthLast6Months);
public record TenantVolumeItem(string AccountId, string AccountName, int ContactCount, int OrderCount);
public record MonthlyGrowthItem(int Year, int Month, int NewTenants);
public sealed record CheckoutResponse(string? CheckoutUrl);
