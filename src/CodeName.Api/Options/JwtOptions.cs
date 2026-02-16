namespace CodeName.Api.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "CodeName";
    public string Audience { get; set; } = "CodeNameClients";
    public string SigningKey { get; set; } = "CHANGE_ME_TO_A_LONG_RANDOM_SECRET_KEY_2026";
    public int ExpirationMinutes { get; set; } = 60;
}
