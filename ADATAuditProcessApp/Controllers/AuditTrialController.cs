using ADATAuditProcessApp.Repository.Definitions;
using ADATAuditProcessApp.Helpers;
using Microsoft.AspNetCore.Mvc;
using ADAT.Application.APIModels;

namespace ADATAuditProcessApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuditTrialController : ControllerBase
    {
        private readonly IAuditTrialInfoRepository _auditTrialInfoRepository;
        private readonly APIErrorHelper _aPIErrorHelper;
        public AuditTrialController(IAuditTrialInfoRepository auditTrialInfoRepository, APIErrorHelper aPIErrorHelper)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _auditTrialInfoRepository = auditTrialInfoRepository ??
                throw new ArgumentNullException(nameof(_auditTrialInfoRepository));
        }




        [HttpPost]
        [Route("CreateAuditUserTrialInfo")]
        public IActionResult CreateAuditUserTrialInfo([FromBody] AuditUserTrialInfoDto auditUserTrialInfoDto)
        {
            try
            {
                return Ok(_auditTrialInfoRepository.CreateAuditUserTrialInfo(auditUserTrialInfoDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAllAuditUserTrailInfos")]
        public IActionResult GetAllAuditUserTrailInfos()
        {
            try
            {
                return Ok(_auditTrialInfoRepository.GetAllAuditUserTrailInfos());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditUserInfosByUserId/{userId}")]
        public IActionResult GetAuditUserInfosByUserId(string userId)
        {
            try
            {
                return Ok(_auditTrialInfoRepository.GetAuditUserInfosByUserId(userId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditUserInfosByOnboardingId/{OnboardingId}")]
        public IActionResult GetAuditUserInfosByOnboardingId(int OnboardingId)
        {
            try
            {
                return Ok(_auditTrialInfoRepository.GetAuditUserInfosByOnboardingId(OnboardingId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }




        [HttpPost]
        [Route("CreateAuditClientTrialInfo")]
        public IActionResult CreateAuditClientTrialInfo([FromBody] AuditClientTrialInfoDto auditClientTrialInfoDto)
        {
            try
            {
                return Ok(_auditTrialInfoRepository.CreateAuditClientTrialInfo(auditClientTrialInfoDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAllAuditClientTrialInfos")]
        public IActionResult GetAllAuditClientTrialInfos()
        {
            try
            {
                return Ok(_auditTrialInfoRepository.GetAllAuditClientTrialInfos());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditClientInfosByUserId/{userId}")]
        public IActionResult GetAuditClientInfosByUserId(string userId)
        {
            try
            {
                return Ok(_auditTrialInfoRepository.GetAuditClientInfosByUserId(userId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditClientInfosByOnboardingId/{OnboardingId}")]
        public IActionResult GetAuditClientInfosByOnboardingId(int OnboardingId)
        {
            try
            {
                return Ok(_auditTrialInfoRepository.GetAuditClientInfosByOnboardingId(OnboardingId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateAuditFirmTrialInfo")]
        public IActionResult CreateAuditFirmTrialInfo([FromBody] AuditFirmTrialInfoDto auditFirmTrialInfoDto)
        {
            try
            {
                return Ok(_auditTrialInfoRepository.CreateAuditFirmTrialInfo(auditFirmTrialInfoDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAllAuditFirmTrialInfos")]
        public IActionResult GetAllAuditFirmTrialInfos()
        {
            try
            {
                return Ok(_auditTrialInfoRepository.GetAllAuditFirmTrialInfos());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditTrialInfosByUserId/{userId}")]
        public IActionResult GetAuditTrialInfosByUserId(string userId)
        {
            try
            {
                return Ok(_auditTrialInfoRepository.GetAuditTrialInfosByUserId(userId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditTrialInfosByOnboardingId/{OnboardingId}")]
        public IActionResult GetAuditTrialInfosByOnboardingId(int OnboardingId)
        {
            try
            {
                return Ok(_auditTrialInfoRepository.GetAuditTrialInfosByOnboardingId(OnboardingId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

    }
}
