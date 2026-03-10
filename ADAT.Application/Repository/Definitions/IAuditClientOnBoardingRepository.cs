using ADAT.Application.APIModels;
using ADAT.Domain.DBModels;


namespace ADATAuditProcessApp.Repository.Definitions
{
    public interface IAuditClientOnBoardingRepository
    {
        public APIResponseDTO<string> UpdateAuditFirmClientSetUp(UpdateAFClientSetUpRequestDto request);
        public string CreateMasterAuditFirmClientStatus(MasterAuditFirmClientStatus masterOnboardingType);
        public string UpdateMasterAuditFirmClientStatus(MasterAuditFirmClientStatus masterOnboardingType);
        public APIResponseDTO<List<MasterAuditFirmClientStatus>> GetAllAuditFirmClientStatus();
        public APIResponseDTO<string> CreateAuditFirmClientDetailsApproval(AuditFirmClientDetailsApprovalWithEmailDto auditFirmClientDetailsApprovalDto);
        public APIResponseDTO<string> UpdateAuditFirmClientDetails(AuditFirmClientDetailsWithApproval auditFirmClientDetailsWithApproval);
        public APIResponseDTO<List<AuditFirmClientDetailDto>> GetClientDetailsByAuditFirmDetailsId(int AuditFirmDetailsId);
        public APIResponseDTO<int> GenerateClientCodeForAFClient();

        public APIResponseDTO<string> CreateAuditFirmClientDetail(AuditFirmClientDetailsWithEmailDto auditFirmClientDetailsWithEmailDto);
        public List<AuditFirmClientDetailDto> GetAllAuditFirmClientDetail();
        public APIResponseDTO<AuditFirmClientDetailsWithWorkFlowApprovalList> GetAuditFirmClientDetailByClientCode(int ClientCode);
        public List<AuditFirmClientDetailDto> GetAuditFirmClientDetailByFirmRegistrationNumber(string FirmRegistrationNumber);
        public List<AuditFirmClientDetailDto> GetAuditFirmClientDetailByApprovalStatusId(int ApprovalStatusId);
        public List<AuditFirmClientDetailDto> GetAuditFirmClientDetailByClientStatusId(int ClientStatusId);


        public string CreateAuditFirmClientDetailsSecondaryIndustries(AuditFirmClientDetailsSecondaryIndustriesDto auditFirmClientDetailsSecondaryDto);
        public List<AuditFirmClientDetailsSecondaryIndustriesDto> GetAllAuditFirmClientDetailsSecondaryIndustries();
        public List<AuditFirmClientDetailsSecondaryIndustriesDto> GetAllAuditFirmClientDetailsSecondaryIndustriesByAuditFirmClientDetailsId(int AuditFirmClientDetailsId);
        public List<AuditFirmClientDetailsSecondaryIndustriesDto> GetAllAuditFirmClientDetailsSecondaryIndustriesBySecIndustryId(int SecIndustryId);

        public APIResponseDTO<AuditFirmClientDetailsWithApprovalList> GetAuditFirmClientDetailByUrlId(string UrlId);
        public APIResponseDTO<bool> ValidateClientAcronym(string ClientAcronym, int FirmDetailsId, int Id);
        //public AuditClientOnboarding GetAuditClientOnBoardingRequestById(int Id);
        //public void DeleteAuditClientOnBoardingRequest(int Id);
        //public string CreateAuditClientOnBoardingRequestApprovals(AuditClientOnboardingApprovalDto auditClientOnboardingApproval);


        public APIResponseDTO<AuditFirmClientDetailsByEngagementDetailsIdDto> GetAuditFirmClientDetailsByEngagementDetailsId(int EngagementDetailId);
        public APIResponseDTO<string> UpdateclientDetailsAfterApproval(AuditFirmClientDetailsWithApproval auditFirmClientDetails);

        public APIResponseDTO<bool> ValidateClientPAN(string Pan, int FirmDetailsId, int Id);

        public APIResponseDTO<bool> ValidateClientGSTN(string GSTN, int FirmDetailsId, int Id);

        public APIResponseDTO<bool> ValidateClientRegisterNumber(string RegNum, int FirmDetailsId, int Id);
    }
}
