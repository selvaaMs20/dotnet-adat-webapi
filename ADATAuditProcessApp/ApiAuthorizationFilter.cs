
using ADATAuditProcessApp.DBModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using ADAT.Domain.DBModels;
using ADAT.Application.APIModels;

namespace ADATAuditProcessApp
{
    public class ApiAuthorizationFilter : Attribute, IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (!HasAllowAnonymous(context))
            {
                string FirmId = context.HttpContext.Request.Headers["firmId"];
                string UserId = context.HttpContext.Request.Headers["userId"];
                if(string.IsNullOrEmpty(FirmId) || string.IsNullOrEmpty(UserId))
                {
                    context.Result = new UnauthorizedObjectResult(new APIResponseDTO<string> { ResponseCode = 400, ResponseHeaderMessage = "Id mandatory", });
                    return;
                }
                else
                {
                    var dbContext = context.HttpContext.RequestServices.GetRequiredService<ADATDBContext>();

                    var response = dbContext.AuditFirmDetails.Where(x => x.Id == Int32.Parse(FirmId) && x.CreatedUserId ==UserId).FirstOrDefault();
                    if (response == null)
                    {
                        context.Result = new UnauthorizedObjectResult(new APIResponseDTO<string> { ResponseCode = 400, ResponseHeaderMessage = "Access denied", });
                        return;
                    }
                }

            }
            await next();
        }
        private static bool HasAllowAnonymous(ActionExecutingContext context)
        {
            var filters = context.Filters;
            for (var i = 0; i < filters.Count; i++)
            {
                if (filters[i] is IAllowAnonymousFilter)
                {
                    return true;
                }
            }
            var endpoint = context.HttpContext.GetEndpoint();
            if (endpoint?.Metadata?.GetMetadata<IAllowAnonymous>() != null)
            {
                return true;
            }
            return false;
        }

    }
}
