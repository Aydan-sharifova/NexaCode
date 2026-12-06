using System.Net.Http.Json;
using Coding.Exceptions;
using Coding.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Coding.Infrastructure.Authentication;

/// <summary>
/// Sends transactional mail through Brevo's HTTPS API. This avoids depending on
/// outbound SMTP ports, which can be restricted by cloud hosting providers.
/// </summary>
public sealed class BrevoEmailSender(
    HttpClient client,
    IOptions<BrevoSettings> options,
    ILogger<BrevoEmailSender> logger) : IEmailSender
{
    public Task SendEmailVerificationAsync(string email, string token, CancellationToken ct)
    {
        var link = BuildClientLink("verify-email", email, token);
        return SendAsync(email, "Confirm your email address", AccountEmailTemplates.Verification(link), ct);
    }

    public Task SendPasswordResetAsync(string email, string token, CancellationToken ct)
    {
        var link = BuildClientLink("reset-password", email, token);
        return SendAsync(email, "Reset your Coding password", AccountEmailTemplates.PasswordReset(link), ct);
    }

    public async Task SendAsync(string to, string subject, string htmlBody, CancellationToken ct = default)
    {
        var settings = options.Value;
        using var request = new HttpRequestMessage(HttpMethod.Post, "smtp/email")
        {
            Content = JsonContent.Create(new
            {
                sender = new { email = settings.FromEmail, name = settings.FromName },
                to = new[] { new { email = to } },
                subject,
                htmlContent = htmlBody
            })
        };
        request.Headers.TryAddWithoutValidation("api-key", settings.ApiKey);

        try
        {
            using var response = await client.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogError("Brevo rejected email delivery with status {StatusCode}.", (int)response.StatusCode);
                throw new EmailDeliveryException(
                    "The configured email provider could not deliver the email.",
                    new HttpRequestException($"Brevo returned HTTP {(int)response.StatusCode}."));
            }

            logger.LogInformation("Email was accepted by Brevo.");
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (EmailDeliveryException)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Brevo email delivery failed.");
            throw new EmailDeliveryException("The configured email provider could not deliver the email.", exception);
        }
    }

    private string BuildClientLink(string action, string email, string token) =>
        $"{options.Value.ClientBaseUrl.TrimEnd('/')}?accountAction={Uri.EscapeDataString(action)}&email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(token)}";
}
