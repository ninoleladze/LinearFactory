namespace LinearFactory.Infrastructure.Identity;

public class EmailSettings
{
    public string SmtpServer { get; set; } = string.Empty;
    public int SmtpPort { get; set; }
    public bool UseSsl { get; set; }
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    /// <summary>SMTP login; falls back to SenderEmail (Gmail). Brevo and similar relays use a separate login.</summary>
    public string? Username { get; set; }
}
