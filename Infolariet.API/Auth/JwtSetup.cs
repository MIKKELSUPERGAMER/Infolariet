using Infolariet.Domain.Entity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Infolariet.API.Auth
{
    // JWT (se bugs.md B6): al opsætning af login samlet ét sted, så Program.cs kun skal kalde AddJwtAuth(...)
    public static class JwtSetup
    {
        public static IServiceCollection AddJwtAuth(this IServiceCollection services, IConfiguration configuration)
        {
            IConfigurationSection section = configuration.GetSection("Jwt");
            JwtSettings settings = section.Get<JwtSettings>() ?? new JwtSettings();

            if (settings.Key.Length < 32)
                throw new InvalidOperationException("Jwt:Key mangler eller er for kort (mindst 32 tegn) i appsettings.json");

            services.Configure<JwtSettings>(section);
            services.AddSingleton<TokenService>();
            services.AddSingleton<IPasswordHasher<Admin>, PasswordHasher<Admin>>();

            services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = settings.Issuer,
                        ValidateAudience = true,
                        ValidAudience = settings.Audience,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key)),
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromMinutes(1),
                    };
                });

            services.AddAuthorization();
            return services;
        }
    }
}
