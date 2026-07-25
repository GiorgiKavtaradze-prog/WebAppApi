namespace WebAppApi.Application.Options;

public sealed class JwtSettings
{
    public const string SectionName = "JWT";

    public required string Issuer { get; set; }

    public required string Audience { get; set; }

    public required string Key { get; set; }

    public int ExpiresInMinutes { get; set; } = 30;
}
