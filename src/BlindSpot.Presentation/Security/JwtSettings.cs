namespace BlindSpot.Presentation.Security;

public sealed class JwtSettings
{
    public string Issuer { get; set; } = "BlindSpot";

    public string Audience { get; set; } = "BlindSpot.Client";

    public string SigningKey { get; set; } = string.Empty;

    public int ExpirationMinutes { get; set; } = 60;
}
