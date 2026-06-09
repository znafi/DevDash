namespace CodeTracker.Infrastructure.Security;

public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "CodeTracker";
    public string Audience { get; set; } = "CodeTracker.Client";

    /// <summary>Symmetric signing key. Must be at least 32 chars in production.</summary>
    public string Secret { get; set; } = string.Empty;

    public int AccessTokenMinutes { get; set; } = 60 * 8;
}
