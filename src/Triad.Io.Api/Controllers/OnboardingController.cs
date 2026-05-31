using System.Security.Cryptography;
using Triad.Io.Api.Contracts;
using Triad.Io.Api.Extensions;
using Triad.Io.Api.Infrastructure.Mongo;
using Triad.Io.Api.Options;
using Triad.Io.Api.Security;
using Triad.Io.Api.Services;
using Triad.Io.Domain.Accounts;
using Triad.Io.Domain.Onboarding;
using Triad.Io.Domain.Plans;
using Triad.Io.Domain.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System.Text.Json;

namespace Triad.Io.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class OnboardingController(
    MongoContext context,
    TenantPrefixService prefixService,
    PasswordHasher passwordHasher,
    JwtTokenService tokenService,
    IEmailSender emailSender,
    IOptions<OnboardingOptions> onboardingOptions,
    IWebHostEnvironment environment,
    ILogger<OnboardingController> logger) : ControllerBase
{
    [HttpPost("register/start")]
    public async Task<ActionResult<StartRegistrationResponse>> StartRegistration(
        [FromBody] StartRegistrationRequest request,
        CancellationToken cancellationToken)
    {
        var countryCode = NormalizeCountryCode(request.CountryCode);
        var documentType = request.DocumentType.Trim().ToUpperInvariant();
        var documentNumber = NormalizeDocumentNumber(request.DocumentNumber);
        if (!IsValidDocument(countryCode, documentType, documentNumber))
        {
            return BadRequest("Invalid document for selected country.");
        }

        if (string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.PhoneNumber))
        {
            return BadRequest("Full name and phone are required.");
        }

        var email = request.Email.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(email))
        {
            return BadRequest("E-mail is required.");
        }

        var userExists = await context.Users.Find(x => x.Email == email).AnyAsync(cancellationToken);
        if (userExists)
        {
            return Conflict("E-mail already in use.");
        }

        var accountExists = await context.Accounts
            .Find(x => x.CountryCode == countryCode && x.DocumentType == documentType && x.DocumentNumber == documentNumber)
            .AnyAsync(cancellationToken);
        if (accountExists)
        {
            return Conflict("Document already in use.");
        }

        var registrationExists = await context.RegistrationRequests
            .Find(x => x.Email == email || (x.CountryCode == countryCode && x.DocumentType == documentType && x.DocumentNumber == documentNumber))
            .AnyAsync(cancellationToken);
        if (registrationExists)
        {
            return Conflict("Registration already started for this e-mail or document.");
        }

        var registration = new RegistrationRequest
        {
            CountryCode = countryCode,
            DocumentType = documentType,
            DocumentNumber = documentNumber,
            FullName = request.FullName.Trim(),
            PhoneNumber = request.PhoneNumber.Trim(),
            Email = email,
            PreferredCulture = NormalizeCulture(request.Culture),
            Status = "PENDING_EMAIL_VERIFICATION"
        };

        var verificationCode = GenerateVerificationCodeEntry(registration.Id, email);
        var activationLink = BuildActivationLink(onboardingOptions.Value.ActivationUrlBase, registration.Id);

        try
        {
            await emailSender.SendWelcomeActivationAsync(
                registration.FullName,
                email,
                activationLink,
                verificationCode.PlainCode,
                registration.PreferredCulture,
                cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to send onboarding activation e-mail to {Email}", email);
            return StatusCode(StatusCodes.Status500InternalServerError, "Could not send activation e-mail.");
        }

        try
        {
            await context.RegistrationRequests.InsertOneAsync(registration, cancellationToken: cancellationToken);
            await context.EmailVerificationCodes.InsertOneAsync(verificationCode.Entry, cancellationToken: cancellationToken);
        }
        catch (MongoWriteException writeException) when (writeException.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            logger.LogWarning(writeException, "Duplicate registration detected after e-mail dispatch for {Email}", email);
            return Conflict("Registration already started for this e-mail or document.");
        }
        catch (Exception exception)
        {
            await context.RegistrationRequests.DeleteOneAsync(x => x.Id == registration.Id, cancellationToken);
            logger.LogError(exception, "Failed to persist onboarding registration for {Email}", email);
            return StatusCode(StatusCodes.Status500InternalServerError, "Could not complete registration start.");
        }

        return Created(string.Empty, new StartRegistrationResponse
        {
            RegistrationId = registration.Id,
            Status = registration.Status,
            EmailSent = true,
            MaskedEmail = MaskEmail(email)
        });
    }

    [HttpPost("register/resend-email")]
    public async Task<ActionResult<object>> ResendWelcomeEmail(
        [FromBody] ResendRegistrationEmailRequest request,
        CancellationToken cancellationToken)
    {
        var registrationId = request.RegistrationId.Trim();
        var registration = await context.RegistrationRequests.Find(x => x.Id == registrationId).FirstOrDefaultAsync(cancellationToken);
        if (registration is null)
        {
            return NotFound("Registration not found.");
        }

        if (registration.Status != "PENDING_EMAIL_VERIFICATION")
        {
            return BadRequest("Registration is not pending e-mail verification.");
        }

        var verificationCode = GenerateVerificationCodeEntry(registration.Id, registration.Email);
        var activationLink = BuildActivationLink(onboardingOptions.Value.ActivationUrlBase, registration.Id);

        try
        {
            await emailSender.SendWelcomeActivationAsync(
                registration.FullName,
                registration.Email,
                activationLink,
                verificationCode.PlainCode,
                registration.PreferredCulture,
                cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to resend onboarding activation e-mail to {Email}", registration.Email);
            return StatusCode(StatusCodes.Status500InternalServerError, "Could not send activation e-mail.");
        }

        try
        {
            var now = DateTime.UtcNow;
            var invalidateUpdate = Builders<EmailVerificationCode>.Update.Set(x => x.ConsumedAtUtc, now);
            await context.EmailVerificationCodes.UpdateManyAsync(
                x => x.RegistrationId == registration.Id && x.ConsumedAtUtc == null,
                invalidateUpdate,
                cancellationToken: cancellationToken);

            await context.EmailVerificationCodes.InsertOneAsync(verificationCode.Entry, cancellationToken: cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to persist resend verification code for {RegistrationId}", registration.Id);
            return StatusCode(StatusCodes.Status500InternalServerError, "Could not complete e-mail resend.");
        }

        return Ok(new { emailSent = true });
    }

    [HttpPost("register/verify-code")]
    public async Task<ActionResult<VerifyRegistrationCodeResponse>> VerifyCode(
        [FromBody] VerifyRegistrationCodeRequest request,
        CancellationToken cancellationToken)
    {
        var registrationId = request.RegistrationId.Trim();
        var registration = await context.RegistrationRequests.Find(x => x.Id == registrationId).FirstOrDefaultAsync(cancellationToken);
        if (registration is null)
        {
            return NotFound("Registration not found.");
        }

        if (registration.Status != "PENDING_EMAIL_VERIFICATION")
        {
            return BadRequest("Registration is not pending code verification.");
        }

        var codeEntry = await context.EmailVerificationCodes
            .Find(x => x.RegistrationId == registrationId && x.ConsumedAtUtc == null)
            .SortByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (codeEntry is null)
        {
            return Unauthorized("Verification code not found.");
        }

        if (DateTime.UtcNow > codeEntry.ExpiresAtUtc)
        {
            return StatusCode(StatusCodes.Status410Gone, "Verification code expired.");
        }

        if (codeEntry.Attempts >= codeEntry.MaxAttempts)
        {
            return StatusCode(StatusCodes.Status429TooManyRequests, "Too many attempts.");
        }

        if (!passwordHasher.Verify(request.Code.Trim(), codeEntry.CodeHash))
        {
            var attemptsUpdate = Builders<EmailVerificationCode>.Update.Inc(x => x.Attempts, 1);
            await context.EmailVerificationCodes.UpdateOneAsync(x => x.Id == codeEntry.Id, attemptsUpdate, cancellationToken: cancellationToken);
            return Unauthorized("Invalid verification code.");
        }

        var consumedAt = DateTime.UtcNow;
        var consumedUpdate = Builders<EmailVerificationCode>.Update.Set(x => x.ConsumedAtUtc, consumedAt);
        await context.EmailVerificationCodes.UpdateOneAsync(x => x.Id == codeEntry.Id, consumedUpdate, cancellationToken: cancellationToken);

        var activationToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();
        var registrationUpdate = Builders<RegistrationRequest>.Update
            .Set(x => x.Status, "PENDING_PASSWORD_SETUP")
            .Set(x => x.ActivationTokenHash, passwordHasher.Hash(activationToken))
            .Set(x => x.ActivationTokenExpiresAtUtc, consumedAt.AddMinutes(30))
            .Set(x => x.UpdatedAtUtc, consumedAt);
        await context.RegistrationRequests.UpdateOneAsync(x => x.Id == registrationId, registrationUpdate, cancellationToken: cancellationToken);

        return Ok(new VerifyRegistrationCodeResponse
        {
            RegistrationId = registrationId,
            ActivationToken = activationToken,
            NextStep = "PASSWORD_SETUP"
        });
    }

    [HttpPost("register/set-password")]
    public async Task<ActionResult<object>> SetPassword(
        [FromBody] SetRegistrationPasswordRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Password.Length < 8)
        {
            return BadRequest("Password must have at least 8 characters.");
        }

        if (!string.Equals(request.Password, request.ConfirmPassword, StringComparison.Ordinal))
        {
            return BadRequest("Password and confirmation do not match.");
        }

        var registration = await ValidateActivationSessionAsync(request.RegistrationId, request.ActivationToken, cancellationToken);
        if (registration is null)
        {
            return Unauthorized("Activation session is invalid.");
        }

        if (registration.Status != "PENDING_PASSWORD_SETUP")
        {
            return BadRequest("Registration is not waiting for password setup.");
        }

        var update = Builders<RegistrationRequest>.Update
            .Set(x => x.PendingPasswordHash, passwordHasher.Hash(request.Password))
            .Set(x => x.Status, "PENDING_TERMS_ACCEPTANCE")
            .Set(x => x.UpdatedAtUtc, DateTime.UtcNow);
        await context.RegistrationRequests.UpdateOneAsync(x => x.Id == registration.Id, update, cancellationToken: cancellationToken);

        return Ok(new { nextStep = "TERMS_ACCEPTANCE" });
    }

    [HttpPost("register/accept-terms")]
    public async Task<ActionResult<CompleteRegistrationResponse>> AcceptTerms(
        [FromBody] AcceptRegistrationTermsRequest request,
        CancellationToken cancellationToken)
    {
        var registration = await ValidateActivationSessionAsync(request.RegistrationId, request.ActivationToken, cancellationToken);
        if (registration is null)
        {
            return Unauthorized("Activation session is invalid.");
        }

        if (registration.Status != "PENDING_TERMS_ACCEPTANCE" || string.IsNullOrWhiteSpace(registration.PendingPasswordHash))
        {
            return BadRequest("Registration is not waiting for terms acceptance.");
        }

        string prefix;
        do
        {
            prefix = prefixService.Create(registration.FullName);
        }
        while (await context.Accounts.Find(x => x.Prefix == prefix).AnyAsync(cancellationToken));

        var now = DateTime.UtcNow;
        var account = new Account
        {
            Prefix = prefix,
            DisplayName = registration.FullName,
            CountryCode = registration.CountryCode,
            DocumentType = registration.DocumentType,
            DocumentNumber = registration.DocumentNumber,
            ContactEmail = registration.Email,
            ContactPhone = registration.PhoneNumber
        };

        await context.Accounts.InsertOneAsync(account, cancellationToken: cancellationToken);

        var tenantAdmin = new UserAccount
        {
            AccountId = account.Id,
            TenantPrefix = account.Prefix,
            FullName = registration.FullName,
            Email = registration.Email,
            PreferredCulture = registration.PreferredCulture,
            PreferredRegionCode = registration.CountryCode,
            PasswordHash = registration.PendingPasswordHash,
            Role = UserRole.TenantAdmin
        };

        var agreement = new TermAgreement
        {
            AccountId = account.Id,
            TenantPrefix = account.Prefix,
            LegalTermVersion = request.TermVersion.Trim(),
            AcceptedByName = registration.FullName,
            AcceptedByEmail = registration.Email
        };

        await context.Users.InsertOneAsync(tenantAdmin, cancellationToken: cancellationToken);
        await context.TermAgreements.InsertOneAsync(agreement, cancellationToken: cancellationToken);

        var basicPlan = await context.Plans.Find(x => x.Name == "Basic").FirstOrDefaultAsync(cancellationToken);
        if (basicPlan is null)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "Basic plan was not configured.");
        }

        var trialSubscription = new AccountPlanSubscription
        {
            AccountId = account.Id,
            TenantPrefix = account.Prefix,
            PlanId = basicPlan.Id,
            PlanName = basicPlan.Name,
            ContractedAtUtc = now,
            ValidUntilUtc = now.AddDays(30),
            ContractedByUserId = tenantAdmin.Id,
            ContractedByUserEmail = tenantAdmin.Email,
            IsTrial = true,
            IsActive = true
        };
        await context.AccountPlanSubscriptions.InsertOneAsync(trialSubscription, cancellationToken: cancellationToken);

        var registrationUpdate = Builders<RegistrationRequest>.Update
            .Set(x => x.Status, "ACTIVE_TRIAL")
            .Set(x => x.AccountId, account.Id)
            .Set(x => x.ActivationTokenHash, null)
            .Set(x => x.ActivationTokenExpiresAtUtc, null)
            .Set(x => x.PendingPasswordHash, null)
            .Set(x => x.UpdatedAtUtc, DateTime.UtcNow);
        await context.RegistrationRequests.UpdateOneAsync(x => x.Id == registration.Id, registrationUpdate, cancellationToken: cancellationToken);

        var tenantRoot = Path.Combine(environment.ContentRootPath, "runtime", "tenants", account.Prefix);
        Directory.CreateDirectory(tenantRoot);

        try
        {
            await emailSender.SendRegistrationCompletedAsync(
                registration.FullName,
                registration.Email,
                registration.PreferredCulture,
                trialSubscription.ValidUntilUtc,
                cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to send account activation confirmation e-mail to {Email}", registration.Email);
            return StatusCode(StatusCodes.Status500InternalServerError, "Account was activated but confirmation e-mail could not be sent.");
        }

        var login = tokenService.Create(tenantAdmin);
        return Ok(new CompleteRegistrationResponse
        {
            AccessToken = login.AccessToken,
            ExpiresAtUtc = login.ExpiresAtUtc,
            Role = login.Role,
            TenantId = login.TenantId,
            TenantPrefix = login.TenantPrefix,
            PreferredCulture = login.PreferredCulture,
            PreferredRegionCode = login.PreferredRegionCode,
            Status = "ACTIVE_TRIAL",
            TrialStartUtc = trialSubscription.ContractedAtUtc,
            TrialEndUtc = trialSubscription.ValidUntilUtc,
            RedirectTo = "/dashboard/home"
        });
    }

    private async Task<RegistrationRequest?> ValidateActivationSessionAsync(string registrationId, string activationToken, CancellationToken cancellationToken)
    {
        var normalizedRegistrationId = registrationId.Trim();
        var normalizedToken = activationToken.Trim();
        if (string.IsNullOrWhiteSpace(normalizedRegistrationId) || string.IsNullOrWhiteSpace(normalizedToken))
        {
            return null;
        }

        var registration = await context.RegistrationRequests.Find(x => x.Id == normalizedRegistrationId).FirstOrDefaultAsync(cancellationToken);
        if (registration is null || string.IsNullOrWhiteSpace(registration.ActivationTokenHash) || registration.ActivationTokenExpiresAtUtc is null)
        {
            return null;
        }

        if (DateTime.UtcNow > registration.ActivationTokenExpiresAtUtc.Value)
        {
            return null;
        }

        return passwordHasher.Verify(normalizedToken, registration.ActivationTokenHash) ? registration : null;
    }

    private (EmailVerificationCode Entry, string PlainCode) GenerateVerificationCodeEntry(string registrationId, string email)
    {
        var now = DateTime.UtcNow;
        var plainCode = RandomNumberGenerator.GetInt32(100_000, 1_000_000).ToString();
        var code = new EmailVerificationCode
        {
            RegistrationId = registrationId,
            Email = email,
            CodeHash = passwordHasher.Hash(plainCode),
            ExpiresAtUtc = now.AddMinutes(15)
        };

        return (code, plainCode);
    }

    private static bool IsValidDocument(string countryCode, string documentType, string documentNumber)
    {
        var rules = GetCountryDocumentRules(countryCode);
        if (!rules.TryGetValue(documentType, out var rule))
        {
            return false;
        }

        if (documentNumber.Length < rule.MinLength || documentNumber.Length > rule.MaxLength)
        {
            return false;
        }

        return rule.OnlyDigits ? documentNumber.All(char.IsDigit) : documentNumber.All(char.IsLetterOrDigit);
    }

    private static IReadOnlyDictionary<string, DocumentRule> GetCountryDocumentRules(string countryCode)
    {
        return countryCode switch
        {
            "BR" => new Dictionary<string, DocumentRule> { ["CPF"] = new(11, 11, true), ["CNPJ"] = new(14, 14, true) },
            "US" => new Dictionary<string, DocumentRule> { ["SSN"] = new(9, 9, true), ["EIN"] = new(9, 9, true) },
            "AR" => new Dictionary<string, DocumentRule> { ["DNI"] = new(8, 8, true), ["CUIT"] = new(11, 11, true) },
            "MX" => new Dictionary<string, DocumentRule> { ["CURP"] = new(18, 18, false), ["RFC"] = new(12, 13, false) },
            "CL" => new Dictionary<string, DocumentRule> { ["RUT"] = new(8, 9, false) },
            "CO" => new Dictionary<string, DocumentRule> { ["NIT"] = new(9, 10, true) },
            "PE" => new Dictionary<string, DocumentRule> { ["DNI"] = new(8, 8, true), ["RUC"] = new(11, 11, true) },
            "CA" => new Dictionary<string, DocumentRule> { ["SIN"] = new(9, 9, true) },
            "ES" => new Dictionary<string, DocumentRule> { ["DNI"] = new(9, 9, false), ["NIE"] = new(9, 9, false) },
            "PT" => new Dictionary<string, DocumentRule> { ["NIF"] = new(9, 9, true) },
            "IT" => new Dictionary<string, DocumentRule> { ["CF"] = new(16, 16, false) },
            "FR" => new Dictionary<string, DocumentRule> { ["NIR"] = new(13, 15, true) },
            "DE" => new Dictionary<string, DocumentRule> { ["STEUERID"] = new(11, 11, true) },
            "GB" => new Dictionary<string, DocumentRule> { ["NINO"] = new(9, 9, false) },
            "IN" => new Dictionary<string, DocumentRule> { ["AADHAAR"] = new(12, 12, true), ["PAN"] = new(10, 10, false) },
            "JP" => new Dictionary<string, DocumentRule> { ["MYNUMBER"] = new(12, 12, true) },
            "CN" => new Dictionary<string, DocumentRule> { ["NID"] = new(18, 18, false) },
            "AU" => new Dictionary<string, DocumentRule> { ["TFN"] = new(8, 9, true) },
            "NZ" => new Dictionary<string, DocumentRule> { ["IRD"] = new(8, 9, true) },
            "ZA" => new Dictionary<string, DocumentRule> { ["ID"] = new(13, 13, true) },
            "NG" => new Dictionary<string, DocumentRule> { ["NIN"] = new(11, 11, true) },
            _ => new Dictionary<string, DocumentRule> { ["NID"] = new(6, 20, false) }
        };
    }

    private static string NormalizeCountryCode(string? countryCode)
    {
        var normalized = (countryCode ?? "BR").Trim().ToUpperInvariant();
        if (normalized.Length == 2 && normalized.All(char.IsLetter))
        {
            return normalized;
        }

        return "BR";
    }

    private static string NormalizeDocumentNumber(string value)
    {
        return new string(value.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
    }

    private static string MaskEmail(string email)
    {
        var parts = email.Split('@');
        if (parts.Length != 2 || parts[0].Length == 0)
        {
            return "***";
        }

        var local = parts[0];
        var visible = local.Length == 1 ? local : local.Substring(0, 1);
        return $"{visible}***@{parts[1]}";
    }

    private static string BuildActivationLink(string activationUrlBase, string registrationId)
    {
        var separator = activationUrlBase.Contains('?') ? "&" : "?";
        return $"{activationUrlBase}{separator}registrationId={Uri.EscapeDataString(registrationId)}";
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

    [HttpGet("terms/pdf")]
    public IActionResult GetTermsPdf([FromQuery] string? culture = "en")
    {
        var normalized = NormalizeCulture(culture);
        var fileName = normalized switch
        {
            "pt-BR" => "terms.pt-BR.pdf",
            "es" => "terms.es.pdf",
            _ => "terms.en.pdf"
        };

        var path = Path.Combine(environment.ContentRootPath, "Assets", "Terms", fileName);
        if (!System.IO.File.Exists(path))
        {
            return NotFound("Terms PDF not found.");
        }

        Response.Headers.ContentDisposition = $"inline; filename=\"{BuildTermsDisplayFileName(normalized)}\"";
        return PhysicalFile(path, "application/pdf");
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

    private sealed record DocumentRule(int MinLength, int MaxLength, bool OnlyDigits);

    [HttpGet("segments")]
    public async Task<ActionResult<IReadOnlyList<OnboardingSegmentResponse>>> GetSegments(CancellationToken cancellationToken)
    {
        var segments = await context.Segments
            .Find(x => x.IsActive)
            .SortBy(x => x.Name)
            .Project(x => new OnboardingSegmentResponse(x.Code, x.Name, x.Description, x.IsDefault))
            .ToListAsync(cancellationToken);

        return Ok(segments);
    }

    [Authorize]
    [HttpPost("segments/apply")]
    public async Task<ActionResult> ApplySegment([FromBody] ApplyOnboardingSegmentRequest request, CancellationToken cancellationToken)
    {
        var tenantId = User.GetTenantId();
        if (string.IsNullOrWhiteSpace(tenantId))
        {
            return Unauthorized();
        }

        var segmentId = (request.SegmentId ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(segmentId))
        {
            return BadRequest("segment_id_required");
        }

        var segment = await context.Segments.Find(x => x.Code == segmentId && x.IsActive).FirstOrDefaultAsync(cancellationToken);
        if (segment is null)
        {
            return BadRequest("invalid_segment");
        }

        var account = await context.Accounts.Find(x => x.Id == tenantId).FirstOrDefaultAsync(cancellationToken);
        if (account is null)
        {
            return NotFound("account_not_found");
        }

        var templateCatalog = BuildProvisioningTemplateCatalog();
        var enabledCatalogTemplates = templateCatalog
            .Where(x => segment.EnabledFeatures.Contains(x.FeatureKey, StringComparer.OrdinalIgnoreCase))
            .ToList();

        var existingTemplates = await context.AccountProvisioningTemplates
            .Find(x => x.AccountId == account.Id && x.SegmentCode == segment.Code)
            .Project(x => x.FeatureKey)
            .ToListAsync(cancellationToken);

        var missingTemplates = enabledCatalogTemplates
            .Where(x => !existingTemplates.Contains(x.FeatureKey, StringComparer.OrdinalIgnoreCase))
            .Select(x => new AccountProvisioningTemplate
            {
                AccountId = account.Id,
                TenantPrefix = account.Prefix,
                SegmentCode = segment.Code,
                FeatureKey = x.FeatureKey,
                ModuleKey = x.ModuleKey,
                TemplateName = x.TemplateName,
                TemplatePayloadJson = JsonSerializer.Serialize(x.Payload)
            })
            .ToList();

        if (missingTemplates.Count > 0)
        {
            await context.AccountProvisioningTemplates.InsertManyAsync(missingTemplates, cancellationToken: cancellationToken);
        }

        // Idempotent segment provisioning state update.
        var nowUtc = DateTime.UtcNow;
        var update = Builders<Account>.Update
            .Set(x => x.SegmentCode, segment.Code)
            .Set(x => x.SegmentMatrixVersion, segment.MatrixVersion)
            .Set(x => x.SegmentProvisioningStatus, "PROVISIONED")
            .Set(x => x.SegmentProvisionedAtUtc, nowUtc);
        await context.Accounts.UpdateOneAsync(x => x.Id == tenantId, update, cancellationToken: cancellationToken);

        return Ok(new
        {
            applied = true,
            segmentId = segment.Code,
            matrixVersion = segment.MatrixVersion,
            enabledFeatures = segment.EnabledFeatures,
            provisioningStatus = "PROVISIONED",
            provisionedAtUtc = nowUtc,
            provisionedTemplates = enabledCatalogTemplates.Count,
            insertedTemplates = missingTemplates.Count
        });
    }

    private static List<ProvisioningTemplateSeed> BuildProvisioningTemplateCatalog()
    {
        return new List<ProvisioningTemplateSeed>
        {
            new ProvisioningTemplateSeed("crm.proposals", "crm", "Modelo inicial de proposta", new { currency = "BRL", validityDays = 15, defaultTerms = "Entrega em ate 15 dias." }),
            new ProvisioningTemplateSeed("crm.contracts", "crm", "Modelo inicial de contrato", new { renewalDays = 30, signaturesRequired = 1 }),
            new ProvisioningTemplateSeed("erp.finance", "erp_finance", "Categorias financeiras padrao", new { categories = new[] { "Receita", "Despesa", "Impostos", "Folha" } }),
            new ProvisioningTemplateSeed("erp.operations", "erp_operations", "Config inicial operacional", new { stockMethod = "FIFO", enablePurchasing = true, enableOrders = true }),
            new ProvisioningTemplateSeed("data.import_export", "operations", "Layout de importacao padrao", new { contactsCsv = true, productsCsv = true }),
            new ProvisioningTemplateSeed("integrations.google", "integrations", "Conector Google recomendado", new { provider = "google", syncCalendar = true }),
            new ProvisioningTemplateSeed("integrations.webhooks", "integrations", "Webhook de eventos padrao", new { webhookEvent = "order.created", destination = "https://example.com/webhook" }),
            new ProvisioningTemplateSeed("integrations.public_api_keys", "integrations", "API Key publica inicial", new { scope = "read:dashboard" }),
            new ProvisioningTemplateSeed("ai.account_agents", "ai", "Agente comercial inicial", new { tone = "consultivo", goal = "qualificacao de oportunidades" }),
            new ProvisioningTemplateSeed("ai.enterprise_context", "ai", "Contexto corporativo inicial", new { includePolicies = true, includeCompliance = true }),
        };
    }

    private sealed record ProvisioningTemplateSeed(
        string FeatureKey,
        string ModuleKey,
        string TemplateName,
        object Payload);
}
