
using Microsoft.IdentityModel.Tokens;
using RealTimeCollaborativeApp.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace RealTimeCollaborativeApp.Utils
{
    public class JwtUtils : IJwtUtils
    {
        private readonly string _secret;
        private readonly string _issuer;
        private readonly string _audience;
        private readonly int _accessTokenExpiresMinutes;
        private readonly int _refreshTokenExpiresDays;
        private readonly IConfiguration _config;

        public JwtUtils(IConfiguration config)
        {
            // Dùng .env hoặc appsettings.json đều được
            _secret = Environment.GetEnvironmentVariable("JWT_SECRET")
                      ?? config["JwtSettings:Secret"]
                      ?? throw new Exception("JWT_SECRET not configured");

            _issuer = Environment.GetEnvironmentVariable("JWT_ISSUER")
                       ?? config["JwtSettings:Issuer"]
                       ?? "YourApp";

            _audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")
                         ?? config["JwtSettings:Audience"]
                         ?? "YourAppClients";

            _accessTokenExpiresMinutes = int.TryParse(
                Environment.GetEnvironmentVariable("JWT_ACCESS_EXPIRES_MINUTES")
                ?? config["JwtSettings:AccessTokenExpiresMinutes"], out var aExp) ? aExp : 15;

            _refreshTokenExpiresDays = int.TryParse(
                Environment.GetEnvironmentVariable("JWT_REFRESH_EXPIRES_DAYS")
                ?? config["JwtSettings:RefreshTokenExpiresDays"], out var rExp) ? rExp : 30;

            _config = config;
        }

        // 🧩 Hàm lấy ClaimsPrincipal từ token đã hết hạn
        public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = false,
                ValidateIssuer = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_config["Jwt:SecretKey"]!)
                ),
                ValidateLifetime = false // 👈 Bỏ qua hạn dùng
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            try
            {
                var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);
                if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                    !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    throw new SecurityTokenException("Invalid token");
                }

                return principal;
            }
            catch
            {
                return null; // ❌ Token không hợp lệ
            }
        }
        public string GenerateAccessToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            // claim role
            new Claim("role", user?.Role.RoleName  ?? string.Empty),
            // claim first name
            new Claim("firstName", user?.Profile.FirstName ?? string.Empty),
            // claim last name
            new Claim("lastName", user?.Profile.LastName  ?? string.Empty)
        };

            var expires = DateTime.Now.AddMinutes(_accessTokenExpiresMinutes);

            var token = new JwtSecurityToken(
                issuer: _issuer,
                audience: _audience,
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        public ClaimsPrincipal? ValidateJwtToken(string token)
        {
            if (string.IsNullOrEmpty(token))
                return null;

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_secret);

            try
            {
                var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = _issuer,
                    ValidateAudience = true,
                    ValidAudience = _audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                return principal;
            }
            catch
            {
                return null;
            }
        }

        // 🔐 Hash password using BCrypt
        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        // ✅ Verify password
        public bool VerifyPassword(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }

    }
}