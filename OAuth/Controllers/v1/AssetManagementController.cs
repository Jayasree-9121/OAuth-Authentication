using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;

namespace AssetManagement.API.Controllers
{
    [ApiController]
    //All AD Users
    [Authorize]
    //Specific AD group
    //[Authorize(Policy = "GroupOnly")]
    [ControllerName("AssetManagement")]
    [Route("api/v{version:apiVersion}/Asset")]
    [ApiVersion("1.0")]
    
    public class AssetManagementController : ControllerBase
    {
        [Route("getData")]
        [HttpGet]
        public List<string> GetData()
        {
            return new List<string>() { "a","b"};
        }
    }
}
