using Triad.Io.Web.Services;
using Triad.Io.Web.ViewModels;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Triad.Io.Web.Controllers;

public sealed class AccountController(
    ApiGateway apiGateway,
    IWebHostEnvironment environment,
    IStringLocalizer<SharedResource> localizer,
    IHttpClientFactory httpClientFactory) : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        var model = new LoginViewModel();

        if (environment.IsDevelopment())
        {
            model.Email = "admin@triad-io.local";
            model.Password = "Admin@1234";
        }

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await apiGateway.LoginAsync(model);
        if (!result.Success || string.IsNullOrWhiteSpace(result.Token))
        {
            ViewBag.Error = localizer["InvalidCredentials"];
            return View(model);
        }

        HttpContext.Session.SetString("access_token", result.Token);
        HttpContext.Session.SetString("role", result.Role ?? string.Empty);
        HttpContext.Session.SetString("tenant_prefix", result.TenantPrefix ?? string.Empty);
        HttpContext.Session.SetString("preferred_region", result.PreferredRegionCode ?? string.Empty);
        ApplyPreferredCulture(result.PreferredCulture);

        return RedirectToAction("Index", "Dashboard");
    }

    [HttpGet]
    public IActionResult Register()
    {
        var locale = System.Globalization.CultureInfo.CurrentUICulture.Name.ToLowerInvariant();
        var defaultCountry = locale.StartsWith("pt")
            ? "BR"
            : (locale.StartsWith("es") ? "ES" : "US");

        return View(new RegisterTenantViewModel
        {
            CountryCode = defaultCountry
        });
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterTenantViewModel model)
    {
        ApplyLocalizedRegisterValidation(model);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var started = await apiGateway.StartRegistrationAsync(model);
        if (!started.Success)
        {
            ViewBag.Error = LocalizeRegistrationError(started.ErrorMessage);
            return View(model);
        }

        return RedirectToAction(nameof(RegisterSuccess), new { maskedEmail = started.MaskedEmail });
    }

    [HttpGet]
    public IActionResult RegisterSuccess(string maskedEmail)
    {
        ViewBag.MaskedEmail = maskedEmail;
        return View();
    }

    [HttpGet("Account/Activate")]
    public IActionResult Activate(string? registrationId, string? mode, string? resetId)
    {
        var normalizedMode = NormalizeActivationMode(mode);
        if (normalizedMode == "reset")
        {
            if (string.IsNullOrWhiteSpace(resetId))
            {
                return RedirectToAction(nameof(ForgotPassword));
            }

            return View("ActivateCode", new ActivationCodeViewModel
            {
                Mode = "reset",
                ResetId = resetId
            });
        }

        if (string.IsNullOrWhiteSpace(registrationId))
        {
            return RedirectToAction(nameof(Register));
        }

        return View("ActivateCode", new ActivationCodeViewModel
        {
            Mode = "registration",
            RegistrationId = registrationId
        });
    }

    [HttpPost]
    public async Task<IActionResult> Activate(ActivationCodeViewModel model)
    {
        var isResetMode = NormalizeActivationMode(model.Mode) == "reset" || !string.IsNullOrWhiteSpace(model.ResetId);
        if (isResetMode)
        {
            ModelState.Remove(nameof(ActivationCodeViewModel.RegistrationId));
        }
        else
        {
            ModelState.Remove(nameof(ActivationCodeViewModel.ResetId));
        }

        var normalizedCode = new string((model.Code ?? string.Empty).Where(char.IsDigit).ToArray());
        model.Code = normalizedCode;
        if (string.IsNullOrWhiteSpace(normalizedCode))
        {
            ViewBag.Error = localizer["ValidationRequiredField", localizer["ValidationCode"]];
            return View("ActivateCode", model);
        }

        if (!ModelState.IsValid)
        {
            return View("ActivateCode", model);
        }

        if (isResetMode)
        {
            var resetId = !string.IsNullOrWhiteSpace(model.ResetId) ? model.ResetId : model.RegistrationId;
            var resetVerification = await apiGateway.VerifyPasswordResetCodeAsync(new ActivationCodeViewModel
            {
                Mode = "reset",
                ResetId = resetId,
                Code = model.Code
            });
            if (!resetVerification.Success || string.IsNullOrWhiteSpace(resetVerification.ActivationToken))
            {
                ViewBag.Error = LocalizeResetCodeError(resetVerification.ErrorMessage);
                model.Mode = "reset";
                model.ResetId = resetId;
                model.RegistrationId = string.Empty;
                return View("ActivateCode", model);
            }

            return RedirectToAction(nameof(SetupPassword), new
            {
                mode = "reset",
                resetId,
                activationToken = resetVerification.ActivationToken
            });
        }

        var verification = await apiGateway.VerifyRegistrationCodeAsync(model);
        if (!verification.Success || string.IsNullOrWhiteSpace(verification.ActivationToken))
        {
            ViewBag.Error = localizer["InvalidValidationCode"];
            return View("ActivateCode", model);
        }

        return RedirectToAction(nameof(SetupPassword), new
        {
            registrationId = model.RegistrationId,
            activationToken = verification.ActivationToken
        });
    }

    [HttpGet]
    public IActionResult SetupPassword(string? registrationId, string? resetId, string activationToken, string? mode = "registration")
    {
        var normalizedMode = NormalizeActivationMode(mode);
        if (normalizedMode == "reset")
        {
            if (string.IsNullOrWhiteSpace(resetId) || string.IsNullOrWhiteSpace(activationToken))
            {
                return RedirectToAction(nameof(ForgotPassword));
            }

            return View(new SetPasswordViewModel
            {
                Mode = "reset",
                ResetId = resetId,
                ActivationToken = activationToken
            });
        }

        if (string.IsNullOrWhiteSpace(registrationId) || string.IsNullOrWhiteSpace(activationToken))
        {
            return RedirectToAction(nameof(Register));
        }

        return View(new SetPasswordViewModel
        {
            Mode = "registration",
            RegistrationId = registrationId,
            ActivationToken = activationToken
        });
    }

    [HttpPost]
    public async Task<IActionResult> SetupPassword(SetPasswordViewModel model)
    {
        var isResetMode = NormalizeActivationMode(model.Mode) == "reset" || !string.IsNullOrWhiteSpace(model.ResetId);
        if (isResetMode)
        {
            ModelState.Remove(nameof(SetPasswordViewModel.RegistrationId));
        }
        else
        {
            ModelState.Remove(nameof(SetPasswordViewModel.ResetId));
        }

        if (string.IsNullOrWhiteSpace(model.Password) || string.IsNullOrWhiteSpace(model.ConfirmPassword) || string.IsNullOrWhiteSpace(model.ActivationToken))
        {
            ViewBag.Error = localizer["SetPasswordFailed"];
            return View(model);
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (NormalizeActivationMode(model.Mode) == "reset")
        {
            var resetCompleted = await apiGateway.SetPasswordResetAsync(model);
            if (!resetCompleted.Success || string.IsNullOrWhiteSpace(resetCompleted.Token))
            {
                ViewBag.Error = localizer["SetPasswordFailed"];
                return View(model);
            }

            HttpContext.Session.SetString("access_token", resetCompleted.Token);
            HttpContext.Session.SetString("role", resetCompleted.Role ?? string.Empty);
            HttpContext.Session.SetString("tenant_prefix", resetCompleted.TenantPrefix ?? string.Empty);
            HttpContext.Session.SetString("preferred_region", resetCompleted.PreferredRegionCode ?? string.Empty);
            ApplyPreferredCulture(resetCompleted.PreferredCulture);

            return RedirectToAction("Index", "Dashboard");
        }

        var success = await apiGateway.SetRegistrationPasswordAsync(model);
        if (!success)
        {
            ViewBag.Error = localizer["SetPasswordFailed"];
            return View(model);
        }

        return RedirectToAction(nameof(AcceptTerms), new
        {
            registrationId = model.RegistrationId,
            activationToken = model.ActivationToken
        });
    }

    [HttpGet]
    public IActionResult AcceptTerms(string registrationId, string activationToken)
    {
        if (string.IsNullOrWhiteSpace(registrationId) || string.IsNullOrWhiteSpace(activationToken))
        {
            return RedirectToAction(nameof(Register));
        }

        var culture = System.Globalization.CultureInfo.CurrentUICulture.Name;
        var termsPdfUrl = Url.Action(nameof(TermsPdf), "Account", new { culture }) ?? "/Account/TermsPdf";

        return View(new AcceptTermsViewModel
        {
            RegistrationId = registrationId,
            ActivationToken = activationToken,
            TermsPdfUrl = termsPdfUrl
        });
    }

    [HttpPost]
    public async Task<IActionResult> AcceptTerms(AcceptTermsViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var completed = await apiGateway.AcceptTermsAndCompleteAsync(model);
        if (!completed.Success || string.IsNullOrWhiteSpace(completed.Token))
        {
            ViewBag.Error = localizer["CompleteRegistrationFailed"];
            var culture = System.Globalization.CultureInfo.CurrentUICulture.Name;
            model.TermsPdfUrl = Url.Action(nameof(TermsPdf), "Account", new { culture }) ?? "/Account/TermsPdf";
            return View(model);
        }

        HttpContext.Session.SetString("access_token", completed.Token);
        HttpContext.Session.SetString("role", completed.Role ?? string.Empty);
        HttpContext.Session.SetString("tenant_prefix", completed.TenantPrefix ?? string.Empty);
        HttpContext.Session.SetString("preferred_region", completed.PreferredRegionCode ?? string.Empty);
        ApplyPreferredCulture(completed.PreferredCulture);

        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult ForgotPassword(string? email = null)
    {
        return View(new ForgotPasswordViewModel
        {
            Email = email?.Trim() ?? string.Empty
        });
    }

    [HttpPost]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var culture = System.Globalization.CultureInfo.CurrentUICulture.Name;
        var sent = await apiGateway.ForgotPasswordAsync(model.Email, culture);
        if (!sent)
        {
            ViewBag.Error = localizer["ForgotPasswordFailed"];
            return View(model);
        }

        return RedirectToAction(nameof(ForgotPasswordSent));
    }

    [HttpGet]
    public IActionResult ForgotPasswordSent()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> TermsPdf(string? culture, CancellationToken cancellationToken)
    {
        using var client = httpClientFactory.CreateClient("ApiClient");
        var normalizedCulture = NormalizeCulture(culture);
        var encodedCulture = Uri.EscapeDataString(normalizedCulture);
        using var response = await client.GetAsync($"api/onboarding/terms/pdf?culture={encodedCulture}", cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return StatusCode((int)response.StatusCode);
        }

        var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/pdf";
        var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        Response.Headers.ContentDisposition = $"inline; filename=\"{BuildTermsDisplayFileName(normalizedCulture)}\"";

        return File(bytes, contentType);
    }

    private static string NormalizeCulture(string? culture)
    {
        var normalized = (culture ?? "en").Trim();
        return normalized switch
        {
            "pt-BR" => "pt-BR",
            "pt" => "pt-BR",
            "es" => "es",
            "en" => "en",
            _ when normalized.StartsWith("pt", StringComparison.OrdinalIgnoreCase) => "pt-BR",
            _ when normalized.StartsWith("es", StringComparison.OrdinalIgnoreCase) => "es",
            _ => "en"
        };
    }

    private static string NormalizeActivationMode(string? mode)
    {
        return string.Equals(mode?.Trim(), "reset", StringComparison.OrdinalIgnoreCase)
            ? "reset"
            : "registration";
    }

    private static string BuildTermsDisplayFileName(string culture)
    {
        var planName = culture switch
        {
            "pt-BR" => "Basico",
            "es" => "Basico",
            _ => "Basic"
        };

        return $"Triad IO - {planName} Termo de Uso {culture}.pdf";
    }

    private void ApplyLocalizedRegisterValidation(RegisterTenantViewModel model)
    {
        ValidateRequired(nameof(model.CountryCode), model.CountryCode, localizer["Region"]);
        ValidateRequired(nameof(model.DocumentType), model.DocumentType, localizer["DocumentType"]);
        ValidateRequired(nameof(model.DocumentNumber), model.DocumentNumber, localizer["DocumentNumber"]);
        ValidateRequired(nameof(model.FullName), model.FullName, localizer["FullName"]);
        ValidateRequired(nameof(model.Email), model.Email, localizer["Email"]);
        ValidatePhoneRequired(model.CountryCode, model.PhoneNumber, localizer["PhoneNumber"]);

        if (!string.IsNullOrWhiteSpace(model.Email))
        {
            var emailValidator = new EmailAddressAttribute();
            if (!emailValidator.IsValid(model.Email))
            {
                ModelState.Remove(nameof(model.Email));
                ModelState.AddModelError(nameof(model.Email), localizer["ValidationEmailInvalid"]);
            }
        }
    }

    private void ValidateRequired(string fieldName, string? value, string fieldLabel)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        ModelState.Remove(fieldName);
        ModelState.AddModelError(fieldName, localizer["ValidationRequiredField", fieldLabel]);
    }

    private void ValidatePhoneRequired(string? countryCode, string? phone, string fieldLabel)
    {
        if (HasLocalPhoneDigits(countryCode, phone))
        {
            return;
        }

        ModelState.Remove(nameof(RegisterTenantViewModel.PhoneNumber));
        ModelState.AddModelError(nameof(RegisterTenantViewModel.PhoneNumber), localizer["ValidationRequiredField", fieldLabel]);
    }

    private static bool HasLocalPhoneDigits(string? countryCode, string? phone)
    {
        var digits = new string((phone ?? string.Empty).Where(char.IsDigit).ToArray());
        if (digits.Length == 0)
        {
            return false;
        }

        var code = (countryCode ?? string.Empty).Trim().ToUpperInvariant();
        if (DialingCodeByCountry.TryGetValue(code, out var ddiDigits) && digits.StartsWith(ddiDigits, StringComparison.Ordinal))
        {
            digits = digits.Substring(ddiDigits.Length);
        }

        return digits.Any(char.IsDigit);
    }

    private static readonly IReadOnlyDictionary<string, string> DialingCodeByCountry = new Dictionary<string, string>
    {
        ["AG"] = "1", ["AO"] = "244", ["AR"] = "54", ["AU"] = "61", ["BB"] = "1", ["BO"] = "591", ["BR"] = "55", ["BS"] = "1", ["BZ"] = "501", ["CA"] = "1",
        ["CL"] = "56", ["CO"] = "57", ["CR"] = "506", ["CU"] = "53", ["CV"] = "238", ["DM"] = "1", ["DO"] = "1", ["EC"] = "593", ["ES"] = "34", ["FJ"] = "679",
        ["FM"] = "691", ["GB"] = "44", ["GD"] = "1", ["GH"] = "233", ["GM"] = "220", ["GQ"] = "240", ["GT"] = "502", ["GW"] = "245", ["GY"] = "592", ["HN"] = "504",
        ["IE"] = "353", ["IN"] = "91", ["JM"] = "1", ["KE"] = "254", ["KI"] = "686", ["KN"] = "1", ["LC"] = "1", ["LR"] = "231", ["LS"] = "266", ["MT"] = "356",
        ["MU"] = "230", ["MW"] = "265", ["MX"] = "52", ["MZ"] = "258", ["NA"] = "264", ["NG"] = "234", ["NI"] = "505", ["NZ"] = "64", ["PA"] = "507", ["PE"] = "51",
        ["PH"] = "63", ["PK"] = "92", ["PR"] = "1", ["PT"] = "351", ["PY"] = "595", ["RW"] = "250", ["SB"] = "677", ["SC"] = "248", ["SG"] = "65", ["SL"] = "232",
        ["SS"] = "211", ["ST"] = "239", ["SV"] = "503", ["SZ"] = "268", ["TL"] = "670", ["TT"] = "1", ["TZ"] = "255", ["UG"] = "256", ["US"] = "1", ["UY"] = "598",
        ["VC"] = "1", ["VE"] = "58", ["WS"] = "685", ["ZA"] = "27", ["ZM"] = "260", ["ZW"] = "263"
    };

    private string LocalizeRegistrationError(string? errorMessage)
    {
        if (string.IsNullOrWhiteSpace(errorMessage))
        {
            return localizer["RegistrationFailed"];
        }

        var normalized = errorMessage.Trim().Trim('"');
        return normalized switch
        {
            "API_UNREACHABLE" => localizer["ApiUnavailable"],
            "E-mail already in use." => localizer["EmailAlreadyInUse"],
            "Document already in use." => localizer["DocumentAlreadyInUse"],
            "Registration already started for this e-mail or document." => localizer["RegistrationAlreadyStarted"],
            "Invalid document for selected country." => localizer["InvalidDocumentForRegion"],
            "Full name and phone are required." => localizer["FullNameAndPhoneRequired"],
            "E-mail is required." => localizer["EmailRequired"],
            _ => localizer["RegistrationFailed"]
        };
    }

    private string LocalizeResetCodeError(string? errorMessage)
    {
        if (string.IsNullOrWhiteSpace(errorMessage))
        {
            return localizer["InvalidValidationCode"];
        }

        var normalized = errorMessage.Trim().Trim('"');
        return normalized switch
        {
            "Reset id and verification code are required." => localizer["InvalidValidationCode"],
            "Invalid reset request." => localizer["InvalidValidationCode"],
            "Verification code expired." => localizer["InvalidValidationCode"],
            "Too many attempts." => localizer["InvalidValidationCode"],
            "Invalid verification code." => localizer["InvalidValidationCode"],
            _ => localizer["InvalidValidationCode"]
        };
    }

    private void ApplyPreferredCulture(string? culture)
    {
        var normalized = NormalizeCulture(culture);
        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(normalized)),
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true
            });
    }
}
