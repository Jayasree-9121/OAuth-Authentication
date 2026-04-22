using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AssetManagement.API.Extensions
{
    public class AuthrorizeExtension : AuthorizeAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var currentUser = context.HttpContext.User;
            if (currentUser != null && currentUser.Claims.Count() > 0 && currentUser.HasClaim(c => (c.Type == "User")))
            {
                var request = context.HttpContext.Request;
                var user = currentUser.Claims.FirstOrDefault(c => c.Type == "User")?.Value;

                //switch (request.Method)
                //{
                //    case "GET":
                //        if (!string.IsNullOrEmpty(request.Path.Value) && !request.Path.Value.Contains("Ping"))
                //        {
                //            var queryUser = request.Query["uid"].FirstOrDefault();
                //            if (!string.IsNullOrEmpty(queryUser) && !string.IsNullOrEmpty(user) && (queryUser.Trim().ToLower().Equals(user.Trim().ToLower())))
                //            {
                //                // TODO: Add additional filters, if needed
                //            }
                //            else
                //            {
                //                context.Result = new UnauthorizedResult();
                //            }
                //        }
                //        break;
                //    default: break;
                //}
            }
            else
            {
                //context.Result = new UnauthorizedResult();
            }
        }
    }
}
