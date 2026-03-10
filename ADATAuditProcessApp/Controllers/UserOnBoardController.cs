using ADATAuditProcessApp.Repository.Definitions;
using ADATAuditProcessApp.Helpers;
using Microsoft.AspNetCore.Mvc;
using ADAT.Application.APIModels;
using ADAT.Application.APIModels.UserOnboarding;

namespace ADATAuditProcessApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //public class UserOnBoardController : ControllerBase
    //{
    //    private readonly IUserOnBoardRepository _userOnBoardRepository;
    //    private readonly APIErrorHelper _aPIErrorHelper;
    //    public UserOnBoardController(IUserOnBoardRepository userOnBoardRepository, APIErrorHelper aPIErrorHelper)
    //    {
    //        _aPIErrorHelper = aPIErrorHelper;
    //        _userOnBoardRepository = userOnBoardRepository ??
    //            throw new ArgumentNullException(nameof(_userOnBoardRepository));
    //    }

    //    [HttpPost]
    //    [Route("CreateUserDetails")]
    //    public IActionResult CreateUserDetails([FromBody] List<UserDetailDto> userDetailDtos)
    //    {
    //        try
    //        {
    //            var response = _userOnBoardRepository.CreateUserDetails(userDetailDtos);
    //            return StatusCode(response.ResponseCode, response);

    //            //var _response = _userOnBoardRepository.CreateUserDetails(userDetailDtos);
    //            //return (IActionResult)_response;

    //        }
    //        catch (Exception ex)
    //        {
    //            _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //            throw;
    //        }
    //    }

    //    [HttpPost]
    //    [Route("UpdateUserDetails")]
    //    public IActionResult UpdateUserDetails([FromBody] UserDetailDto userDetailDto)
    //    {
    //        try
    //        {
    //            return Ok(_userOnBoardRepository.UpdateUserDetails(userDetailDto));

    //        }
    //        catch (Exception ex)
    //        {
    //            _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //            throw;
    //        }
    //    }

    //    [HttpGet]
    //    [Route("GetUserDetails")]
    //    public IActionResult GetUserDetails()
    //    {
    //        try
    //        {
    //            var response = _userOnBoardRepository.GetUserDetails();
    //            return StatusCode(response.ResponseCode, response);


    //           // return Ok(_userOnBoardRepository.GetUserDetails());

    //        }
    //        catch (Exception ex)
    //        {
    //            _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //            throw;
    //        }
    //    }

    //    [HttpGet]
    //    [Route("ValidateUserInitials")]
    //    public IActionResult ValidateUserInitials(string UserInitial,int firmId)
    //    {
    //        try
    //        {
    //            var response = _userOnBoardRepository.ValidateUserInitials(UserInitial, firmId); 
    //            return StatusCode(response.ResponseCode, response);

    //           // return Ok(_userOnBoardRepository.ValidateUserInitials(UserInitial, firmId));

    //        }
    //        catch (Exception ex)
    //        {
    //            _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //            throw;
    //        }
    //    }

    //    //[HttpGet]
    //    //[Route("GetUserDetailsByFirmRegisterNoAndNetworkRegisterNo/{firmRegisterNo}/{networkRegisterNo}")]
    //    //public IActionResult GetUserDetailsByFirmRegisterNoAndNetworkRegisterNo(string firmRegisterNo, string networkRegisterNo)
    //    //{
    //    //    try
    //    //    {
    //    //        return Ok(_userOnBoardRepository.GetUserDetailsByFirmRegisterNoAndNetworkRegisterNo(firmRegisterNo, networkRegisterNo));

    //    //    }
    //    //    catch (Exception ex)
    //    //    {
    //    //        _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //    //        throw;
    //    //    }
    //    //}


    //    //[HttpGet]
    //    //[Route("GetUserDetailsByFirmRegisterNo/{firmRegisterNo}")]
    //    //public IActionResult GetUserDetailsByFirmRegisterNo(string firmRegisterNo)
    //    //{
    //    //    try
    //    //    {
    //    //        return Ok(_userOnBoardRepository.GetUserDetailsByFirmRegisterNo(firmRegisterNo));

    //    //    }
    //    //    catch (Exception ex)
    //    //    {
    //    //        _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //    //        throw;
    //    //    }
    //    //}

    //    //[HttpGet]
    //    //[Route("GetUserDetailsByNetworkRegisterNo/{networkRegisterNo}")]
    //    //public IActionResult GetUserDetailsByNetworkRegisterNo(string networkRegisterNo)
    //    //{
    //    //    try
    //    //    {
    //    //        return Ok(_userOnBoardRepository.GetUserDetailsByNetworkRegisterNo(networkRegisterNo));

    //    //    }
    //    //    catch (Exception ex)
    //    //    {
    //    //        _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //    //        throw;
    //    //    }
    //    //}

    //    //[HttpGet]
    //    //[Route("GetUserDetailsByUserMailId/{userMailId}")]
    //    //public IActionResult GetUserDetailsByUserMailId(string userMailId)
    //    //{
    //    //    try
    //    //    {
    //    //        return Ok(_userOnBoardRepository.GetUserDetailsByUserMailId(userMailId));

    //    //    }
    //    //    catch (Exception ex)
    //    //    {
    //    //        _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //    //        throw;
    //    //    }
    //    //}

    //    //[HttpGet]
    //    //[Route("GetUserDetailsByApprovalStatusId/{approvalStatusId}")]
    //    //public IActionResult GetUserDetailsByApprovalStatusId(int approvalStatusId)
    //    //{
    //    //    try
    //    //    {
    //    //        return Ok(_userOnBoardRepository.GetUserDetailsByApprovalStatusId(approvalStatusId));

    //    //    }
    //    //    catch (Exception ex)
    //    //    {
    //    //        _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //    //        throw;
    //    //    }
    //    //}

    //    [HttpGet]
    //    [Route("GetUserDetailsByAuditFirmDetailsId/{auditFirmDetailsId}")]
    //    public IActionResult GetUserDetailsByAuditFirmDetailsId(int auditFirmDetailsId)
    //    {
    //        try
    //        {
    //            var response = _userOnBoardRepository.GetUserDetailsByAuditFirmDetailsId(auditFirmDetailsId);
    //            return StatusCode(response.ResponseCode, response);

    //            // return Ok(_userOnBoardRepository.GetUserDetailsByAuditFirmDetailsId(auditFirmDetailsId));

    //        }
    //        catch (Exception ex)
    //        {
    //            _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //            throw;
    //        }
    //    }

    //    //[HttpGet]
    //    //[Route("GetUserDetailsByApproverId/{approverId}")]
    //    //public IActionResult GetUserDetailsByApproverId(string approverId)
    //    //{
    //    //    try
    //    //    {
    //    //        return Ok(_userOnBoardRepository.GetUserDetailsByApproverId(approverId));

    //    //    }
    //    //    catch (Exception ex)
    //    //    {
    //    //        _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //    //        throw;
    //    //    }
    //    //}

    //    [HttpGet]
    //    [Route("GetRequestSentAndReceivedUserDetails/{userMailId}")]
    //    public IActionResult GetRequestSentAndReceivedUserDetails(string userMailId)
    //    {
    //        try
    //        {
    //            return Ok(_userOnBoardRepository.GetRequestSentAndReceivedUserDetails(userMailId));

    //        }
    //        catch (Exception ex)
    //        {
    //            _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //            throw;
    //        }
    //    }

    //    [HttpGet]
    //    [Route("GetUserApproverDetails")]
    //    public IActionResult GetUserApproverDetails()
    //    {
    //        try
    //        {
    //            var response = _userOnBoardRepository.GetUserApproverDetails();
    //            return StatusCode(response.ResponseCode, response);


    //            // return Ok(_userOnBoardRepository.GetUserApproverDetails());

    //        }
    //        catch (Exception ex)
    //        {
    //            _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //            throw;
    //        }
    //    }

    //    [HttpGet]
    //    [Route("GetUserPersonaMenuMapping/{EmailId}")]
    //    public IActionResult GetUserPersonaMenuMapping(string EmailId)
    //    {
    //        try
    //        {
    //            return Ok(_userOnBoardRepository.GetUserPersonaMenuMappingDto(EmailId));

    //        }
    //        catch (Exception ex)
    //        {
    //            _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //            throw;
    //        }
    //    }

    //    [HttpGet]
    //    [Route("GetPrivilegesFromDesignation/{designationId}")]
    //    public IActionResult GetPrivilegesFromDesignation(int designationId)
    //    {
    //        try
    //        {
    //            var response = _userOnBoardRepository.GetPrivilegesFromDesignation(designationId);
    //            return StatusCode(response.ResponseCode, response);
    //            // return Ok(_userOnBoardRepository.GetPrivilegesFromDesignation(designationId));

    //        }
    //        catch (Exception ex)
    //        {
    //            _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //            throw;
    //        }
    //    }


    //    [HttpGet]
    //    [Route("GetApproverForUserOnboarding/{FirmId}")]
    //    public IActionResult GetApproverForUserOnboarding(int FirmId)
    //    {
    //        try
    //        {
    //            var response = _userOnBoardRepository.GetApproverForUserOnboarding(FirmId);
    //            return StatusCode(response.ResponseCode, response);
    //            //return Ok(_userOnBoardRepository.GetApproverForUserOnboarding(FirmId));

    //        }
    //        catch (Exception ex)
    //        {
    //            _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //            throw;
    //        }
    //    }

    //    [HttpGet]
    //    [Route("GetApprovalPartnersForClient/{AuditFirmDetailsId}")]
    //    public IActionResult GetApprovalPartnersForClient(int AuditFirmDetailsId)
    //    {
    //        try
    //        {
    //            var response = _userOnBoardRepository.GetApprovalPartnersForClient(AuditFirmDetailsId);
    //            return StatusCode(response.ResponseCode, response);

    //           // return Ok(_userOnBoardRepository.GetApprovalPartnersForClient(AuditFirmDetailsId));

    //        }
    //        catch (Exception ex)
    //        {
    //            _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //            throw;
    //        }
    //    }

    //    [HttpGet]
    //    [Route("GetUserRequestWorklistByRequestId/{RequestId}")]
    //    public IActionResult GetUserRequestWorklistByRequestId(string RequestId)
    //    {
    //        try
    //        {
    //            var response = _userOnBoardRepository.GetUserRequestWorklistByRequestId(RequestId);
    //            return StatusCode(response.ResponseCode, response);
    //            //return Ok(_userOnBoardRepository.GetUserRequestWorklistByRequestId(RequestId));

    //        }
    //        catch (Exception ex)
    //        {
    //            _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //            throw;
    //        }
    //    }



    //    [HttpPost]
    //    [Route("IsvalidExcelForCreateUserRequestBulk")]
    //    public IActionResult IsvalidExcelForCreateUserRequestBulk(base64Dto base64String,int firmId)
    //    {
    //        try
    //        {
    //            var response = _userOnBoardRepository.IsvalidExcelForCreateUserRequestBulk(base64String, firmId);
    //            return StatusCode(response.ResponseCode, response);

    //           // return Ok(_userOnBoardRepository.IsvalidExcelForCreateUserRequestBulk(base64String,firmId));

    //        }
    //        catch (Exception ex)
    //        {
    //            _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //            throw;
    //        }
    //    }

    //    [HttpPost]
    //    [Route("CreateUserRequestBulk")]
    //    public IActionResult CreateUserRequestBulk(CreateUserRequestBulkWithEmailNotification userRequestBulkWithEmailNotification)
    //    {
    //        try
    //        {

    //            return Ok(_userOnBoardRepository.CreateUserRequestBulk(userRequestBulkWithEmailNotification));

    //        }
    //        catch (Exception ex)
    //        {
    //            _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //            throw;
    //        }
    //    }

    //    [HttpPost]
    //    [Route("CreateUserRequestApprovalBulk")]
    //    public IActionResult CreateUserRequestApprovalBulk(CreateUserRequestApprovalBulkWithEmailNotification userRequestApprovalBulkWithEmailNotification)
    //    {
    //        try
    //        {
    //            var response = _userOnBoardRepository.CreateUserRequestApprovalBulk(userRequestApprovalBulkWithEmailNotification); ;
    //            return StatusCode(response.ResponseCode, response);

    //           // return Ok(_userOnBoardRepository.CreateUserRequestApprovalBulk(userRequestApprovalBulkWithEmailNotification));
    //        }
    //        catch (Exception ex)
    //        {
    //            _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //            throw;
    //        }
    //    }  

    //    [HttpPut]
    //    [Route("UpdateUserRequestBulk")]
    //    public IActionResult UpdateUserRequestBulk(UpdateUserRequestWithEmailNotification userRequestWithEmailNotification)
    //    {
    //        try

    //        {
    //            var response = _userOnBoardRepository.UpdateUserRequestBulk(userRequestWithEmailNotification);
    //            return StatusCode(response.ResponseCode, response);
    //            // return Ok(_userOnBoardRepository.UpdateUserRequestBulk(userRequestWithEmailNotification));
    //        }
    //        catch (Exception ex)
    //        {
    //            _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //            throw;
    //        }
    //    }



    //    [HttpGet]
    //    [Route("GetUsersByFirmId/{FirmId}")]
    //    public IActionResult GetUsersByFirmId(int FirmId)
    //    {
    //        try
    //        {
    //            var response = _userOnBoardRepository.GetUsersByFirmId(FirmId);
    //            return StatusCode(response.ResponseCode, response);
    //            // return Ok(_userOnBoardRepository.GetUsersByFirmId(FirmId));

    //        }
    //        catch (Exception ex)
    //        {
    //            _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
    //            throw;
    //        }
    //    }
    public class UserOnBoardController : ControllerBase
    {
        private readonly IUserOnBoardRepository _userOnBoardRepository;
        private readonly APIErrorHelper _aPIErrorHelper;
        public UserOnBoardController(IUserOnBoardRepository userOnBoardRepository, APIErrorHelper aPIErrorHelper)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _userOnBoardRepository = userOnBoardRepository ??
                throw new ArgumentNullException(nameof(_userOnBoardRepository));
        }

        [HttpPost]
        [Route("CreateUserDetails")]
        public IActionResult CreateUserDetails([FromBody] List<UserDetailDto> userDetailDtos)
        {
            try
            {
                var response = _userOnBoardRepository.CreateUserDetails(userDetailDtos);
                return StatusCode(response.ResponseCode, response);

                //var _response = _userOnBoardRepository.CreateUserDetails(userDetailDtos);
                //return (IActionResult)_response;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("UpdateUserDetails")]
        public IActionResult UpdateUserDetails([FromBody] UserDetailDto userDetailDto)
        {
            try
            {
                return Ok(_userOnBoardRepository.UpdateUserDetails(userDetailDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetUserDetails")]
        public IActionResult GetUserDetails()
        {
            try
            {
                var response = _userOnBoardRepository.GetUserDetails();
                return StatusCode(response.ResponseCode, response);


                // return Ok(_userOnBoardRepository.GetUserDetails());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("ValidateUserInitials")]
        public IActionResult ValidateUserInitials(string UserInitial, int firmId)
        {
            try
            {
                var response = _userOnBoardRepository.ValidateUserInitials(UserInitial, firmId);
                return StatusCode(response.ResponseCode, response);

                // return Ok(_userOnBoardRepository.ValidateUserInitials(UserInitial, firmId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        //[HttpGet]
        //[Route("GetUserDetailsByFirmRegisterNoAndNetworkRegisterNo/{firmRegisterNo}/{networkRegisterNo}")]
        //public IActionResult GetUserDetailsByFirmRegisterNoAndNetworkRegisterNo(string firmRegisterNo, string networkRegisterNo)
        //{
        //    try
        //    {
        //        return Ok(_userOnBoardRepository.GetUserDetailsByFirmRegisterNoAndNetworkRegisterNo(firmRegisterNo, networkRegisterNo));

        //    }
        //    catch (Exception ex)
        //    {
        //        _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
        //        throw;
        //    }
        //}


        //[HttpGet]
        //[Route("GetUserDetailsByFirmRegisterNo/{firmRegisterNo}")]
        //public IActionResult GetUserDetailsByFirmRegisterNo(string firmRegisterNo)
        //{
        //    try
        //    {
        //        return Ok(_userOnBoardRepository.GetUserDetailsByFirmRegisterNo(firmRegisterNo));

        //    }
        //    catch (Exception ex)
        //    {
        //        _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
        //        throw;
        //    }
        //}

        //[HttpGet]
        //[Route("GetUserDetailsByNetworkRegisterNo/{networkRegisterNo}")]
        //public IActionResult GetUserDetailsByNetworkRegisterNo(string networkRegisterNo)
        //{
        //    try
        //    {
        //        return Ok(_userOnBoardRepository.GetUserDetailsByNetworkRegisterNo(networkRegisterNo));

        //    }
        //    catch (Exception ex)
        //    {
        //        _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
        //        throw;
        //    }
        //}

        //[HttpGet]
        //[Route("GetUserDetailsByUserMailId/{userMailId}")]
        //public IActionResult GetUserDetailsByUserMailId(string userMailId)
        //{
        //    try
        //    {
        //        return Ok(_userOnBoardRepository.GetUserDetailsByUserMailId(userMailId));

        //    }
        //    catch (Exception ex)
        //    {
        //        _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
        //        throw;
        //    }
        //}

        //[HttpGet]
        //[Route("GetUserDetailsByApprovalStatusId/{approvalStatusId}")]
        //public IActionResult GetUserDetailsByApprovalStatusId(int approvalStatusId)
        //{
        //    try
        //    {
        //        return Ok(_userOnBoardRepository.GetUserDetailsByApprovalStatusId(approvalStatusId));

        //    }
        //    catch (Exception ex)
        //    {
        //        _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
        //        throw;
        //    }
        //}

        [HttpGet]
        [Route("GetUserDetailsByAuditFirmDetailsId/{auditFirmDetailsId}")]
        public IActionResult GetUserDetailsByAuditFirmDetailsId(int auditFirmDetailsId)
        {
            try
            {
                var response = _userOnBoardRepository.GetUserDetailsByAuditFirmDetailsId(auditFirmDetailsId);
                return StatusCode(response.ResponseCode, response);

                // return Ok(_userOnBoardRepository.GetUserDetailsByAuditFirmDetailsId(auditFirmDetailsId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        //[HttpGet]
        //[Route("GetUserDetailsByApproverId/{approverId}")]
        //public IActionResult GetUserDetailsByApproverId(string approverId)
        //{
        //    try
        //    {
        //        return Ok(_userOnBoardRepository.GetUserDetailsByApproverId(approverId));

        //    }
        //    catch (Exception ex)
        //    {
        //        _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
        //        throw;
        //    }
        //}

        [HttpGet]
        [Route("GetRequestSentAndReceivedUserDetails/{userMailId}")]
        public IActionResult GetRequestSentAndReceivedUserDetails(string userMailId)
        {
            try
            {
                return Ok(_userOnBoardRepository.GetRequestSentAndReceivedUserDetails(userMailId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetUserApproverDetails")]
        public IActionResult GetUserApproverDetails(int firmId)
        {
            try
            {
                var response = _userOnBoardRepository.GetUserApproverDetails(firmId);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetUserPersonaMenuMapping/{EmailId}")]
        public IActionResult GetUserPersonaMenuMapping(string EmailId)
        {
            try
            {
                return Ok(_userOnBoardRepository.GetUserPersonaMenuMappingDto(EmailId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetPrivilegesFromDesignation/{designationId}")]
        public IActionResult GetPrivilegesFromDesignation(int designationId)
        {
            try
            {
                var response = _userOnBoardRepository.GetPrivilegesFromDesignation(designationId);
                return StatusCode(response.ResponseCode, response);
                // return Ok(_userOnBoardRepository.GetPrivilegesFromDesignation(designationId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpGet]
        [Route("GetApproverForUserOnboarding/{FirmId}")]
        public IActionResult GetApproverForUserOnboarding(int FirmId)
        {
            try
            {
                var response = _userOnBoardRepository.GetApproverForUserOnboarding(FirmId);
                return StatusCode(response.ResponseCode, response);
                //return Ok(_userOnBoardRepository.GetApproverForUserOnboarding(FirmId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetApprovalPartnersForClient/{AuditFirmDetailsId}")]
        public IActionResult GetApprovalPartnersForClient(int auditFirmDetailsId)
        {
            try
            {
                var response = _userOnBoardRepository.GetApprovalPartnersForClient(auditFirmDetailsId);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetUserRequestWorklistByRequestId/{RequestId}")]
        public IActionResult GetUserRequestWorklistByRequestId(string RequestId)
        {
            try
            {
                var response = _userOnBoardRepository.GetUserRequestWorklistByRequestId(RequestId);
                return StatusCode(response.ResponseCode, response);
                //return Ok(_userOnBoardRepository.GetUserRequestWorklistByRequestId(RequestId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }



        [HttpPost]
        [Route("IsvalidExcelForCreateUserRequestBulk")]
        public IActionResult IsvalidExcelForCreateUserRequestBulk(IFormFile file, int firmId)
        {
            try
            {
                base64Dto base64String = new base64Dto();
                var response = _userOnBoardRepository.IsvalidExcelForCreateUserRequestBulk(file , firmId);
                return StatusCode(response.ResponseCode, response);

                // return Ok(_userOnBoardRepository.IsvalidExcelForCreateUserRequestBulk(base64String,firmId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateUserRequestBulk")]
        public IActionResult CreateUserRequestBulk(CreateUserRequestBulkWithEmailNotification userRequestBulkWithEmailNotification)
        {
            try
            {

                return Ok(_userOnBoardRepository.CreateUserRequestBulk(userRequestBulkWithEmailNotification));


            }
            catch (Exception ex)
            {

                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                return BadRequest("User(s) already exists");
                throw;

            }
        }

        [HttpPost]
        [Route("CreateUserRequestApprovalBulk")]
        public IActionResult CreateUserRequestApprovalBulk(CreateUserRequestApprovalBulkWithEmailNotification userRequestApprovalBulkWithEmailNotification)
        {
            try
            {
                var response = _userOnBoardRepository.CreateUserRequestApprovalBulk(userRequestApprovalBulkWithEmailNotification); ;
                return StatusCode(response.ResponseCode, response);

                // return Ok(_userOnBoardRepository.CreateUserRequestApprovalBulk(userRequestApprovalBulkWithEmailNotification));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPut]
        [Route("UpdateUserRequestBulk")]
        public IActionResult UpdateUserRequestBulk(UpdateUserRequestWithEmailNotification userRequestWithEmailNotification)
        {
            try

            {
                var response = _userOnBoardRepository.UpdateUserRequestBulk(userRequestWithEmailNotification);
                return StatusCode(response.ResponseCode, response);
                // return Ok(_userOnBoardRepository.UpdateUserRequestBulk(userRequestWithEmailNotification));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }



        [HttpGet]
        [Route("GetUsersByFirmId/{FirmId}")]
        public IActionResult GetUsersByFirmId(int FirmId)
        {
            try
            {
                var response = _userOnBoardRepository.GetUsersByFirmId(FirmId);
                return StatusCode(response.ResponseCode, response);
                // return Ok(_userOnBoardRepository.GetUsersByFirmId(FirmId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpGet]
        [Route("GetActiveUsersDetailsByFirmId/{FirmId}")]
        public IActionResult GetActiveUsersDetailsByFirmId(int FirmId)
        {
            try
            {
                var response = _userOnBoardRepository.GetActiveUsersDetailsByFirmId(FirmId);
                return StatusCode(response.ResponseCode, response);
                // return Ok(_userOnBoardRepository.GetUsersByFirmId(FirmId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetAllUsersDetailsByFirmId/{FirmId}")]
        public IActionResult GetAllUsersDetailsByFirmId(int FirmId)
        {
            try
            {
                var response = _userOnBoardRepository.GetAllUsersDetailsByFirmId(FirmId);
                return StatusCode(response.ResponseCode, response);
                // return Ok(_userOnBoardRepository.GetUsersByFirmId(FirmId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpPost]
        [Route("CreateOrUpdatePlanChangeRequest")]
        public IActionResult CreateOrUpdatePlanChangeRequest(PlanChangeRequestDto planChangeRequestDto)
        {
            try
            {
                var response = _userOnBoardRepository.CreateOrUpdatePlanChangeRequest(planChangeRequestDto);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        //[HttpPost]
        //[Route("CreateOrUpdatePlanChangeRequestApproval")]
        //public IActionResult CreateOrUpdatePlanChangeRequestApproval(PlanChangeApprovalDto planChangeApprovalDto)
        //{
        //    try
        //    {
        //        var response = _userOnBoardRepository.CreateOrUpdatePlanChangeRequestApproval(planChangeApprovalDto);
        //        return StatusCode(response.ResponseCode, response);
        //    }
        //    catch (Exception ex)
        //    {
        //        _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
        //        throw;
        //    }
        //}

        [HttpPost]
        [Route("CreateOrUpdatePlanChangeRequestApproval")]
        public async Task<IActionResult> CreateOrUpdatePlanChangeRequestApprovalAsync(PlanChangeApprovalDto planChangeApprovalDto)
        {
            try
            {
                var response = await _userOnBoardRepository.CreateOrUpdatePlanChangeRequestApprovalAsync(planChangeApprovalDto);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpGet]
        [Route("GetActiveUsersDetailsAndMarkforChangesByFirmId/{FirmId}")]
        public IActionResult GetActiveUsersDetailsAndMarkforChangesByFirmId(int FirmId)
        {
            try
            {
                var response = _userOnBoardRepository.GetActiveUsersDetailsAndMarkforChangesByFirmId(FirmId);
                return StatusCode(response.ResponseCode, response);
                // return Ok(_userOnBoardRepository.GetUsersByFirmId(FirmId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpGet]
        [Route("GetUserDetailsByAuditFirmDetailsIdandPackDetails")]
        public IActionResult GetUserDetailsByAuditFirmDetailsIdandPackDetails(int FirmId, int PackId)
        {
            try
            {
                var response = _userOnBoardRepository.GetUserDetailsByAuditFirmDetailsIdandPackDetails(FirmId, PackId);
                return StatusCode(response.ResponseCode, response);
                // return Ok(_userOnBoardRepository.GetUsersByFirmId(FirmId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpGet]
        [Route("GetAllPlanchangeRequestApprovals")]
        public IActionResult GetAllPlanchangeRequestApprovals()
        {
            try
            {
                var response = _userOnBoardRepository.GetAllPlanchangeRequestApprovals();
                return StatusCode(response.ResponseCode, response);
                // return Ok(_userOnBoardRepository.GetUsersByFirmId(FirmId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpPost]
        [Route("UpdateUserRequestbyId")]
        public IActionResult UpdateUserRequestbyId([FromBody] UpdateUserRequestDto updateUserRequestDto)
        {
            try
            {
                var response = _userOnBoardRepository.UpdateUserRequestbyId(updateUserRequestDto);
                return StatusCode(response.ResponseCode, response);

                // return Ok(_userOnBoardRepository.UpdateUserRequestbyId(updateUserRequestDto));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpGet]
        [Route("ValidateUserEmailID")]
        public IActionResult ValidateUserEmailID(string emailId, int firmId)
        {
            try
            {
                var response = _userOnBoardRepository.ValidateUserEmailID(emailId, firmId);
                return StatusCode(response.ResponseCode, response);

                // return Ok(_userOnBoardRepository.ValidateUserInitials(UserInitial, firmId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpGet]
        [Route("ValidateUserPhone")]
        public IActionResult ValidateUserPhone(string Phoneno, int firmId ,int id)
        {
            try
            {
                var response = _userOnBoardRepository.ValidateUserPhone(Phoneno, firmId, id);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateOrUpdateBulkUserChangeRequest")]
        public IActionResult CreateOrUpdateBlukUserChangeRequest(BulkUserChangeRequestDto bulkUser)
        {
            try
            {
                var response = _userOnBoardRepository.CreateOrUpdateBulkUserChangeRequest(bulkUser);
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
