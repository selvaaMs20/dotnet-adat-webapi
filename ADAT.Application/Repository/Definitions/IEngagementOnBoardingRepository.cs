using ADAT.Application.APIModels;
using ADAT.Domain.DBModels;

using ADATAuditProcessApp.DBModels;
using Microsoft.SharePoint.Client.Publishing;

namespace ADATAuditProcessApp.Repository.Definitions
{
    public interface IEngagementOnBoardingRepository
    {
        public APIResponseDTO<EngagementDetailsWithOthers> GetEngagementDetailsById(int engagementDetailsId, bool isSubSection);

        public APIResponseDTO<List<MasterAfBasePack>> GetMasterAuditFileBasePack();

        public APIResponseDTO<MessageResponse> CreateEngagementDetailsWorklist(EngagementDetailsWorklistDto engagementDetailsWorklistDto);

        public APIResponseDTO<CreateOrUpdateEngagementDetailsResponse> CreateEngagementDetails(EngagementDetailsWithOthers engagementDetailsWithOthers, bool isSubSection);

        public APIResponseDTO<CreateOrUpdateEngagementDetailsResponse> CreateOrUpdateEngagementDetails(EngagementDetailsWithOthers engagementDetailsWithOthers, bool isSubSection);

        public Task<APIResponseDTO<EngagementAFSectionConfigDto>> GetSubSectionDetailsBySectionConfigId(int EngSecConfigId, bool InScopeValue);

        public APIResponseDTO<List<EngagementTeamDetailDto>> GetUserUnderEngagement(int engagementDetailsId);

        public APIResponseDTO<GetAccStdByCountryResponseDto> GetAccStdsByCountryId(int countryId);

        public APIResponseDTO<GetLegalStatusByAccStdResponseDto> GetLegalStatusesByAccStd(int AccStdId);

        public APIResponseDTO<GetEngTypeByAccStdResponseDto> GetEngTypesByAccStd(int AccStdId);

        public APIResponseDTO<GetAuditingStdsAccStdResponseDto> GetAudStdByAccStd(int AccStdId);

        public APIResponseDTO<FlagPropertiesResponse> GetEntityClassificationAndBranchProperties(EngagementReqDto req);

        public APIResponseDTO<FlagPropertiesResponse> GetCaroFlagProperties(EngagementReqDto request);

        public APIResponseDTO<string> GetPackIdByEngDetailsId(int engDetailsId);

        public APIResponseDTO<List<UserPrivilege>> GetApproversForEngagement(int firmDetailsId);

        public List<EngagementDetail> GetEngagementDetailsByClientId(int clientId);
        public APIResponseDTO<EngagementAFSectionConfigDto> SaveSubSectionDetailsBySectionCode(EngagementAFSectionConfigDto engSecConfig, bool InScopeValue = true);

        public string TrackEngagementActivity();

        public string TrackSpEngagementActivity();

        public void RunWebhookAPI();

        public string ChangeInPresenceValue(EngAFSectionDto engAFSectionDto);

        public APIResponseDTO<EngagementAfDocumentAllocationDto> CreateUpdateEngAfDocumentAllocation(EngagementAfDocumentAllocationDto engagementAfDocumentAllocationDto);


        public APIResponseDTO<EngagementDocAllocationWithTeamDto> GetEngagementDocumentAllocation(int EngAfSectionDetailConfigId, int EngagementDetailsId);

        public string CreateEmailNotification(EmailNotificationDto emailNotificationDto);

        public string CreateEngagementErrorLogs(List<EngagementErrorLogDto> engagementErrorLogDtos);

        public List<string> GetAllMyEngagements(int firmDetailsID, string userEmailId);

        public APIResponseDTO<List<GetEngResponseDto>> GetAllEngagementsByUserIdAndAuditFirmCode(string AuditFirmCode, string? UserId);

        public List<AFClientDetailsDto> GetClientDetailsByFirmIdAndOnbType(int FirmId, int Type);
        public APIResponseDTO<EngagementSectionsWithTeamDetailsDto> GetEngAfSectionDeatilsByEngDetailId(int id, string status);
        public APIResponseDTO<List<GetPhaseDetailsByEngCodeDto>> GetPhasesByEngCode(string EngCode);
        public APIResponseDTO<List<GetSectionsByEngPhaseCodeDto>> GetAllSectionsByEngCodeAndPhaseCode(GetAllSubSectionBySectionCodePhaseCodeDto request);
        public APIResponseDTO<RiskTBStatusResponseDto> RiskTBSetupStatus(string Engcode, string BranchCode);
        public APIResponseDTO<List<EngagementDetailsAuditFirmCodeDto>> GetEngagementsByAuditFirmCode(string AuditFirmCode);
        public Task<APIResponseDTO<SiteandDriveDto>> GetSiteAndDriveIdAsync(string url);
        public APIResponseDTO<bool> IsUpdatedEngStatus(string engCode, int engId);
        public APIResponseDTO<string> EngagementStatusUpdate(EngagementStatusUpdateReqeustDto engagementStatusUpdate);



    }
}
