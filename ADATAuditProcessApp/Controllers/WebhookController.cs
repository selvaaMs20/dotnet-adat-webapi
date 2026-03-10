using ADAT.Application.APIModels;
using ADAT.Application.APIModels.Webhook;
using ADATAuditProcessApp.Helpers;
using ADATAuditProcessApp.Repository.Definitions;
using Azure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text.Json;

namespace ADAT.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WebhookController : ControllerBase
    {
        private readonly IRiskRepository _riskRepo;
        private readonly APIErrorHelper _aPIErrorHelper;
        public WebhookController(IRiskRepository riskItProcessRepository, APIErrorHelper aPIErrorHelper)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _riskRepo = riskItProcessRepository ??
                throw new ArgumentNullException(nameof(_riskRepo));
        }

        [HttpPost]
        [Route("ReviewSignOff")]
        public IActionResult ReviewSignOff(ReviewSignOff review)
        {
            try
            {
                var response = _riskRepo.CaptureReviewSignOff(review);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
    }
}
