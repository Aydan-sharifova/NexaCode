namespace Coding.Infrastructure.Authentication;

public sealed class EmailProviderSettings
{
    public const string SectionName = "Email";

    /// <summary>Disabled, Brevo, Resend, or Smtp.</summary>
    public string Provider { get; set; } = "Disabled";
}
