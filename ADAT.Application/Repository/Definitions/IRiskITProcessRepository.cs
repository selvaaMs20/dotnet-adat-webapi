using ADAT.Application.APIModels;
using ADAT.Domain.DBModels;

namespace ADATAuditProcessApp.Repository.Definitions
{
    public interface IRiskITProcessRepository
    {
        public APIResponseDTO<EngagementRiskUauResponseDtos> GetAllAppsUAU(string EngCode, string userId, string RiskProcess);
        public APIResponseDTO<string> AddUAUApp(string EngCode);
        public APIResponseDTO<EngagementRiskUauResponseDtos> GetUAUAppById(string EngCode, string AppId, string UserId, string RiskProcess);
        public APIResponseDTO<EngagementRiskUauResponseDto> SaveUAUByAppId(EngagementRiskUauDto engagementRiskUau);
        public APIResponseDTO<string> SaveUAUByEngCode(string EngCode);
        public APIResponseDTO<LayerDomainResponseDto> GetDomainLayerApplicability();
        public APIResponseDTO<List<EngagementItprelement>> GetAllITPRelement(string EngCode);
        public APIResponseDTO<EngagementRiskIKFAResponseDtos> GetIKFAbyAppId(string AppId, string Engcode, string UserId, string RiskProcess);
        public APIResponseDTO<IKFAResponseDto> SaveIKFA(IKFARequesteDto engagementRiskIKFA);
        public APIResponseDTO<EngagementRiskIKFAResponseDtos> GetAllAppsIKFA(string EngCode, string UserId, string RiskProcess);
        public APIResponseDTO<EngagementRaitDto> SaveRait(EngagementRaitResponse engagementRaitDto);
        public APIResponseDTO<EngagementRiskRAITResponseDtos> GetAllRAIT(string EngCode, string UserId, string RiskProcess);
        public APIResponseDTO<EngagementRiskRAITResponseDtos> GetRAITAppDetails(string AppId, string EngCode, string UserId, string RiskProcess);
        public APIResponseDTO<EngagementRiskRAITResponseDtos> GetRAITbyAppId(string AppId, string EngCode, string UserId, string RiskProcess);
        public APIResponseDTO<string> SubmitRAIT(SubmitRait request);
        public APIResponseDTO<List<ImpactedAccountBalanceDto>> GetAllImpactedAccountBalanceByEngCode(string engCode);
        public APIResponseDTO<string> SaveIKFAByEngCode(string EngCode);



        public APIResponseDTO<EngagementITRiskProcessResponseDtos> GetAllAppsbyITRiskProcess(string EngCode, string UserId, string RiskProcess);
        public APIResponseDTO<List<MasterClientBusinessProcessMapping>> GetMasterClientBusinessProcessMappings(int clientId);
        public APIResponseDTO<List<MasterRiskItappModulesName>> GetMasterRiskItappModulesName(string AppId, int clientId);







    }
}
