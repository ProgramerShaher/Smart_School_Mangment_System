//using Microsoft.IdentityModel.Tokens;
//using Smart_School_Managment_System.Core.Entities.Security;
//using System;
//using System.Collections.Generic;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Security.Cryptography;
//using System.Text;

//namespace Smart_School_Managment_System.Services
//{
//    /// <summary>
//    /// خدمة JWT - JSON Web Token Service
//    /// توفر إنشاء والتحقق من Tokens
//    /// </summary>
//    public class JwtTokenService : IJwtTokenService
//    {
//        private readonly string _secretKey;
//        private readonly string _issuer;
//        private readonly string _audience;
//        private readonly int _expiryMinutes;

//        public JwtTokenService(string secretKey, string issuer, string audience, int expiryMinutes = 60)
//        {
//            _secretKey = secretKey;
//            _issuer = issuer;
//            _audience = audience;
//            _expiryMinutes = expiryMinutes;
//        }

//        /// <summary>
//        /// إنشاء Access Token
//        /// </summary>
//        public string GenerateAccessToken(User user, IEnumerable<string> roles)
//        {
//            var claims = new List<Claim>
//            {
//                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
//                new Claim(ClaimTypes.Name, user.Username),
//                new Claim(ClaimTypes.Email, user.Email),
//                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
//            };

//            // إضافة الأدوار
//            foreach (var role in roles)
//            {
//                claims.Add(new Claim(ClaimTypes.Role, role));
//            }

//            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
//            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

//            var token = new JwtSecurityToken(
//                issuer: _issuer,
//                audience: _audience,
//                claims: claims,
//                expires: DateTime.UtcNow.AddMinutes(_expiryMinutes),
//                signingCredentials: credentials
//            );

//            return new JwtSecurityTokenHandler().WriteToken(token);
//        }

//        /// <summary>
//        /// إنشاء Refresh Token
//        /// </summary>
//        public string GenerateRefreshToken()
//        {
//            var randomNumber = new byte[32];
//            using var rng = RandomNumberGenerator.Create();
//            rng.GetBytes(randomNumber);
//            return Convert.ToBase64String(randomNumber);
//        }

//        /// <summary>
//        /// التحقق من صحة Token
//        /// </summary>
//        public ClaimsPrincipal ValidateToken(string token)
//        {
//            var tokenHandler = new JwtSecurityTokenHandler();
//            var key = Encoding.UTF8.GetBytes(_secretKey);

//            try
//            {
//                var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
//                {
//                    ValidateIssuerSigningKey = true,
//                    IssuerSigningKey = new SymmetricSecurityKey(key),
//                    ValidateIssuer = true,
//                    ValidIssuer = _issuer,
//                    ValidateAudience = true,
//                    ValidAudience = _audience,
//                    ValidateLifetime = true,
//                    ClockSkew = TimeSpan.Zero
//                }, out SecurityToken validatedToken);

//                return principal;
//            }
//            catch
//            {
//                return null;
//            }
//        }

//        /// <summary>
//        /// إنشاء Password Hash مع Salt
//        /// </summary>
//        public (string hash, string salt) HashPassword(string password)
//        {
//            using var hmac = new HMACSHA512();
//            var salt = Convert.ToBase64String(hmac.Key);
//            var hash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(password)));
//            return (hash, salt);
//        }

//        /// <summary>
//        /// التحقق من كلمة المرور
//        /// </summary>
//        public bool VerifyPassword(string password, string hash, string salt)
//        {
//            var saltBytes = Convert.FromBase64String(salt);
//            using var hmac = new HMACSHA512(saltBytes);
//            var computedHash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(password)));
//            return computedHash == hash;
//        }
//    }

//    /// <summary>
//    /// واجهة خدمة JWT
//    /// </summary>
//    public interface IJwtTokenService
//    {
//        string GenerateAccessToken(User user, IEnumerable<string> roles);
//        string GenerateRefreshToken();
//        ClaimsPrincipal ValidateToken(string token);
//        (string hash, string salt) HashPassword(string password);
//        bool VerifyPassword(string password, string hash, string salt);
//    }
//}
