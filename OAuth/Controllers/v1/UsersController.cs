using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagement.API.Controllers.v1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]

    // 🔐 All authenticated Azure AD users
    [Authorize]
    public class UsersController : ControllerBase
    {
        // ✅ Accessible to any authenticated user
        [HttpGet("me")]
        public IActionResult GetCurrentUser()
        {
            var user = new
            {
                Name = User.Identity?.Name,
                Email = User.Claims.FirstOrDefault(c => c.Type == "preferred_username")?.Value,
                ObjectId = User.Claims.FirstOrDefault(c => c.Type == "oid")?.Value
            };

            return Ok(user);
        }

        // 🔐 Only specific AD group users
        [HttpGet("group-data")]
        [Authorize(Policy = "GroupOnly")]
        public IActionResult GetGroupData()
        {
            return Ok(new
            {
                Message = "You are part of the authorized Azure AD group 🎉"
            });
        }

        // 🔐 Example: Role-based (if roles configured in Azure AD)
        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAdminData()
        {
            return Ok(new
            {
                Message = "Only Admin role can access this"
            });
        }

        // 🔐 Debug endpoint (VERY useful during setup)
        [HttpGet("claims")]
        public IActionResult GetClaims()
        {
            var claims = User.Claims.Select(c => new
            {
                c.Type,
                c.Value
            });

            return Ok(claims);
        }
    }
}