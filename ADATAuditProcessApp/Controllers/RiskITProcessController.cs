using ADAT.Application.APIModels;
using ADAT.Domain.DBModels;
using ADATAuditProcessApp.Helpers;
using ADATAuditProcessApp.Repository.Definitions;
using Microsoft.AspNetCore.Mvc;

namespace ADATAuditProcessApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RiskITProcessController : ControllerBase
    {
        private readonly IRiskITProcessRepository _riskItProcessRepository;
        private readonly APIErrorHelper _aPIErrorHelper;
        public RiskITProcessController(IRiskITProcessRepository riskItProcessRepository, APIErrorHelper aPIErrorHelper)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _riskItProcessRepository = riskItProcessRepository ??
                throw new ArgumentNullException(nameof(_riskItProcessRepository));
        }

        [HttpGet]
        [Route("AddUAUApp")]

        public IActionResult AddUAUApp(string EngCode)
        {
            try
            {
                var response = _riskItProcessRepository.AddUAUApp(EngCode);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("CancelUAUApp")] //RECHECK -Check if cancel is needed.
        public IActionResult CancelUAUApp(string EngCode)
        {
            try
            {
                var response = _riskItProcessRepository.AddUAUApp(EngCode);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("SaveEngRiskUAUByAppId")]
        public IActionResult SaveUAUByAppId(EngagementRiskUauDto engagementRiskUau)
        {
            try
            {
                var response = _riskItProcessRepository.SaveUAUByAppId(engagementRiskUau);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("SaveUAUByEngCode")]
        public IActionResult SaveUAUByEngCode(string EngCode)
        {
            try
            {
                var response = _riskItProcessRepository.SaveUAUByEngCode(EngCode);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAllAppsUAU")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(APIResponseDTO<EngagementRiskUauResponseDtos>))]
        public IActionResult GetAllAppsUAU(string EngCode, string userId, string RiskProcess)
        {
            try
            {
                var response = _riskItProcessRepository.GetAllAppsUAU(EngCode,userId,RiskProcess);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetUAUAppById")]
        public IActionResult GetUAUAppById(string EngCode, string AppId, string UserId, string RiskProcess)
        {
            try
            {
                var response = _riskItProcessRepository.GetUAUAppById(EngCode,AppId,UserId,RiskProcess);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetDomainLayerApplicability")]
        public IActionResult GetDomainLayerApplicability()
        {
            try
            {
                var response = _riskItProcessRepository.GetDomainLayerApplicability();
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
      
        [HttpGet]
        [Route("GetAllITPRelement")]
        public IActionResult GetAllITPRelement(string EngCode)
        {
            try
            {
                var response = _riskItProcessRepository.GetAllITPRelement(EngCode);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("SaveEngRiskIKFA")]
        public IActionResult SaveIKFA(IKFARequesteDto engagementRiskIKFA)
        {
            try
            {
                var response = _riskItProcessRepository.SaveIKFA(engagementRiskIKFA);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpPost]
        [Route("SaveIKFAByEngCode")]
        public IActionResult SaveIKFAByEngCode(string EngCode)
        {
            try
            {
                var response = _riskItProcessRepository.SaveIKFAByEngCode(EngCode);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetIKFAbyAppId")]
        public IActionResult GetIKFAbyAppId(string AppId, string Engcode, string UserId, string RiskProcess)
        {
            try
            {
                var response = _riskItProcessRepository.GetIKFAbyAppId(AppId, Engcode,UserId,RiskProcess);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
       
        [HttpGet]
        [Route("GetAllAppsIKFA")]
        public IActionResult GetAllApps_IKFA(string EngCode, string UserId, string RiskProcess)
        {
            try
            {
                var response = _riskItProcessRepository.GetAllAppsIKFA(EngCode, UserId,RiskProcess);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAllAppsRAIT")]
        public IActionResult GetAllRAIT(string EngCode, string UserId, string RiskProcess)
        {
            try
            {
                var response = _riskItProcessRepository.GetAllRAIT(EngCode,UserId,RiskProcess);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        //[HttpGet]
        //[Route("GetRAITbyIKFAandEngcode")]
        //public IActionResult GetRAITbyIKFAandEngcode(string AppId, string EngCode, string UserId, string RiskProcess)
        //{
        //    try
        //    {
        //        var response = _riskItProcessRepository.GetRAITbyAppId(AppId, EngCode,UserId,RiskProcess);
        //        return StatusCode(response.ResponseCode, response);
        //    }
        //    catch (Exception ex)
        //    {
        //        _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
        //        throw;
        //    }
        //}

        [HttpGet]
        [Route("GetRAITbyAppId")]
        public IActionResult GetRAITAppDetails(string AppId, string EngCode, string UserId, string RiskProcess)
        {
            try
            {
                var response = _riskItProcessRepository.GetRAITAppDetails(AppId,EngCode,UserId,RiskProcess);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("SaveEngagementRait")]
        public IActionResult SaveRait(EngagementRaitResponse engagementRaitDto)
        {
            try
            {
                var response = _riskItProcessRepository.SaveRait(engagementRaitDto);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("SubmitRAIT")]
        public IActionResult SubmitRAIT(SubmitRait request)
        {
            try
            {
                var response = _riskItProcessRepository.SubmitRAIT(request);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet("GetAllImpactedAccountBalanceByEngCode")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(APIResponseDTO<List<ImpactedAccountBalanceDto>>))]
        public IActionResult GetAllAccountBalanceByEngCode(string engCode)
        {
            try
            {
                var response = _riskItProcessRepository.GetAllImpactedAccountBalanceByEngCode(engCode);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAllAppsbyITRiskProcess")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(APIResponseDTO<EngagementITRiskProcessResponseDtos>))]

        public IActionResult GetAllAppsbyITRiskProcess(string EngCode, string UserId, string RiskProcess)
        {
            try
            {
                var response = _riskItProcessRepository.GetAllAppsbyITRiskProcess(EngCode,UserId,RiskProcess);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetMasterClientBusinessProcessMappings")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(APIResponseDTO<List<MasterClientBusinessProcessMapping>>))]

        public IActionResult GetMasterClientBusinessProcessMappings(int clientId)
        {
            try
            {
                var response = _riskItProcessRepository.GetMasterClientBusinessProcessMappings(clientId);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }



        [HttpGet]
        [Route("GetMasterRiskItappModulesName")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(APIResponseDTO<List<MasterRiskItappModulesName>>))]

        public IActionResult GetMasterRiskItAppModulesName(string appId, int clientId)
        {
            try
            {
                var response = _riskItProcessRepository.GetMasterRiskItappModulesName(appId, clientId);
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
