using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Laboratory1
{
    [Route("api")]
    [ApiController]
    public class StatusController : ControllerBase
    {
        [HttpGet]
        public StringMessage GetStatus()
        {
            return new StringMessage("server is running");
        }

        [HttpGet("ping")]
        public StringMessage Ping()
        {
            return new StringMessage("pong");
        }

        [HttpGet("protected")]
        [Authorize]
        public StringMessage GetProtectedStatus()
        {
            return new StringMessage("[protected] server is running");
        }

        [HttpGet("protected/ping")]
        [Authorize]
        public StringMessage ProtectedPing()
        {
            return new StringMessage("[protected] pong");
        }
    }
}
