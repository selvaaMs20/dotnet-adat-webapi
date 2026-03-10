using ADAT.Application.APIModels;
using ADAT.Application.APIModels.UserOnboarding;
using ADAT.Domain.DBModels;
using ADATAuditProcessApp.DBModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ADATAuditProcessApp.Repository.Definitions
{
    public interface IUserOnBoardRepository
    {
        public APIResponseDTO<List<AdatdesignationPrivilege>> GetPrivilegesFromDesignation(int designationId);
        public APIResponseDTO<ContentResult> CreateUserDetails(List<UserDetailDto> userDetailDto);
        public APIResponseDTO<string> UpdateUserDetails(UserDetailDto userDetailDto);
        public APIResponseDTO<List<UserDetailDto>> GetUserDetails();
        //public List<UserDetailDto> GetUserDetailsByFirmRegisterNoAndNetworkRegisterNo(string firmRegisterNo,string networkRegisterNo);
        // public List<UserDetailDto> GetUserDetailsByFirmRegisterNo(string firmRegisterNo);
        // public List<UserDetailDto> GetUserDetailsByNetworkRegisterNo(string networkRegisterNo);
        // public List<UserDetailDto> GetUserDetailsByUserMailId(string userMailId);
        // public List<UserDetailDto> GetUserDetailsByApprovalStatusId(int approvalStatusId);
        //public List<UserDetailDto> GetUserDetailsByApproverId(string approverId);

        public UserPrivilegesDto GetUserDetailsByUserMailId(string userMailId, int FirmDetailsId);

        public APIResponseDTO<List<UserPrivilege>> GetApprovalPartnersForClient(int auditFirmDetailsId);
        public APIResponseDTO<List<UserPrivilegesDto>> GetUserDetailsByAuditFirmDetailsId(int AuditFirmDetailsId);
        public APIResponseDTO<SentAndReceivedUserDeatilsDto> GetRequestSentAndReceivedUserDetails(string userMailId);
        public APIResponseDTO<List<ApproverDetails>> GetUserApproverDetails(int firmId);
        public APIResponseDTO<List<AdminUsers>> GetApproverForUserOnboarding(int FirmID);
        public APIResponseDTO<List<UserRequestWorkListDto>> GetUserRequestWorklistByRequestId(string RequestId);

        public List<UserPersonaMenuMappingBaseDto> GetUserPersonaMenuMappingDto(string EmailId);

        public APIResponseDTO<GetUsersByFirmResponseDto> GetUsersByFirmId(int FirmID);

        public APIResponseDTO<GetUsersByFirmResponseDto> GetActiveUsersDetailsByFirmId(int FirmID);

        public APIResponseDTO<GetUsersByFirmResponseDto> GetAllUsersDetailsByFirmId(int FirmID);


        public APIResponseDTO<IsValidUserRequest> IsvalidExcelForCreateUserRequestBulk(IFormFile file, int firmId);

        public APIResponseDTO<List<string>> CreateUserRequestBulk(CreateUserRequestBulkWithEmailNotification userRequestBulkWithEmailNotification);

        public APIResponseDTO<string> CreateUserRequestApprovalBulk(CreateUserRequestApprovalBulkWithEmailNotification userRequestApprovalBulkWithEmailNotification);
        public APIResponseDTO<string> UpdateUserRequestBulk(UpdateUserRequestWithEmailNotification userRequestWithEmailNotification);


        public APIResponseDTO<bool> ValidateUserInitials(string inputInitial, int firmId);
        public APIResponseDTO<IsUserReqListValidResponse> CreateOrUpdatePlanChangeRequest(PlanChangeRequestDto planChangeRequestDto);
        Task<APIResponseDTO<string>> CreateOrUpdatePlanChangeRequestApprovalAsync(PlanChangeApprovalDto planChangeApprovalDto);

        //   public APIResponseDTO<IsUserReqListValidResponse> isUserReqListValidorNot(UserChangeReqlistDto userChangeReqlist, out int reqPlanACount, out int reqPlanBCount);

        public IsUserReqListValidResponse isUserReqListValid(UserChangeReqlistDto userChangeReqlist, out int reqPlanACount, out int reqPlanBCount);

        public APIResponseDTO<GetUsersByFirmResponseDto> GetActiveUsersDetailsAndMarkforChangesByFirmId(int FirmID);

        public APIResponseDTO<List<UserPrivilegesDto>> GetUserDetailsByAuditFirmDetailsIdandPackDetails(int AuditFirmDetailsId, int PackId);


        public APIResponseDTO<List<PlanchangerequestApprovalDto>> GetAllPlanchangeRequestApprovals();

        public APIResponseDTO<UpdateUserRequestDto> UpdateUserRequestbyId(UpdateUserRequestDto updateUserRequestDto);

        public APIResponseDTO<bool> ValidateUserPhone(string phoneno, int firmId, int id);
        public APIResponseDTO<bool> ValidateUserEmailID(string emailId, int firmId);
        public APIResponseDTO<string> CreateOrUpdateBulkUserChangeRequest(BulkUserChangeRequestDto bulkUser);


    }

}
