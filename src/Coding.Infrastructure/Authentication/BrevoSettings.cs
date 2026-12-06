namespace Coding.Infrastructure.Authentication;

public sealed class BrevoSettings
{
    public const string SectionName = "Brevo";

    public string ApiKey { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = "NexaCode";
    public string ClientBaseUrl { get; set; } = "http://localhost:5173";
}
