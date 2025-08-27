using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Laboratory1
{
    // JwtService - класс для настройки и конфигурирования и управления JWT
    public class JwtService
    {
        // ConfigureJwtOptions - статическое конфигурирование jwt-схемы аутентификации
        public static void ConfigureJwtOptions(JwtBearerOptions opts)
        {
            // метод должен заполнить поля объекта opts
            opts.TokenValidationParameters = new TokenValidationParameters()
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                // параметры валидации времени жизни
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero, // валидация времени жизни без учета часового пояса
                // параметры валидации и подписи токена
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = GetIssuerSigningKey()
            };
        }

        private const string ISSUER_SIGNING_KEY_SEED = "seedseedseedseedseedseedseedseed";

        private static SecurityKey GetIssuerSigningKey()
        {

            byte[] seedBytes = Encoding.UTF8.GetBytes(ISSUER_SIGNING_KEY_SEED);
            return new SymmetricSecurityKey(seedBytes);
        }

        public string GenerateToken(string name, int ttl)
        {
            List<Claim> claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, name) 
            };

            // 3. подготовить подпись токена
            SigningCredentials signing = new SigningCredentials(GetIssuerSigningKey(), SecurityAlgorithms.HmacSha256);
            // 4. собрать токен
            JwtSecurityToken jwt = new JwtSecurityToken(
                claims: claims,
                signingCredentials: signing,
                expires: DateTime.UtcNow.AddMinutes(ttl)
            );
            // 5. вернуть токен в виде строки
            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }
    }

}
