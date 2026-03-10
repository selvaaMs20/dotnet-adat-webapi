using ADAT.Application.Repository.Definitions;
using ADATAuditProcessApp.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace ADAT.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChecklistResponseController : ControllerBase
    {

        private readonly IChecklistResponseRespository _ChecklistResponseRepository;
        private readonly APIErrorHelper _aPIErrorHelper;
        public ChecklistResponseController(IChecklistResponseRespository ChecklistResponseRepository, APIErrorHelper aPIErrorHelper)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _ChecklistResponseRepository = ChecklistResponseRepository ??
                throw new ArgumentNullException(nameof(ChecklistResponseRepository));
        }

        [HttpGet]
        [Route("ChecklistbyEngcode")]
        public async Task<ActionResult> ChecklistResponseRepository(string EngCode)
        {
            try
            {
                var response = await  _ChecklistResponseRepository.ChecklistbyEngcode( EngCode);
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
