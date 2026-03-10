using ADAT.Application.APIModels;
using ADATAuditProcessApp.Helpers;
using ADATAuditProcessApp.Repository;
using ADATAuditProcessApp.Repository.Definitions;
using Azure;
using Microsoft.AspNetCore.Mvc;

namespace ADATAuditProcessApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EngagementOnboaringController : Controller
    {
        private readonly IEngagementOnBoardingRepository _engagementOnBoardingRepository;
        private readonly APIErrorHelper _aPIErrorHelper;
        public EngagementOnboaringController(IEngagementOnBoardingRepository engagementOnBoardingRepository, APIErrorHelper aPIErrorHelper)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _engagementOnBoardingRepository = engagementOnBoardingRepository ??
                throw new ArgumentNullException(nameof(_engagementOnBoardingRepository));
        }

        [HttpGet]
        [Route("GetMasterAuditFileBasePack")]
        public IActionResult GetMasterAuditFileBasePack()
        {
            try
            {
                var response = _engagementOnBoardingRepository.GetMasterAuditFileBasePack();
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetPackIdByEngDetailsId")]
        public IActionResult GetPackIdByEngDetailsId(int engagementDetailsId)
        {
            try
            {
                var response = _engagementOnBoardingRepository.GetPackIdByEngDetailsId(engagementDetailsId);

                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetEngagementDetailsById")]
        public IActionResult GetEngagementDetailsById(int engagementDetailsId, bool isSubSection)
        {
            try
            {
                var response = _engagementOnBoardingRepository.GetEngagementDetailsById(engagementDetailsId, isSubSection);

                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetEngagementDetailsByClientId")]
        public IActionResult GetEngagementDetailsByClientId(int clientId)
        {
            try
            {
                return Ok(_engagementOnBoardingRepository.GetEngagementDetailsByClientId(clientId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpPost]
        [Route("SaveSubSectionDetailsBySectionCode")]
        public IActionResult SaveSubSectionDetailsBySectionCode([FromBody] EngagementAFSectionConfigDto req)
        {
            try
            {
                var response = _engagementOnBoardingRepository.SaveSubSectionDetailsBySectionCode(req);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }


        [HttpPost]
        [Route("CreateEngagementDetailsWorklist")]
        public IActionResult CreateEngagementDetailsWorklist([FromBody] EngagementDetailsWorklistDto EngagementDetailsWorklistDto)
        {
            try
            {
                var response = _engagementOnBoardingRepository.CreateEngagementDetailsWorklist(EngagementDetailsWorklistDto);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateOrUpdateEngagementDetails")]
        public IActionResult CreateEngagementDetails([FromBody] EngagementDetailsWithOthers EngagementDetailsWithOthers, bool isSubSection)
        {
            try
            {
               // var response = _engagementOnBoardingRepository.CreateEngagementDetails(EngagementDetailsWithOthers, isSubSection);
                var response = _engagementOnBoardingRepository.CreateOrUpdateEngagementDetails(EngagementDetailsWithOthers, isSubSection);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetApproversForEngagement")]
        public IActionResult GetApproversForEngagement(int firmDetailsId)
        {
            try
            {
                var response = _engagementOnBoardingRepository.GetApproversForEngagement(firmDetailsId);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }

        [HttpGet]
        [Route("GetSubSectionDetailsBySectionConfigId")]
        public async Task<IActionResult> GetSubSectionDetailsBySectionConfigId(int EngSecConfigId, bool InScopeValue)
        {
            try
            {
                var response = await _engagementOnBoardingRepository.GetSubSectionDetailsBySectionConfigId(EngSecConfigId, InScopeValue);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetUserUnderEngagement")]
        public IActionResult GetUserUnderEngagement(int EngagementDetailsId)
        {
            try
            {
                var response = _engagementOnBoardingRepository.GetUserUnderEngagement(EngagementDetailsId);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }

        [HttpGet]
        [Route("GetAccStdsByCountryId")]
        public IActionResult GetAccStdsByCountryId(int countryId)
        {
            try
            {
                var response = _engagementOnBoardingRepository.GetAccStdsByCountryId(countryId);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetLegalStatusesByAccStd")]
        public IActionResult GetLegalStatusesByAccStd(int AccStdId)
        {
            try
            {
                var response = _engagementOnBoardingRepository.GetLegalStatusesByAccStd(AccStdId);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetEngTypesByAccStd")]
        public IActionResult GetEngTypesByAccStd(int AccStdId)
        {
            try
            {
                var response = _engagementOnBoardingRepository.GetEngTypesByAccStd(AccStdId);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAudStdByAccStd")]
        public IActionResult GetAudStdByAccStd(int AccStdId)
        {
            try
            {
                var response = _engagementOnBoardingRepository.GetAudStdByAccStd(AccStdId);

                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpPost]
        [Route("GetEntityClassificationAndBranchProperties")]
        public IActionResult GetEntityClassificationAndBranchProperties(EngagementReqDto request)
        {
            try
            {
                var response = _engagementOnBoardingRepository.GetEntityClassificationAndBranchProperties(request);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpPost]
        [Route("GetCaroFlagProperties")]
        public IActionResult GetCaroFlagProperties(EngagementReqDto request)
        {
            try
            {
                var response = _engagementOnBoardingRepository.GetCaroFlagProperties(request);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpGet]
        [Route("TrackEngagementActivities")]
        public IActionResult TrackEngagementActivities()
        {
            try
            {
                return Ok(_engagementOnBoardingRepository.TrackEngagementActivity());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        [HttpGet]
        [Route("TrackSpEngagementActivities")]
        public IActionResult TrackSpEngagementActivities()
        {
            try
            {
                return Ok(_engagementOnBoardingRepository.TrackSpEngagementActivity());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpGet]
        [Route("RunWebhookAPI")]
        public IActionResult RunWebhookAPI()
        {
            try
            {
                _engagementOnBoardingRepository.RunWebhookAPI();
                return Ok();
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("CreateUpdateEngAfDocumentAllocation")]
        public IActionResult CreateUpdateEngAfDocumentAllocation(EngagementAfDocumentAllocationDto engagementAfDocumentAllocationDto)
        {
            try
            {
                var response = _engagementOnBoardingRepository.CreateUpdateEngAfDocumentAllocation(engagementAfDocumentAllocationDto);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpGet]
        [Route("GetEngagementDocumentAllocation")]
        public IActionResult GetEngagementDocumentAllocation(int EngAfSectionDetailConfigId, int EngagementDetailsId)
        {
            try
            {
                var response = _engagementOnBoardingRepository.GetEngagementDocumentAllocation(EngAfSectionDetailConfigId, EngagementDetailsId);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("CreateEmailNotification")]
        public IActionResult CreateEmailNotification(EmailNotificationDto emailNotificationDto)
        {
            try
            {
                return Ok(_engagementOnBoardingRepository.CreateEmailNotification(emailNotificationDto));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }


        [HttpPost]
        [Route("CreateEngagementErrorLog")]
        public IActionResult CreateEngagementErrorLog(List<EngagementErrorLogDto> engagementErrorLogDtos)
        {
            try
            {
                return Ok(_engagementOnBoardingRepository.CreateEngagementErrorLogs(engagementErrorLogDtos));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpGet]
        [Route("GetAllMyEngagements")]
        public IActionResult GetAllMyEngagements(int firmDetailsID, string userEmailId)
        {
            try
            {
                return Ok(_engagementOnBoardingRepository.GetAllMyEngagements(firmDetailsID, userEmailId));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }


        [HttpGet]
        [Route("GetAllEngagementsByUserIdAndAuditFirmCode")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(APIResponseDTO<List<GetEngResponseDto>>))]

        public IActionResult GetAllEngagementsByUserIdAndAuditFirmCode(string AuditFirmCode, string? UserId)
        {
            try
            {
                var response = _engagementOnBoardingRepository.GetAllEngagementsByUserIdAndAuditFirmCode(AuditFirmCode, UserId);
                return StatusCode(response.ResponseCode, response);
                // return Ok(_engagementOnBoardingRepository.GetAllEngagementsByUserIdAndAuditFirmCode(AuditFirmCode, UserId));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }


        //Remediation work
        [HttpGet]
        [Route("GetClientDetailsByFirmIdAndOnbType")]
        public IActionResult GetClientDetailsByFirmIdAndOnbType(int AuditFirmId, int Type)
        {
            try
            {
                return Ok(_engagementOnBoardingRepository.GetClientDetailsByFirmIdAndOnbType(AuditFirmId, Type));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        //Runbook API
        [HttpPost]
        [Route("ModifyInPresenceFlag")]
        public IActionResult ModifyInPresenceFlag(EngAFSectionDto request)
        {
            try
            {
                return Ok(_engagementOnBoardingRepository.ChangeInPresenceValue(request));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetEngAfSectionDetailsByEngDetailId")]
        public IActionResult GetEngAfSectionDetailsByEngDetailId(int Id, string status)
        {
            try
            {
                return Ok(_engagementOnBoardingRepository.GetEngAfSectionDeatilsByEngDetailId(Id, status));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpGet]
        [Route("GetAllPhasesByEngCode")]
        public IActionResult GetPhasesByEngCode(string EngCode)
        {
            try
            {
                return Ok(_engagementOnBoardingRepository.GetPhasesByEngCode(EngCode));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpPost]
        [Route("GetAllSectionsByEngCodeAndPhaseCode")]
        public IActionResult GetAllSectionsByEngCodeAndPhaseCode(GetAllSubSectionBySectionCodePhaseCodeDto request)
        {
            try
            {
                return Ok(_engagementOnBoardingRepository.GetAllSectionsByEngCodeAndPhaseCode(request));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("RiskTBSetupStatus")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(APIResponseDTO<RiskTBStatusResponseDto>))]

        public IActionResult RiskTBSetupStatus(string EngCode, string BranchCode)
        {
            try
            {
                var response = _engagementOnBoardingRepository.RiskTBSetupStatus(EngCode, BranchCode);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        [HttpGet]
        [Route("EngagementsByAuditFirmCode")]
        public IActionResult GetEngagementsByAuditFirmCode(string AuditFirmCode)
        {
            try
            {
                var response = _engagementOnBoardingRepository.GetEngagementsByAuditFirmCode(AuditFirmCode);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        [HttpGet]
        [Route("GetSiteAndDriveId")]
        public async Task<IActionResult> GetSiteAndDriveId(string url)
        {
            try
            {
                var result = await _engagementOnBoardingRepository.GetSiteAndDriveIdAsync(url);
                return StatusCode(result.ResponseCode, result);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        [HttpGet]
        [Route("IsUpdatedEngStatus")]
        public IActionResult IsUpdatedEngStatus(string engCode, int engId)
        {
            try
            {
                var response = _engagementOnBoardingRepository.IsUpdatedEngStatus(engCode, engId);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(APIResponseDTO<string>))]
        [Route("EngagementStatusUpdate")]
        public IActionResult EngagementStatusUpdate(EngagementStatusUpdateReqeustDto engagementStatusUpdate)
        {
            try
            {
                var response = _engagementOnBoardingRepository.EngagementStatusUpdate(engagementStatusUpdate);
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
