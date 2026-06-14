namespace HU_M6.Infrastructure.Security;

public class JwtOptions
{
    public string Issuer { get; set; } = "HU_M6";
    public string Audience { get; set; } = "HU_M6";
    public string Key { get; set; } = "change-this-key-before-production-change-this-key";
    public int ExpirationMinutes { get; set; } = 60;
}
