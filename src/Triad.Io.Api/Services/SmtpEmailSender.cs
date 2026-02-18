using System.Net;
using System.Net.Mail;
using Triad.Io.Api.Options;
using Microsoft.Extensions.Options;

namespace Triad.Io.Api.Services;

public sealed class SmtpEmailSender(IOptions<SmtpOptions> options, IWebHostEnvironment environment) : IEmailSender
{
    private readonly SmtpOptions _smtp = options.Value;
    private readonly string _contentRootPath = environment.ContentRootPath;

    public async Task SendWelcomeActivationAsync(
        string toName,
        string toEmail,
        string activationLink,
        string code,
        string culture,
        CancellationToken cancellationToken)
    {
        using var client = CreateClient();
        var fromAddress = ResolveFromAddress();
        var recipientAddress = ResolveRecipientAddress(toEmail);
        var content = GetLocalizedActivationContent(culture);

        using var message = new MailMessage
        {
            From = fromAddress,
            Subject = content.Subject,
            Body = BuildActivationBody(toName, activationLink, code, content),
            IsBodyHtml = true
        };

        message.To.Add(new MailAddress(recipientAddress, toName));
        cancellationToken.ThrowIfCancellationRequested();
        await client.SendMailAsync(message, cancellationToken);
    }

    public async Task SendRegistrationCompletedAsync(
        string toName,
        string toEmail,
        string culture,
        DateTime trialEndUtc,
        CancellationToken cancellationToken)
    {
        using var client = CreateClient();
        var fromAddress = ResolveFromAddress();
        var recipientAddress = ResolveRecipientAddress(toEmail);
        var content = GetLocalizedCompletedContent(culture, trialEndUtc);
        var termsPdfPath = ResolveTermsPdfPath(culture);

        using var message = new MailMessage
        {
            From = fromAddress,
            Subject = content.Subject,
            Body = BuildCompletedBody(toName, content),
            IsBodyHtml = true
        };

        message.To.Add(new MailAddress(recipientAddress, toName));
        message.Attachments.Add(new Attachment(termsPdfPath)
        {
            Name = BuildTermsDisplayFileName(culture)
        });

        cancellationToken.ThrowIfCancellationRequested();
        await client.SendMailAsync(message, cancellationToken);
    }

    public async Task SendPasswordResetAsync(
        string toName,
        string toEmail,
        string resetLink,
        string code,
        string culture,
        CancellationToken cancellationToken)
    {
        using var client = CreateClient();
        var fromAddress = ResolveFromAddress();
        var recipientAddress = ResolveRecipientAddress(toEmail);
        var content = GetLocalizedPasswordResetContent(culture);

        using var message = new MailMessage
        {
            From = fromAddress,
            Subject = content.Subject,
            Body = BuildPasswordResetBody(toName, resetLink, code, content),
            IsBodyHtml = true
        };

        message.To.Add(new MailAddress(recipientAddress, toName));
        cancellationToken.ThrowIfCancellationRequested();
        await client.SendMailAsync(message, cancellationToken);
    }

    private SmtpClient CreateClient()
    {
        return new SmtpClient(_smtp.Host, _smtp.Port)
        {
            EnableSsl = _smtp.EnableSsl,
            Credentials = new NetworkCredential(_smtp.Username, _smtp.Password)
        };
    }

    private static string BuildActivationBody(string toName, string activationLink, string code, ActivationEmailContent content)
    {
        return $"""
                <p>{WebUtility.HtmlEncode(content.Greeting)} {WebUtility.HtmlEncode(toName)},</p>
                <p>{WebUtility.HtmlEncode(content.Completed)}</p>
                <p>{WebUtility.HtmlEncode(content.CodeLabel)}: <strong>{WebUtility.HtmlEncode(code)}</strong></p>
                <p>{WebUtility.HtmlEncode(content.ClickButton)}</p>
                <p>
                  <a href="{WebUtility.HtmlEncode(activationLink)}"
                     style="display:inline-block;padding:10px 16px;background:#0d6efd;color:#ffffff;text-decoration:none;border-radius:6px;font-weight:600;">
                    {WebUtility.HtmlEncode(content.ButtonText)}
                  </a>
                </p>
                <p>{WebUtility.HtmlEncode(content.Expiration)}</p>
                """;
    }

    private static string BuildCompletedBody(string toName, CompletedEmailContent content)
    {
        return $"""
                <p>{WebUtility.HtmlEncode(content.Greeting)} {WebUtility.HtmlEncode(toName)},</p>
                <p>{WebUtility.HtmlEncode(content.AccountActive)}</p>
                <p>{WebUtility.HtmlEncode(content.TrialInfo)}</p>
                <p>{WebUtility.HtmlEncode(content.PlanInfo)}</p>
                <p>{WebUtility.HtmlEncode(content.ExpirationInfo)}</p>
                <p>{WebUtility.HtmlEncode(content.AttachmentInfo)}</p>
                """;
    }

    private static string BuildPasswordResetBody(string toName, string resetLink, string code, PasswordResetEmailContent content)
    {
        return $"""
                <p>{WebUtility.HtmlEncode(content.Greeting)} {WebUtility.HtmlEncode(toName)},</p>
                <p>{WebUtility.HtmlEncode(content.Instructions)}</p>
                <p>{WebUtility.HtmlEncode(content.CodeLabel)}: <strong>{WebUtility.HtmlEncode(code)}</strong></p>
                <p>
                  <a href="{WebUtility.HtmlEncode(resetLink)}"
                     style="display:inline-block;padding:10px 16px;background:#0d6efd;color:#ffffff;text-decoration:none;border-radius:6px;font-weight:600;">
                    {WebUtility.HtmlEncode(content.ButtonText)}
                  </a>
                </p>
                <p>{WebUtility.HtmlEncode(content.Expiration)}</p>
                """;
    }

    private string ResolveTermsPdfPath(string culture)
    {
        var normalized = NormalizeCulture(culture);
        var filename = normalized switch
        {
            "pt-BR" => "terms.pt-BR.pdf",
            "es" => "terms.es.pdf",
            _ => "terms.en.pdf"
        };

        var path = Path.Combine(_contentRootPath, "Assets", "Terms", filename);
        if (!System.IO.File.Exists(path))
        {
            throw new FileNotFoundException("Terms PDF not found.", path);
        }

        return path;
    }

    private static ActivationEmailContent GetLocalizedActivationContent(string culture)
    {
        var normalized = NormalizeCulture(culture);

        return normalized switch
        {
            "pt-BR" => new ActivationEmailContent(
                "Triad.Io - Ative sua conta",
                "Ola",
                "Seu cadastro foi finalizado com sucesso.",
                "Use este codigo de ativacao",
                "Abra a pagina de ativacao clicando no botao abaixo",
                "Ativar conta",
                "Este codigo expira em 15 minutos e pode ser usado apenas uma vez."),
            "es" => new ActivationEmailContent(
                "Triad.Io - Activa tu cuenta",
                "Hola",
                "Tu registro se completo correctamente.",
                "Usa este codigo de activacion",
                "Abre la pagina de activacion haciendo clic en el boton abajo",
                "Activar cuenta",
                "Este codigo expira en 15 minutos y solo puede usarse una vez."),
            _ => new ActivationEmailContent(
                "Triad.Io - Activate your account",
                "Hello",
                "Your registration was completed successfully.",
                "Use this activation code",
                "Open the activation page by clicking the button below",
                "Activate account",
                "This code expires in 15 minutes and can be used only once.")
        };
    }

    private static CompletedEmailContent GetLocalizedCompletedContent(string culture, DateTime trialEndUtc)
    {
        var normalized = NormalizeCulture(culture);
        var expirationDate = normalized switch
        {
            "pt-BR" => trialEndUtc.ToString("dd/MM/yyyy"),
            "es" => trialEndUtc.ToString("dd/MM/yyyy"),
            _ => trialEndUtc.ToString("yyyy-MM-dd")
        };

        return normalized switch
        {
            "pt-BR" => new CompletedEmailContent(
                "Triad.Io - Conta ativa",
                "Ola",
                "Sua conta esta ativa com sucesso.",
                "Seu periodo de avaliacao esta em andamento.",
                "Plano atual: Basico.",
                $"Tempo de uso gratuito: 30 dias. Expira em: {expirationDate}.",
                "O termo de uso em PDF esta anexado a este e-mail."),
            "es" => new CompletedEmailContent(
                "Triad.Io - Cuenta activa",
                "Hola",
                "Tu cuenta esta activa correctamente.",
                "Tu periodo de prueba esta en curso.",
                "Plan actual: Basico.",
                $"Tiempo de uso gratuito: 30 dias. Vence el: {expirationDate}.",
                "El PDF de terminos de uso esta adjunto a este correo."),
            _ => new CompletedEmailContent(
                "Triad.Io - Account active",
                "Hello",
                "Your account is now active.",
                "Your trial period is currently active.",
                "Current plan: Basic.",
                $"Free usage period: 30 days. Expires on: {expirationDate}.",
                "The terms of use PDF is attached to this e-mail.")
        };
    }

    private static PasswordResetEmailContent GetLocalizedPasswordResetContent(string culture)
    {
        var normalized = NormalizeCulture(culture);
        return normalized switch
        {
            "pt-BR" => new PasswordResetEmailContent(
                "Triad.Io - Recuperação de senha",
                "Olá",
                "Recebemos uma solicitação para redefinir sua senha.",
                "Use este código de validação",
                "Validar código e criar nova senha",
                "Este código expira em 15 minutos e pode ser usado apenas uma vez."),
            "es" => new PasswordResetEmailContent(
                "Triad.Io - Recuperación de contraseña",
                "Hola",
                "Recibimos una solicitud para restablecer tu contraseña.",
                "Usa este código de validación",
                "Validar código y crear nueva contraseña",
                "Este código vence en 15 minutos y solo puede usarse una vez."),
            _ => new PasswordResetEmailContent(
                "Triad.Io - Password recovery",
                "Hello",
                "We received a request to reset your password.",
                "Use this validation code",
                "Validate code and create new password",
                "This code expires in 15 minutes and can be used only once.")
        };
    }

    private static string BuildTermsDisplayFileName(string culture)
    {
        var normalized = NormalizeCulture(culture);
        var planName = normalized switch
        {
            "pt-BR" => "Basico",
            "es" => "Basico",
            _ => "Basic"
        };

        return $"Triad IO - {planName} Termo de Uso {normalized}.pdf";
    }

    private MailAddress ResolveFromAddress()
    {
        var fromEmail = Normalize(_smtp.FromEmail);
        var username = Normalize(_smtp.Username);

        if (!IsValidEmail(fromEmail))
        {
            fromEmail = username;
        }

        if (!IsValidEmail(fromEmail))
        {
            throw new InvalidOperationException("SMTP sender e-mail is invalid. Set Smtp:FromEmail or Smtp:Username with a valid e-mail.");
        }

        return new MailAddress(fromEmail, _smtp.FromName);
    }

    private static string ResolveRecipientAddress(string toEmail)
    {
        var normalized = Normalize(toEmail);
        if (!IsValidEmail(normalized))
        {
            throw new InvalidOperationException("Recipient e-mail is invalid.");
        }

        return normalized;
    }

    private static string Normalize(string? value)
    {
        var normalized = value?.Trim() ?? string.Empty;
        return normalized.Contains("SET_IN_SECRET", StringComparison.OrdinalIgnoreCase) ? string.Empty : normalized;
    }

    private static bool IsValidEmail(string value)
    {
        return MailAddress.TryCreate(value, out _);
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

    private sealed record ActivationEmailContent(
        string Subject,
        string Greeting,
        string Completed,
        string CodeLabel,
        string ClickButton,
        string ButtonText,
        string Expiration);

    private sealed record CompletedEmailContent(
        string Subject,
        string Greeting,
        string AccountActive,
        string TrialInfo,
        string PlanInfo,
        string ExpirationInfo,
        string AttachmentInfo);

    private sealed record PasswordResetEmailContent(
        string Subject,
        string Greeting,
        string Instructions,
        string CodeLabel,
        string ButtonText,
        string Expiration);
}
