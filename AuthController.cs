//using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;

namespace Laboratory1
{
    [Route("api/token")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly JwtService _jwtService;

        public AuthController(JwtService jwtService)
        {
            _jwtService = jwtService;
        }
        [HttpPost]
        public string GetToken(StringToken token)
        {
            return "token: " + _jwtService.GenerateToken(token.name, token.ttl);
        }
    }
}
