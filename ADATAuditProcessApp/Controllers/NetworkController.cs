using ADATAuditProcessApp.Helper;
using ADATAuditProcessApp.Repository.Definitions;
using ADATAuditProcessApp.Helpers;
using Microsoft.AspNetCore.Mvc;
using ADAT.Application.APIModels;

namespace ADATAuditProcessApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NetworkController : Controller
    {

        private readonly INetworkRepository _networkRepository;
        private readonly APIErrorHelper _aPIErrorHelper;
        public NetworkController(INetworkRepository networkRepository, APIErrorHelper aPIErrorHelper)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _networkRepository = networkRepository ??
                throw new ArgumentNullException(nameof(_networkRepository));
        }

        [HttpGet]
        [Route("GetSharepointAccess")]
        public IActionResult GetSharepointAccess()
        {
            try
            {
                Constants constants = new Constants();

                return Ok();

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }




        [HttpGet]
        [Route("GetAllNetworkFirmRequest")]
        public IActionResult GetAllNetworkFirmRequest()
        {
            try
            {
                return Ok(_networkRepository.GetAllNetworkFirmRequest());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetNetworkFirmRequestByUrlId/{urlId}")]
        public IActionResult GetNetworkFirmRequestByUrlId(string urlId)
        {
            try
            {
                var response = _networkRepository.GetNetworkFirmRequestByUrlId(urlId);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateNetworkFirmRequest")]
        public IActionResult CreateNetworkFirmRequest([FromBody] NetworkFirmRequestBaseDto networkFirmRequestBaseDto)
        {
            try
            {
                var response=_networkRepository.CreateNetworkFirmRequest(networkFirmRequestBaseDto);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpPut]
        [Route("UpdateNetworkFirmRequest")]
        public IActionResult UpdateNetworkFirmRequest([FromBody] NetworkFirmRequestBaseDto networkFirmRequestBaseDto)
        {
            try
            {
                var response = _networkRepository.UpdateNetworkFirmRequest(networkFirmRequestBaseDto);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateNetworkFirmRequestApproval")]
        public IActionResult CreateNetworkFirmRequestApproval([FromBody] NetworkFirmRequestApprovalDtoWithEmailNotificationDto networkFirmRequestApprovalDtoWithEmailNotificationDto)
        {
            try
            {
                var response = _networkRepository.CreateNetworkFirmRequestApproval(networkFirmRequestApprovalDtoWithEmailNotificationDto);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("UpdateNetworkFirmdRequestApproval")]
        public IActionResult UpdateNetworkFirmdRequestApproval([FromBody] NetworkFirmRequestApprovalDtoWithEmailNotificationDto networkFirmRequestApprovalDtoWithEmailNotificationDto)
        {
            try
            {
                return Ok(_networkRepository.UpdateNetworkFirmRequestApproval(networkFirmRequestApprovalDtoWithEmailNotificationDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetNetworkFirmRequestByNetworkFirmRegistrationNumber/{networkFirmRegistrationNumber}")]
        public IActionResult GetNetworkFirmRequestByNetworkFirmRegistrationNumber(string networkFirmRegistrationNumber)
        {
            try
            {
                var response = _networkRepository.GetNetworkFirmRequestByNetworkFirmRegistrationNumber(networkFirmRegistrationNumber);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetNetworkFirmRequestById/{Id}")]
        public IActionResult GetNetworkFirmRequestById(int id)
        {
            try
            {
                var response = _networkRepository.GetNetworkFirmRequestById(id);
                return StatusCode(response.ResponseCode, response);

               // return Ok(_networkRepository.GetNetworkFirmRequestById(id));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetNetworkFirmRequestByStatusId/{statusId}")]
        public IActionResult GetNetworkFirmRequestByStatusId(int statusId)
        {
            try
            {
               return Ok(_networkRepository.GetNetworkFirmRequestByStatusId(statusId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetNetworkFirmRequestByCreatedUserId/{createdUserId}")]
        public IActionResult GetNetworkFirmRequestByCreatedUserId(string createdUserId)
        {
            try
            {
                return Ok(_networkRepository.GetNetworkFirmRequestByCreatedUserId(createdUserId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetNetworkFirmRequestByCreatedUserIdAndStatusId/{createdUserId}/{id}")]
        public IActionResult GetNetworkFirmRequestByCreatedUserIdAndStatusId(string createdUserId, int id)
        {
            try
            {
                return Ok(_networkRepository.GetNetworkFirmRequestByCreatedUserIdAndStatusId(createdUserId, id));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetNetworkFirmApprovalByNetworkId/{NetworkId}")]
        public IActionResult GetNetworkFirmApprovalByNetworkId(int NetworkId)
        {
            try
            {
                return Ok(_networkRepository.GetNetworkFirmApprovalByNetworkId(NetworkId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateMemberAuditFirmDetails/{memberAuditFirmDetailDto})")]
        public IActionResult CreateMemberAuditFirmDetails([FromBody] MemberAuditFirmDetailDto memberAuditFirmDetailDto)
        {
            try
            {
                return Ok(_networkRepository.CreateMemberAuditFirmDetails(memberAuditFirmDetailDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("UpdateMemberAuditFirmDetails/{memberAuditFirmDetailDto})")]
        public IActionResult UpdateMemberAuditFirmDetails([FromBody] MemberAuditFirmDetailDto memberAuditFirmDetailDto)
        {
            try
            {
                return Ok(_networkRepository.UpdateMemberAuditFirmDetails(memberAuditFirmDetailDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpGet]
        [Route("GetMemberAuditFirmDetailsByNetworkRegisterNo/{networkFirmRegistrationNumber}")]
        public IActionResult GetMemberAuditFirmDetailsByNetworkRegisterNo(string networkFirmRegistrationNumber)
        {
            try
            {
                return Ok(_networkRepository.GetMemberAuditFirmDetailsByNetworkRegisterNo(networkFirmRegistrationNumber));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpGet]
        [Route("GetAllNetworkRequests")]
        public IActionResult GetAllNetworkRequests()
        {
            try
            {
                return Ok(_networkRepository.GetAllNetworkRequests());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }



    }
}
