using ADATAuditProcessApp.Repository.Definitions;
using ADATAuditProcessApp.Helpers;
using Microsoft.AspNetCore.Mvc;
using ADAT.Domain.DBModels;
using ADAT.Application.APIModels;

namespace ADATAuditProcessApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuditClientOnBoardingController : ControllerBase
    {
        private readonly IAuditClientOnBoardingRepository auditClientOnBoardingRepository;
        private readonly APIErrorHelper _aPIErrorHelper;
        public AuditClientOnBoardingController(IAuditClientOnBoardingRepository auditClientOnBoardingRepository
            , APIErrorHelper aPIErrorHelper)
        {
            _aPIErrorHelper = aPIErrorHelper;
            this.auditClientOnBoardingRepository = auditClientOnBoardingRepository ??
                throw new ArgumentNullException(nameof(auditClientOnBoardingRepository));
        }


        [HttpPost]
        [Route("CreateOrUpdateAuditFirmClientDetail")]
        public IActionResult CreateAuditFirmClientDetail([FromBody] AuditFirmClientDetailsWithEmailDto auditFirmClientDetailsWithEmailDto)
        {
            try
            {
                var response = this.auditClientOnBoardingRepository.CreateAuditFirmClientDetail(auditFirmClientDetailsWithEmailDto);
                return StatusCode(response.ResponseCode, response);

                //return Ok(this.auditClientOnBoardingRepository.CreateAuditFirmClientDetail(auditFirmClientDetailsWithEmailDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateAuditFirmClientDetailsApproval")]
        public IActionResult CreateAuditFirmClientDetailsApproval([FromBody] AuditFirmClientDetailsApprovalWithEmailDto auditFirmClientDetailsApprovalDto)
        {
            try
            {
                var response = this.auditClientOnBoardingRepository.CreateAuditFirmClientDetailsApproval(auditFirmClientDetailsApprovalDto);
                return StatusCode(response.ResponseCode, response);

                // return Ok(this.auditClientOnBoardingRepository.CreateAuditFirmClientDetailsApproval(auditFirmClientDetailsApprovalDto));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
       
        [HttpPost]
        [Route("UpdateAuditFirmClientDetails")]
        public IActionResult UpdateAuditFirmClientDetails(AuditFirmClientDetailsWithApproval auditFirmClientDetailsWithApproval)
        {
            try
            {
                var response = this.auditClientOnBoardingRepository.UpdateAuditFirmClientDetails(auditFirmClientDetailsWithApproval);
                return StatusCode(response.ResponseCode, response);


               // return Ok(this.auditClientOnBoardingRepository.UpdateAuditFirmClientDetails(auditFirmClientDetailsWithApproval));


            }

            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("ValidateClientAcronym")]
        public IActionResult ValidateClientAcronym(string ClientAcronym,int firmDetailsId, int Id)
        {
            try
            {
                var response = this.auditClientOnBoardingRepository.ValidateClientAcronym(ClientAcronym, firmDetailsId,Id);

                return StatusCode(response.ResponseCode, response);

                //return Ok(this.auditClientOnBoardingRepository.ValidateClientAcronym(ClientAcronym, firmDetailsId));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAllAuditFirmClientDetail")]
        public IActionResult GetAllAuditFirmClientDetail()
        {
            try
            {

                return Ok(this.auditClientOnBoardingRepository.GetAllAuditFirmClientDetail());


            }

            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditFirmClientDetailByClientCode/{ClientCode}")]
        public IActionResult GetAuditFirmClientDetailByClientCode(int ClientCode)
        {
            try
            {
                var response = this.auditClientOnBoardingRepository.GetAuditFirmClientDetailByClientCode(ClientCode);
                return StatusCode(response.ResponseCode, response);
               // return Ok(this.auditClientOnBoardingRepository.GetAuditFirmClientDetailByClientCode(ClientCode));


            }

            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpGet]
        [Route("GetAuditFirmClientDetailByUrlId/{UrlId}")]
        public IActionResult GetAuditFirmClientDetailByUrlId(string UrlId)
        {
            try
            {
                var response =this.auditClientOnBoardingRepository .GetAuditFirmClientDetailByUrlId(UrlId);
                return StatusCode(response.ResponseCode, response);

              //  return Ok(this.auditClientOnBoardingRepository.GetAuditFirmClientDetailByUrlId(UrlId));


            }

            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditFirmClientDetailByFirmRegistrationNumber/{FirmRegistrationNumber}")]
        public IActionResult GetAuditFirmClientDetailByFirmRegistrationNumber(string FirmRegistrationNumber)
        {
            try
            {
                return Ok(this.auditClientOnBoardingRepository.GetAuditFirmClientDetailByFirmRegistrationNumber(FirmRegistrationNumber));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetClientDetailsByAuditFirmDetailsId/{AuditFirmDetailsId}")]
        public IActionResult GetClientDetailsByAuditFirmDetailsId(int AuditFirmDetailsId)
        {
            try
            {
                return Ok(this.auditClientOnBoardingRepository.GetClientDetailsByAuditFirmDetailsId(AuditFirmDetailsId));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditFirmClientDetailByApprovalStatusId/{ApprovalStatusId}")]
        public IActionResult GetAuditFirmClientDetailByApprovalStatusId(int ApprovalStatusId)
        {
            try
            {
                return Ok(this.auditClientOnBoardingRepository.GetAuditFirmClientDetailByApprovalStatusId(ApprovalStatusId));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAuditFirmClientDetailByClientStatusId/{ClientStatusId}")]
        public IActionResult GetAuditFirmClientDetailByClientStatusId(int ClientStatusId)
        {
            try
            {
                return Ok(this.auditClientOnBoardingRepository.GetAuditFirmClientDetailByClientStatusId(ClientStatusId));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        //[HttpGet]
        //[Route("GetAuditClientOnBoardingById/{Id}")]
        //public IActionResult GetAuditClientOnBoardingById(int Id)
        //{
        //    try
        //    {
        //        return Ok(this.auditClientOnBoardingRepository.GetAuditClientOnBoardingRequestById(Id));


        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        //[HttpDelete]
        //[Route("DeleteAuditClientOnBoarding/{Id}")]
        //public IActionResult DeleteAuditClientOnBoarding(int Id)
        //{
        //    try
        //    {
        //        this.auditClientOnBoardingRepository.DeleteAuditClientOnBoardingRequest(Id);
        //        return Ok();


        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        //[HttpPost]
        //[Route("CreateAuditClientOnBoardingApproval")]
        //public IActionResult CreateAuditClientOnBoardingApproval([FromBody]AuditClientOnboardingApprovalDto auditClientOnboardingApprovalDto)
        //{
        //    try
        //    {
        //        return Ok(this.auditClientOnBoardingRepository.CreateAuditClientOnBoardingRequestApprovals(auditClientOnboardingApprovalDto));

        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        [HttpPost]
        [Route("CreateAuditFirmClientDetailsSecondaryIndustries")]
        public IActionResult CreateAuditFirmClientDetailsSecondaryIndustries([FromBody] AuditFirmClientDetailsSecondaryIndustriesDto auditFirmClientDetailsSecondaryIndustriesDto)
        {
            try
            {
                return Ok(this.auditClientOnBoardingRepository.CreateAuditFirmClientDetailsSecondaryIndustries(auditFirmClientDetailsSecondaryIndustriesDto));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                return BadRequest();
            }
        }

        [HttpGet]
        [Route("GetAllAuditFirmClientDetailsSecondaryIndustries")]
        public IActionResult GetAllAuditFirmClientDetailsSecondaryIndustries()
        {
            try
            {
                return Ok(this.auditClientOnBoardingRepository.GetAllAuditFirmClientDetailsSecondaryIndustries());


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateAuditFirmClientStatus")]
        public IActionResult CreateAuditFirmClientStatus([FromBody] MasterAuditFirmClientStatus masterAuditFirmClientStatus)
        {
            try
            {
                return Ok(this.auditClientOnBoardingRepository.CreateMasterAuditFirmClientStatus(masterAuditFirmClientStatus));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPut]
        [Route("UpdateAuditFirmClientStatus")]
        public IActionResult UpdateAuditFirmClientStatus([FromBody] MasterAuditFirmClientStatus masterAuditFirmClientStatus)
        {
            try
            {
                return Ok(this.auditClientOnBoardingRepository.UpdateMasterAuditFirmClientStatus(masterAuditFirmClientStatus));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpGet]
        [Route("GetAllAuditFirmClientStatus")]
        public IActionResult GetAllAuditFirmClientStatus()
        {
            try
            {
                var response = this.auditClientOnBoardingRepository.GetAllAuditFirmClientStatus();
                return StatusCode(response.ResponseCode, response);
                //return Ok(this.auditClientOnBoardingRepository.GetAllAuditFirmClientStatus());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }

        [HttpGet]
        [Route("GenerateClientCodeForAFClient")]
        public IActionResult GenerateClientCodeForAFClient()
        {
            try
            {
                var response = this.auditClientOnBoardingRepository.GenerateClientCodeForAFClient();
                return StatusCode(response.ResponseCode, response);

              //  return Ok(this.auditClientOnBoardingRepository.GenerateClientCodeForAFClient());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }


        [HttpGet]
        [Route("AuditFirmClientDetailsByEngagementDetailsId/{EngagementDetailId}")]
        public IActionResult GetAuditFirmClientDetailsByEngagementDetailsId(int EngagementDetailId)
        {
            try
            {
                var response = this.auditClientOnBoardingRepository.GetAuditFirmClientDetailsByEngagementDetailsId(EngagementDetailId);
                return StatusCode(response.ResponseCode, response);
              
            }

            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }



        [HttpPost]
        [Route("ClientDetailsAfterApproval")]
        public IActionResult UpdateclientDetailsAfterApproval([FromBody] AuditFirmClientDetailsWithApproval auditFirmClientDetails)
        {
            try
            {
                var response = this.auditClientOnBoardingRepository.UpdateclientDetailsAfterApproval(auditFirmClientDetails);
                return StatusCode(response.ResponseCode, response);

              
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("ValidateClientPAN")]
        public IActionResult ValidateClientPAN(string Pan, int firmDetailsId,int Id)
        {
            try
            {
                var response = this.auditClientOnBoardingRepository.ValidateClientPAN(Pan, firmDetailsId,Id);

                return StatusCode(response.ResponseCode, response);

                //return Ok(this.auditClientOnBoardingRepository.ValidateClientAcronym(ClientAcronym, firmDetailsId));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("ValidateClientGSTN")]
        public IActionResult ValidateClientGSTN(string GSTN, int firmDetailsId, int Id)
        {
            try
            {
                var response = this.auditClientOnBoardingRepository.ValidateClientGSTN(GSTN, firmDetailsId,Id);

                return StatusCode(response.ResponseCode, response);

                //return Ok(this.auditClientOnBoardingRepository.ValidateClientAcronym(ClientAcronym, firmDetailsId));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpGet]
        [Route("ValidateClientRegisterNumber")]
        public IActionResult ValidateClientRegisterNumber(string RegNum, int firmDetailsId, int Id)
        {
            try
            {
                var response = this.auditClientOnBoardingRepository.ValidateClientRegisterNumber(RegNum, firmDetailsId, Id);

                return StatusCode(response.ResponseCode, response);

                //return Ok(this.auditClientOnBoardingRepository.ValidateClientAcronym(ClientAcronym, firmDetailsId));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPut]
        [Route("AuditFirmClientSetUp")]
        public IActionResult UpdateAuditFirmClientSetUp([FromBody] UpdateAFClientSetUpRequestDto request)
        {
            try
            {
                return Ok(this.auditClientOnBoardingRepository.UpdateAuditFirmClientSetUp(request));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


    }
}
