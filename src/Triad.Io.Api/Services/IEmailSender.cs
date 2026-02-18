namespace Triad.Io.Api.Services;

public interface IEmailSender
{
    Task SendWelcomeActivationAsync(string toName, string toEmail, string activationLink, string code, string culture, CancellationToken cancellationToken);
    Task SendRegistrationCompletedAsync(string toName, string toEmail, string culture, DateTime trialEndUtc, CancellationToken cancellationToken);
    Task SendPasswordResetAsync(string toName, string toEmail, string resetLink, string code, string culture, CancellationToken cancellationToken);
}
