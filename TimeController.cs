using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Laboratory1
{
    [Route("api/time")]
    [ApiController]
    public class TimeController : ControllerBase
    {
        [HttpGet]
        [Authorize]
        public StringMessage getTime()
        {
            return new StringMessage(DateTime.UtcNow.ToString());
        }

        [HttpGet("{zone:int}")]
        [Authorize]
        public StringMessage getTimeZone(int zone)
        {
            return new StringMessage(DateTime.UtcNow.AddHours(zone).ToString());
        }
    }
}
