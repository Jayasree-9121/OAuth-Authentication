using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OAuth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OAuthController : ControllerBase
    {
        [Authorize]
        [HttpGet("all-users")]
        [ApiVersion("1.0")]
        public IActionResult GetForAllUsers()
        {
            return Ok("Accessible to all authenticated AD users");
        }

        [Authorize(Policy = "GroupOnly")]
        [HttpGet("group-only")]
        public IActionResult GetForGroup()
        {
            return Ok("Accessible only to specific AD group");
        }
    }
}
