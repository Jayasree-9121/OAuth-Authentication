using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;

namespace AssetManagement.API.Controllers.v1
{
    [ApiController]
    //All AD Users
    [Authorize]
    //Specific AD group
    //[Authorize(Policy = "GroupOnly")]
    [ControllerName("Authentication")]
    [Route("api/v{version:apiVersion}/Authentication")]
    [ApiVersion("1.0")]
    [AllowAnonymous]

    public class AuthenticationController : ControllerBase
    {
        //private readonly IAuthenticationContract _authenticationService;

        //public AuthenticationController(IAuthenticationContract authenticationService)
        //{
        //    _authenticationService = authenticationService;
        //}

        //[Route("GenerateToken")]
        //[HttpGet]
        //[EnableCors]
        //[ApiExplorerSettings(IgnoreApi = true)]
        //public string GenerateToken(string userName, string password)
        //{
        //    return _authenticationService.GenerateAccessToken(userName, password);  
        //}
    }
}
