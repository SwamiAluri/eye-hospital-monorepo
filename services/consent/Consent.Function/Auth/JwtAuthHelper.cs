using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Consent.Function.Auth
{
    public static class JwtAuthHelper
    {
        public static ClaimsPrincipal? ValidateToken(string token, IConfiguration config)
        {
            var secret = config["JWT:Secret"] ?? "dev_secret_replace_in_prod_please";
            var issuer = config["JWT:Issuer"] ?? "https://auth.local";
            var audience = config["JWT:Audience"] ?? "eye-hospital-api";
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var tokenHandler = new JwtSecurityTokenHandler();
            try
            {
                var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidIssuer = issuer,
                    ValidAudience = audience,
                    IssuerSigningKey = key,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(5)
                }, out _);
                return principal;
            }
            catch
            {
                return null;
            }
        }

        public static string? GetUserId(ClaimsPrincipal principal)
        {
            return principal?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        }

        public static string? GetRole(ClaimsPrincipal principal)
        {
            return principal?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
        }
    }
}
