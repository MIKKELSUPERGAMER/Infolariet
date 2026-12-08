namespace Infolariet.API.Auth
{
    // JWT (se bugs.md B6): læses fra "Jwt" i appsettings.json
    public class JwtSettings
    {
        public string Issuer { get; set; } = "Infolariet.API";
        public string Audience { get; set; } = "Infolariet.Client";
        public string Key { get; set; } = string.Empty;   // mindst 32 tegn (256 bit) til HMAC-SHA256
        public int ExpiresHours { get; set; } = 8;        // en arbejdsdag
    }
}
