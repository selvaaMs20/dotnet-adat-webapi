using ADAT.Application.APIModels;
using ADAT.Domain.DBModels;



namespace ADATAuditProcessApp.Repository.Definitions
{
    public interface ITandFAdminRepository
    {
        public APIResponseDTO<AuditAndNetworkFirmRequestsDto> GetAuditAndNetworkFirmRequests();
        public string CreateTandFRequest(TandFAdminRequestDto tandFadminRequest);
        public string UpdateTandFRequestBulk(List<TandFBulkUpdateRequestDto> tandFadminUpdateBulkRequest);
        public string UpdateTandFRequest(TandFUpdateRequestDto tandFadminUpdateRequest);
        public APIResponseDTO<TandFAdminRequestDto> GetTandFRequestByUrlID(Guid urlId, string emailId);
        public List<TandFAdminRequestDto> GetAllTandFRequest();
        public List<TandFAdminRequestDto> GetInitiatedTandFRequests();
        //public string CreateAuditFirmRequest(AuditFirmRequest auditFirmRequest);
        //public List<MasterService> GetMasterServices();
        public APIResponseDTO<AuditFirmRequestWithServices> GetAuditFirmRequestByUrlId(string urlId);
        public APIResponseDTO<FirmResponse> CreateAuditFirmRequest(AuditFirmRequestBaseDto auditFirmRequestBaseDto);
        public APIResponseDTO<FirmResponse> UpdateAuditFirmRequest(AuditFirmRequestBaseDto auditFirmRequestBaseDto);
        public string CloseAuditFirmRequest(string afCode);
        public List<AuditFirmRequestDto> GetAllAuditFirmRequest();
        public APIResponseDTO<List<AuditFirmRequestBaseDto>> GetAuditFirmRequestByFirmId(int FirmId);
        public List<AuditFirmRequestBaseDto> GetAuditFirmRequestByStatusId(int StatusId);
        public AuditFirmRequestWithServices GetAuditFirmRequestByRegisterNo(string RegisterNo);
        public APIResponseDTO<AuditFirmWorklist> GetRequestReceivedtWorklistByUserId(string UserId, string firmCode);
        public APIResponseDTO<AuditFirmWorklist> GetRequestSentWorklistByUserId(string UserId, string firmCode);
        public APIResponseDTO<string> CreateAuditFirmRequestApproval(AuditFirmRequestApprovalWithEmailDto auditFirmRequestApprovalWithEmailDto);
        public List<string> CreateFirmRequestApprovalBulk(AuditFirmRequestApprovalBulkWithEmailDto auditFirmRequestApprovalWithEmailDto);
        public string UpdateAuditFirmRequestApproval(AuditFirmRequestApprovalDto auditFirmRequestApprovalDto);
        public List<AuditFirmRequestApprovalDto> GetAllAuditFirmRequestApprovals();
        public string TestAPI();
        public List<AuditFirmRequestApprovalDto> GetAuditFirmRequestApprovalsByAuditFirmRequestId(int AuditFirmRequestId);
        public AuditFirmRequestApprovalDto GetAuditFirmRequestApprovalsByAuditFirmRequestIdWithLatestVersion(int AuditFirmRequestId);
        public List<AuditFirmRequestApprovalDto> GetAuditFirmRequestApprovalsByApprovalUserId(string ApprovalUserId);
        public string CreateAuditFirmDetails(AuditFirmDetailDto auditFirmDetailDto);
        public APIResponseDTO<string> UpdateAuditFirmDetails(AuditFirmDetailDto auditFirmDetailDto);
        public APIResponseDTO<List<AuditFirmDetailDtoWithServices>> GetAllAuditFirmDetails();
        public List<AuditFirmDetailDto> GetAllAuditFirmDetailsWithLatestVersion();
        // public APIResponseDTO<AuditFirmById> GetAuditFirmDetailsById(int Id);
        public APIResponseDTO<AuditFirmResponseById> GetAuditFirmDetailsById(int Id);
        public APIResponseDTO<AuditFirmByUserId> GetAuditFirmDetailsByUserId(string userId, string FirmCode);
        public List<AuditFirmDetailDto> GetAuditFirmDetailsByRegisterNo(string RegisterNo);
        public List<AuditFirmDetailDto> GetAuditFirmDetailsByCreatedUserId(string CreatedUserId);
        public APIResponseDTO<AuditAndNetworkFirmDetailsAfterApproval> GetAllAuditAndNetworkFirmDetailsAfterApproval();
        public string CreateAuditFirmService(AuditFirmServiceDto auditFirmService);
        public string UpdateAuditFirmService(AuditFirmServiceDto auditFirmService);
        public AuditFirmServiceDto GetAuditFirmServiceById(int Id);
        public List<AuditFirmServiceDto> GetAuditFirmServiceByAuditFirmDetailsId(int AuditFirmDetailsId);
        public APIResponseDTO<string> CreateAndUpdateAuditFirmServicesBulk(CreateAndUpdateAuditFirmBulk createAndUpdateAuditFirmBulk);
        public string CreateAuditFirmBranch(AuditFirmBranchDto auditFirmBranchDto);
        public string UpdateAuditFirmBranch(AuditFirmBranchDto auditFirmBranchDto);
        public APIResponseDTO<string> UpdateAuditFirmBranchBulk(AuditFirmBranchBulkUpdate auditFirmBranchDto);
        public AuditFirmBranchDto GetAuditFirmBranchById(int Id);
        public List<AuditFirmBranchDto> GetAuditFirmBranchByAuditFirmDetailsId(int AuditFirmDetailsId);
        public APIResponseDTO<string> CreateAuditFirmDetailsReapprovals(AuditFirmDetailsReapprovalDto auditFirmDetailsReapprovalDto);
        public string UpdateAuditFirmDetailsReapprovals(AuditFirmDetailsReapprovalDto auditFirmDetailsReapprovalDto);
        public List<AuditFirmDetailsReapprovalDto> GetAuditFirmDetailsReapprovals(int AuditFirmDetailsId);
        public string CreateWorkList(WorkListDto workListDto);
        public string UpdateWorkList(WorkListDto workListDto);
        public List<WorkListDto> GetAllWorkList();
        public List<WorkListDto> GetWorkListsByOnboardingTypeId(int OnboardingTypeId);
        public List<WorkListDto> GetWorkListsByOnboardingId(int OnboardingId);
        public List<WorkListDto> GetWorkListsApprovalUserId(int ApprovalUserId);
        public List<WorkListDto> GetWorkListsApprovalStatusId(int ApprovalStatusId);
        public string TestSiteCreation();
        public string GetAuditFirmRequestByMailId(string MailId);
        public List<AuditFirmRequest> GetAllAFRequests();
        public List<AuditFirmClientDetailsDto> GetAuditFirmClientDetailsbyFirmId(int firmDetailsID);
        public APIResponseDTO<bool> CheckIsRegistrationNumberValid(string RegistrationNumber, int Id);
        public APIResponseDTO<AuditFirmReapprovalWorklistdto> CreateAuditFirmDetailsReapprovalWorklist(AuditFirmReapprovalWorklistdto auditFirmReapproval);
        public APIResponseDTO<List<AuditFirmServiceDto>> GetAuditFirmService(int AuditFirmId);
        public APIResponseDTO<PlanChangeRequestUsers> GetUserDetailsByPlanChangeRequestId(int PlanChangeRequestId);


    }
}
