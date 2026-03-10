using ADATAuditProcessApp.Repository.Definitions;
using ADATAuditProcessApp.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using ADAT.Application.APIModels;

namespace ADATAuditProcessApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuditFirmController : ControllerBase
    {
        private readonly ITandFAdminRepository _tandFAdminRepository;
        private readonly APIErrorHelper _aPIErrorHelper;
        public AuditFirmController(ITandFAdminRepository tandFAdminRepository, APIErrorHelper aPIErrorHelper)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _tandFAdminRepository = tandFAdminRepository ??
                throw new ArgumentNullException(nameof(_tandFAdminRepository));
        }

        [HttpPost]
        [Route("GetAccesstoken")]
        public async Task<IActionResult> GetAccesstokenAsync([FromBody] Credentials credentials)
        {
            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri("https://localhost:7104/");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/json"));
                HttpResponseMessage response = client.PostAsJsonAsync("User/GetAccessToken", credentials).Result;
                response.EnsureSuccessStatusCode();
                return Ok();
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("TestSiteCreation")]
        public IActionResult TestSiteCreation()
        {
            try
            {
                return Ok(_tandFAdminRepository.TestSiteCreation());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpPost]
        [Route("CreateTandFRequests")]
        public IActionResult CreateTandFRequests([FromBody] TandFAdminRequestDto tandFadminRequestDto)
        {
            try
            {
                return Ok(_tandFAdminRepository.CreateTandFRequest(tandFadminRequestDto));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPut]
        [Route("UpdateTandFRequestsBulk")]
        public IActionResult UpdateTandFRequestBulk([FromBody] List<TandFBulkUpdateRequestDto> tandFadminUpdateBulkRequestDto)
        {
            try
            {
                return Ok(_tandFAdminRepository.UpdateTandFRequestBulk(tandFadminUpdateBulkRequestDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPut]
        [Route("UpdateTandFRequest")]
        public IActionResult UpdateTandFRequest([FromBody] TandFUpdateRequestDto tandFadminUpdateRequestDto)
        {
            try
            {
                return Ok(_tandFAdminRepository.UpdateTandFRequest(tandFadminUpdateRequestDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAllTandFRequests")]
        public IActionResult GetAllTandFRequests()
        {
            try
            {
                return Ok(_tandFAdminRepository.GetAllTandFRequest());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetTandFRequestByUrlID/{urlId}/{emailId}")]
        public IActionResult GetTandFRequestByUrlID(Guid urlId, string emailId)
        {
            try
            {
                var response = _tandFAdminRepository.GetTandFRequestByUrlID(urlId, emailId);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAllAuditFirmRequest")]
        public IActionResult GetAllAuditFirmRequest()
        {
            try
            {
                return Ok(_tandFAdminRepository.GetAllAuditFirmRequest());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetInitiatedTandFRequests")]
        public IActionResult GetInitiatedTandFRequests()
        {
            try
            {
                return Ok(_tandFAdminRepository.GetInitiatedTandFRequests());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditFirmRequestByRegisterNo/{RegisterNo}")]
        public IActionResult GetAuditFirmRequestByRegisterNo(string RegisterNo)
        {
            try
            {
                return Ok(_tandFAdminRepository.GetAuditFirmRequestByRegisterNo(RegisterNo));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditFirmRequestByFirmId/{FirmId}")]
        public IActionResult GetAuditFirmRequestByFirmId(int FirmId)
        {
            try
            {
                var response = _tandFAdminRepository.GetAuditFirmRequestByFirmId(FirmId);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditFirmRequestByStatusId/{statusId}")]
        public IActionResult GetAuditFirmRequestByStatusId(int statusId)
        {
            try
            {
                return Ok(_tandFAdminRepository.GetAuditFirmRequestByStatusId(statusId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditAndNetworkFirmRequests")]
        public IActionResult GetAuditAndNetworkFirmRequests()
        {
            try
            {
                var response = _tandFAdminRepository.GetAuditAndNetworkFirmRequests();
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateAuditFirmRequest")]
        [ProducesResponseType(typeof(FirmResponse), 200)]
        public IActionResult CreateAuditFirmRequest([FromBody] AuditFirmRequestBaseDto auditFirmRequestBaseDto)
        {
            try
            {
                var response = _tandFAdminRepository.CreateAuditFirmRequest(auditFirmRequestBaseDto);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditFirmRequestByUrlId/{urlId}")]
        public IActionResult GetAuditFirmRequestByUrlId(string urlId)
        {
            try
            {
                var response = _tandFAdminRepository.GetAuditFirmRequestByUrlId(urlId);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpGet]
        [Route("GetAuditFirmRequestByMailId")]
        public IActionResult GetAuditFirmRequestByMailId(string MailId)
        {
            try
            {
                return Ok(_tandFAdminRepository.GetAuditFirmRequestByMailId(MailId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAllAFRequests")]
        public IActionResult GetAllAFRequests()
        {
            try
            {
                return Ok(_tandFAdminRepository.GetAllAFRequests());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetRequestReceivedWorklistByUserId")]
        public IActionResult GetRequestReceivedtWorklistByUserId(string approverUserId, string firmCode)
        {
            try
            {
                var response = _tandFAdminRepository.GetRequestReceivedtWorklistByUserId(approverUserId, firmCode);
                return StatusCode(response.ResponseCode, response);
                // return Ok(_tandFAdminRepository.GetRequestReceivedtWorklistByUserId(approverUserId, firmCode));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetRequestSentWorklistByUserId")]
        public IActionResult GetRequestSentWorklistByUserId(string createdUserId, string firmCode)
        {
            try
            {
                var response = _tandFAdminRepository.GetRequestSentWorklistByUserId(createdUserId, firmCode);
                return StatusCode(response.ResponseCode, response);
                // return Ok(_tandFAdminRepository.GetRequestSentWorklistByUserId(createdUserId, firmCode));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpGet]
        [Route("CloseAuditFirmRequest")]
        public IActionResult CloseAuditFirmRequest(string AFCode)
        {
            try
            {
                return Ok(_tandFAdminRepository.CloseAuditFirmRequest(AFCode));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpPost]
        [Route("UpdateAuditFirmRequest")]
        public IActionResult UpdateAuditFirmRequest([FromBody] AuditFirmRequestBaseDto auditFirmRequestBaseDto)
        {
            try
            {
                var response = _tandFAdminRepository.UpdateAuditFirmRequest(auditFirmRequestBaseDto);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateAuditFirmRequestApproval")]
        public IActionResult CreateAuditFirmRequestApproval([FromBody] AuditFirmRequestApprovalWithEmailDto auditFirmRequestApprovalWithEmailDto)
        {
            try
            {
                var response = _tandFAdminRepository.CreateAuditFirmRequestApproval(auditFirmRequestApprovalWithEmailDto);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateFirmRequestApprovalBulk")]
        public IActionResult CreateFirmdRequestBulkApproval([FromBody] AuditFirmRequestApprovalBulkWithEmailDto auditFirmRequestApprovalbulkWithEmailDto)
        {
            try
            {
                return Ok(_tandFAdminRepository.CreateFirmRequestApprovalBulk(auditFirmRequestApprovalbulkWithEmailDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }



        [HttpPost]
        [Route("UpdateAuditFirmdRequestApproval")]
        public IActionResult UpdateAuditFirmdRequestApproval([FromBody] AuditFirmRequestApprovalDto auditFirmRequestApprovalDto)
        {
            try
            {
                return Ok(_tandFAdminRepository.UpdateAuditFirmRequestApproval(auditFirmRequestApprovalDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("TestAPI")]
        public IActionResult TestAPI()
        {
            try
            {
                return Ok(_tandFAdminRepository.TestAPI());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAllAuditFirmRequestApprovals")]
        public IActionResult GetAllAuditFirmRequestApprovals()
        {
            try
            {
                return Ok(_tandFAdminRepository.GetAllAuditFirmRequestApprovals());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditFirmRequestApprovalsByAuditFirmRequestId/{AuditFirmRequestId}")]
        public IActionResult GetAuditFirmRequestApprovalsByAuditFirmRequestId(int AuditFirmRequestId)
        {
            try
            {
                return Ok(_tandFAdminRepository.GetAuditFirmRequestApprovalsByAuditFirmRequestId(AuditFirmRequestId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpGet]
        [Route("GetAuditFirmRequestApprovalsByAuditFirmRequestIdWithLatestVersion/{AuditFirmRequestId}")]
        public IActionResult GetAuditFirmRequestApprovalsByAuditFirmRequestIdWithLatestVersion(int AuditFirmRequestId)
        {
            try
            {
                return Ok(_tandFAdminRepository.GetAuditFirmRequestApprovalsByAuditFirmRequestIdWithLatestVersion(AuditFirmRequestId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditFirmRequestApprovalsByApprovalUserId/{ApprovalUserId}")]
        public IActionResult GetAuditFirmRequestApprovalsByApprovalUserId(string ApprovalUserId)
        {
            try
            {
                return Ok(_tandFAdminRepository.GetAuditFirmRequestApprovalsByApprovalUserId(ApprovalUserId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpPost]
        [Route("CreateAuditFirmDetails")]
        public IActionResult CreateAuditFirmDetails([FromBody] AuditFirmDetailDto auditFirmDetailDto)
        {
            try
            {
                return Ok(_tandFAdminRepository.CreateAuditFirmDetails(auditFirmDetailDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }



        [HttpPost]
        [Route("UpdateAuditFirmDetails")]
        public IActionResult UpdateAuditFirmDetails([FromBody] AuditFirmDetailDto auditFirmDetailDto)
        {
            try
            {
                var response = _tandFAdminRepository.UpdateAuditFirmDetails(auditFirmDetailDto);
                return StatusCode(response.ResponseCode, response);
                //return Ok(_tandFAdminRepository.UpdateAuditFirmDetails(auditFirmDetailDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAllAuditFirmDetails")]
        public IActionResult GetAllAuditFirmDetails()
        {
            try
            {
                var response = _tandFAdminRepository.GetAllAuditFirmDetails();
                return StatusCode(response.ResponseCode, response);
                //return Ok(_tandFAdminRepository.GetAllAuditFirmDetails());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpGet]
        [Route("GetAllAuditFirmDetailsWithLatestVersion")]
        public IActionResult GetAllAuditFirmDetailsWithLatestVersion()
        {
            try
            {
                return Ok(_tandFAdminRepository.GetAllAuditFirmDetailsWithLatestVersion());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditFirmDetailsById/{Id}")]
        public IActionResult GetAuditFirmDetailsById(int Id)
        {
            try
            {
                var response = _tandFAdminRepository.GetAuditFirmDetailsById(Id);
                return StatusCode(response.ResponseCode, response);
                //return Ok(_tandFAdminRepository.GetAuditFirmDetailsById(Id));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditFirmDetailsByUserId/{UserId}/{FirmCode}")]
        public IActionResult GetAuditFirmDetailsByUserId(string UserId, string FirmCode)
        {
            try
            {
                var response = _tandFAdminRepository.GetAuditFirmDetailsByUserId(UserId, FirmCode);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditFirmDetailsByNetworkFirmId/{RegisterNo}")]
        public IActionResult GetAuditFirmDetailsByNetworkFirmId(string RegisterNo)
        {
            try
            {
                return Ok(_tandFAdminRepository.GetAuditFirmDetailsByRegisterNo(RegisterNo));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditFirmDetailsByCreatedUserId/{CreatedUserId}")]
        public IActionResult GetAuditFirmDetailsByCreatedUserId(string CreatedUserId)
        {
            try
            {
                return Ok(_tandFAdminRepository.GetAuditFirmDetailsByCreatedUserId(CreatedUserId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAllAuditAndNetworkFirmDetailsAfterApproval")]
        public IActionResult GetAllAuditAndNetworkFirmDetailsAfterApproval()
        {
            try
            {
                var response = _tandFAdminRepository.GetAllAuditAndNetworkFirmDetailsAfterApproval();
                return StatusCode(response.ResponseCode, response);
                // return Ok(_tandFAdminRepository.GetAllAuditAndNetworkFirmDetailsAfterApproval());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateAuditFirmService")]
        public IActionResult CreateAuditFirmService([FromBody] AuditFirmServiceDto auditFirmServiceDto)
        {
            try
            {
                return Ok(_tandFAdminRepository.CreateAuditFirmService(auditFirmServiceDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }



        [HttpPost]
        [Route("UpdateAuditFirmService")]
        public IActionResult UpdateAuditFirmService([FromBody] AuditFirmServiceDto auditFirmServiceDto)
        {
            try
            {
                return Ok(_tandFAdminRepository.UpdateAuditFirmService(auditFirmServiceDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditFirmServiceById/{Id}")]
        public IActionResult GetAuditFirmServiceById(int Id)
        {
            try
            {
                return Ok(_tandFAdminRepository.GetAuditFirmServiceById(Id));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpGet]
        [Route("GetAuditFirmServiceByAuditFirmDetailsId/{AuditFirmDetailsId}")]
        public IActionResult GetAuditFirmServiceByAuditFirmDetailsId(int AuditFirmDetailsId)
        {
            try
            {
                return Ok(_tandFAdminRepository.GetAuditFirmServiceByAuditFirmDetailsId(AuditFirmDetailsId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateAuditFirmBranch")]
        public IActionResult CreateAuditFirmBranch([FromBody] AuditFirmBranchDto auditFirmBranchDto)
        {
            try
            {
                return Ok(_tandFAdminRepository.CreateAuditFirmBranch(auditFirmBranchDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }



        [HttpPost]
        [Route("UpdateAuditFirmBranch")]
        public IActionResult UpdateAuditFirmBranch([FromBody] AuditFirmBranchDto auditFirmBranchDto)
        {
            try
            {
                return Ok(_tandFAdminRepository.UpdateAuditFirmBranch(auditFirmBranchDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }

        [HttpPost]
        [Route("UpdateAuditFirmBranchesBulk")]
        public IActionResult UpdateAuditFirmBranchesBulk([FromBody] AuditFirmBranchBulkUpdate auditFirmBranchBulkUpdate)
        {
            try
            {
                var response = _tandFAdminRepository.UpdateAuditFirmBranchBulk(auditFirmBranchBulkUpdate);
                return StatusCode(response.ResponseCode, response);
                //return Ok(_tandFAdminRepository.UpdateAuditFirmBranchBulk(auditFirmBranchBulkUpdate));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditFirmBranchById/{Id}")]
        public IActionResult GetAuditFirmBranchById(int Id)
        {
            try
            {
                return Ok(_tandFAdminRepository.GetAuditFirmBranchById(Id));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditFirmBranchByAuditFirmDetailsId/{AuditFirmDetailsId}")]
        public IActionResult GetAuditFirmBranchByAuditFirmDetailsId(int AuditFirmDetailsId)
        {
            try
            {
                return Ok(_tandFAdminRepository.GetAuditFirmBranchByAuditFirmDetailsId(AuditFirmDetailsId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateAuditFirmDetailsReapprovals")]
        public IActionResult CreateAuditFirmDetailsReapprovals([FromBody] AuditFirmDetailsReapprovalDto auditFirmDetailsReapprovalDto)
        {
            try
            {
                return Ok(_tandFAdminRepository.CreateAuditFirmDetailsReapprovals(auditFirmDetailsReapprovalDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }



        [HttpPost]
        [Route("UpdateAuditFirmDetailsReapprovals")]
        public IActionResult UpdateAuditFirmDetailsReapprovals([FromBody] AuditFirmDetailsReapprovalDto auditFirmDetailsReapprovalDto)
        {
            try
            {
                return Ok(_tandFAdminRepository.UpdateAuditFirmDetailsReapprovals(auditFirmDetailsReapprovalDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateAndUpdateAuditFirmServicesBulk")]
        public IActionResult CreateAndUpdateAuditFirmServicesBulk([FromBody] CreateAndUpdateAuditFirmBulk createAndUpdateAuditFirmBulk)
        {
            try
            {
                var response = _tandFAdminRepository.CreateAndUpdateAuditFirmServicesBulk(createAndUpdateAuditFirmBulk);
                return StatusCode(response.ResponseCode, response);
                // return Ok(_tandFAdminRepository.CreateAndUpdateAuditFirmServicesBulk(createAndUpdateAuditFirmBulk));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditFirmDetailsReapprovals/{AuditFirmDetailsId}")]
        public IActionResult GetAuditFirmDetailsReapprovals(int AuditFirmDetailsId)
        {
            try
            {
                return Ok(_tandFAdminRepository.GetAuditFirmDetailsReapprovals(AuditFirmDetailsId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateWorkList")]
        public IActionResult CreateWorkList([FromBody] WorkListDto workListDto)
        {
            try
            {
                return Ok(_tandFAdminRepository.CreateWorkList(workListDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }



        [HttpPost]
        [Route("UpdateWorkList")]
        public IActionResult UpdateWorkList([FromBody] WorkListDto workListDto)
        {
            try
            {
                return Ok(_tandFAdminRepository.UpdateWorkList(workListDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAllWorkList")]
        public IActionResult GetAllWorkList()
        {
            try
            {
                return Ok(_tandFAdminRepository.GetAllWorkList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpGet]
        [Route("GetWorkListsByOnboardingTypeId/{OnboardingTypeId}")]
        public IActionResult GetWorkListsByOnboardingTypeId(int OnboardingTypeId)
        {
            try
            {
                return Ok(_tandFAdminRepository.GetWorkListsByOnboardingTypeId(OnboardingTypeId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpGet]
        [Route("GetWorkListsByOnboardingId/{OnboardingId}")]
        public IActionResult GetWorkListsByOnboardingId(int OnboardingId)
        {
            try
            {
                return Ok(_tandFAdminRepository.GetWorkListsByOnboardingId(OnboardingId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetWorkListsApprovalUserId/{ApprovalUserId}")]
        public IActionResult GetWorkListsApprovalUserId(int ApprovalUserId)
        {
            try
            {
                return Ok(_tandFAdminRepository.GetWorkListsApprovalUserId(ApprovalUserId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetWorkListsApprovalStatusId/{ApprovalStatusId}")]
        public IActionResult GetWorkListsApprovalStatusId(int ApprovalStatusId)
        {
            try
            {
                return Ok(_tandFAdminRepository.GetWorkListsApprovalStatusId(ApprovalStatusId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditFirmClientdetailsByFirmId")]
        public IActionResult GetAuditFirmClientdetailsById(int firmID)
        {
            try
            {
                return Ok(_tandFAdminRepository.GetAuditFirmClientDetailsbyFirmId(firmID));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpGet]
        [Route("CheckIsRegistrationNumberValid")]
        public IActionResult CheckIsRegistrationNumberValid(string RegistrationNumber, int Id)
        {
            try
            {
                var response = _tandFAdminRepository.CheckIsRegistrationNumberValid(RegistrationNumber, Id);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateAuditFirmDetailsReapprovalWorklist")]
        public IActionResult CreateAuditFirmDetailsReapprovalWorklist(AuditFirmReapprovalWorklistdto auditFirmReapproval)
        {
            try
            {
                var response = _tandFAdminRepository.CreateAuditFirmDetailsReapprovalWorklist(auditFirmReapproval);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("AuditFirmService")]
        public IActionResult GetAuditFirmService(int AuditFirmId)
        {
            try
            {
                var response = _tandFAdminRepository.GetAuditFirmService(AuditFirmId);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetUserDetailsByPlanChangeRequestById")]
        public IActionResult GetUserDetailsByPlanChangeRequestById(int Id)
        {
            try
            {
                var response = _tandFAdminRepository.GetUserDetailsByPlanChangeRequestId(Id);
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

