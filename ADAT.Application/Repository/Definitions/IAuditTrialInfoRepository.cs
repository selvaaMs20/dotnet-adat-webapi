using ADAT.Application.APIModels;

using ADATAuditProcessApp.DBModels;

namespace ADATAuditProcessApp.Repository.Definitions
{
    public interface IAuditTrialInfoRepository
    {
        public string CreateAuditUserTrialInfo(AuditUserTrialInfoDto auditUserTrialInfoDto);
        public List<AuditUserTrialInfoDto> GetAllAuditUserTrailInfos();
        public List<AuditUserTrialInfoDto> GetAuditUserInfosByUserId(string userId);
        public List<AuditUserTrialInfoDto> GetAuditUserInfosByOnboardingId(int OnboardingId);


        public string CreateAuditClientTrialInfo(AuditClientTrialInfoDto clientTrialInfo);
        public List<AuditClientTrialInfoDto> GetAllAuditClientTrialInfos();
        public List<AuditClientTrialInfoDto> GetAuditClientInfosByUserId(string userId);
        public List<AuditClientTrialInfoDto> GetAuditClientInfosByOnboardingId(int OnboardingId);


        public string CreateAuditFirmTrialInfo(AuditFirmTrialInfoDto firmTrialInfo);
        public List<AuditFirmTrialInfoDto> GetAllAuditFirmTrialInfos();
        public List<AuditFirmTrialInfoDto> GetAuditTrialInfosByUserId(string userId);
        public List<AuditFirmTrialInfoDto> GetAuditTrialInfosByOnboardingId(int OnboardingId);
    }
}
