using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PlanIn.Entities.Entity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace PlanIn.Core.Helpers
{
    public static class JwtHelper
    {
        private static IHttpContextAccessor _httpContextAccessor;
        private static IConfiguration _configuration;

        public static void Init(IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
        }

        public static IEnumerable<Claim> ValidateAndReadClaims(string token, string secret, string issuer)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(secret);
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
            };

            SecurityToken validatedToken;
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out validatedToken);

            return principal.Claims;
        }

        public static string GenerateJwtToken(dynamic users, string secret, string issuer, double expirationInDays, IEnumerable<Claim> claims)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddDays(expirationInDays);

            var token = new JwtSecurityToken(
                users,
                issuer,
                claims,
                expires: expires,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public static int GetUserId()
        {
            if (_httpContextAccessor?.HttpContext?.Request == null)
                return 0;

            var authHeader = _httpContextAccessor.HttpContext.Request.Headers["Authorization"].FirstOrDefault();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
                return 0;

            var token = authHeader.Replace("Bearer ", "").Trim();

            if (string.IsNullOrEmpty(token))
                return 0;

            string secret = _configuration["JwtSettings:Secret"];
            string issuer = _configuration["JwtSettings:Issuer"];

            var claims = ValidateAndReadClaims(token, secret, issuer);
            var userIds = claims?.FirstOrDefault(c => c.Type == "Id");
            return int.TryParse(userIds?.Value, out int userId) ? userId : 0;
        }
    }
}
