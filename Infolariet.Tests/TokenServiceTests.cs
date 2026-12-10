using Infolariet.API.Auth;
using Infolariet.Domain.Entity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Infolariet.Tests;

// Tester at JWT-token'et har de rigtige oplysninger og kun virker med den rigtige nøgle.
public class TokenServiceTests
{
    private static readonly JwtSettings Settings = new()
    {
        Issuer = "Infolariet.API",
        Audience = "Infolariet.Client",
        Key = "en-test-noegle-som-er-mindst-32-tegn-lang!",
        ExpiresHours = 8,
    };

    private readonly TokenService _tokenService = new(Options.Create(Settings));

    private static TokenValidationParameters ValidationWithKey(string key) => new()
    {
        ValidIssuer = Settings.Issuer,
        ValidAudience = Settings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
    };

    [Fact]
    public void CreateToken_ContainsAdminIDNameAndRole()
    {
        Admin admin = Admin.Create("admin", "hash");

        var (token, _) = _tokenService.CreateToken(admin);
        JsonWebToken jwt = new JsonWebTokenHandler().ReadJsonWebToken(token);

        Assert.Equal(admin.ID.ToString(), jwt.Subject);
        Assert.Equal("admin", jwt.GetClaim(JwtRegisteredClaimNames.UniqueName).Value);
        Assert.Contains(jwt.Claims, c => c.Type.EndsWith("role") && c.Value == "Admin");
        Assert.Equal("Infolariet.API", jwt.Issuer);
        Assert.Contains("Infolariet.Client", jwt.Audiences);
    }

    [Fact]
    public void CreateToken_ExpiresAfterConfiguredHours()
    {
        var (_, expiresAtUtc) = _tokenService.CreateToken(Admin.Create("admin", "hash"));

        TimeSpan timeLeft = expiresAtUtc - DateTime.UtcNow;
        Assert.InRange(timeLeft.TotalHours, 7.9, 8.0);
    }

    [Fact]
    public async Task Token_IsValid_WithTheRightKey()
    {
        var (token, _) = _tokenService.CreateToken(Admin.Create("admin", "hash"));

        TokenValidationResult result = await new JsonWebTokenHandler()
            .ValidateTokenAsync(token, ValidationWithKey(Settings.Key));

        Assert.True(result.IsValid);
        Assert.Contains(result.ClaimsIdentity.Claims, c => c.Type.EndsWith("role") && c.Value == "Admin");
    }

    [Fact]
    public async Task Token_IsRejected_WithAWrongKey()
    {
        var (token, _) = _tokenService.CreateToken(Admin.Create("admin", "hash"));

        TokenValidationResult result = await new JsonWebTokenHandler()
            .ValidateTokenAsync(token, ValidationWithKey("en-helt-anden-noegle-som-ogsaa-er-32-tegn!"));

        Assert.False(result.IsValid);
    }
}
