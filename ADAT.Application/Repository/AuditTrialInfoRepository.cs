using ADATAuditProcessApp.DBModels;
using ADATAuditProcessApp.Mapper;
using ADATAuditProcessApp.Repository.Definitions;
using ADATAuditProcessApp.Helpers;
using ADATAuditProcessApp.Helper;
using ADAT.Domain.DBModels;
using ADAT.Application.APIModels;

namespace ADATAuditProcessApp.Repository
{
    public class AuditTrialInfoRepository : IAuditTrialInfoRepository
    {
        private readonly ADATDBContext _adatDBContext;
        private readonly APIErrorHelper _aPIErrorHelper;


        public AuditTrialInfoRepository(ADATDBContext adatDBContext, APIErrorHelper aPIErrorHelper)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _adatDBContext = adatDBContext ??
                throw new ArgumentNullException(nameof(adatDBContext));

        }

        #region Trial - Create
        public string CreateAuditUserTrialInfo(AuditUserTrialInfoDto auditUserTrialInfoDto)
        {
            try
            {
                _adatDBContext.AuditUserTrailInfos.Add(AutoMapping.Mapper.Map<AuditUserTrailInfo>(auditUserTrialInfoDto));
                _adatDBContext.SaveChanges();
                return MessageConstant.CreateAuditUserTrialInfoSuccess;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string CreateAuditFirmTrialInfo(AuditFirmTrialInfoDto auditFirmTrialInfoDto)
        {
            try
            {
                _adatDBContext.AuditFirmTrialInfos.Add(AutoMapping.Mapper.Map<AuditFirmTrialInfo>(auditFirmTrialInfoDto));
                _adatDBContext.SaveChanges();
                return "Audit firm trial info added successfully.";
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string CreateNetworkFirmTrialInfo(NetworkFirmTrialInfoDto networkFirmTrialInfoDto)
        {
            try
            {
                _adatDBContext.NetworkFirmTrialInfos.Add(AutoMapping.Mapper.Map<NetworkFirmTrialInfo>(networkFirmTrialInfoDto));
                _adatDBContext.SaveChanges();
                return "Network firm trial info added successfully.";
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string CreateAuditClientTrialInfo(AuditClientTrialInfoDto auditClientTrialInfoDto)
        {
            try
            {
                _adatDBContext.AuditClientTrialInfos.Add(AutoMapping.Mapper.Map<AuditClientTrialInfo>(auditClientTrialInfoDto));
                _adatDBContext.SaveChanges();
                return "Audit client trial info added successfully.";
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        #endregion

        #region Trial - Update
        public List<AuditUserTrialInfoDto> GetAllAuditUserTrailInfos()
        {
            try
            {
               return AutoMapping.Mapper.Map<List<AuditUserTrialInfoDto>>( _adatDBContext.AuditUserTrailInfos.ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<AuditUserTrialInfoDto> GetAuditUserInfosByUserId(string userId)
        {
            try
            {
                return AutoMapping.Mapper.Map<List<AuditUserTrialInfoDto>>(_adatDBContext.AuditUserTrailInfos.ToList().Where(p=>p.UserId==userId).ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<AuditUserTrialInfoDto> GetAuditUserInfosByOnboardingId(int OnboardingId)
        {
            try
            {
                return AutoMapping.Mapper.Map<List<AuditUserTrialInfoDto>>(_adatDBContext.AuditUserTrailInfos.ToList().Where(p => p.AuditUserOnboardingId == OnboardingId).ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }       
        public List<AuditClientTrialInfoDto> GetAllAuditClientTrialInfos()
        {
            try
            {
                return AutoMapping.Mapper.Map<List<AuditClientTrialInfoDto>>(_adatDBContext.AuditClientTrialInfos.ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<AuditClientTrialInfoDto> GetAuditClientInfosByUserId(string userId)
        {
            try
            {
                return AutoMapping.Mapper.Map<List<AuditClientTrialInfoDto>>(_adatDBContext.AuditClientTrialInfos.ToList().Where(p => p.UserId == userId).ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<AuditClientTrialInfoDto> GetAuditClientInfosByOnboardingId(int OnboardingId)
        {
            try
            {
                return AutoMapping.Mapper.Map<List<AuditClientTrialInfoDto>>(_adatDBContext.AuditClientTrialInfos.ToList().Where(p => p.AuditClientOnboardingId == OnboardingId).ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }      
        public List<AuditFirmTrialInfoDto> GetAllAuditFirmTrialInfos()
        {
            try
            {
                return AutoMapping.Mapper.Map<List<AuditFirmTrialInfoDto>>(_adatDBContext.AuditFirmTrialInfos.ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<AuditFirmTrialInfoDto> GetAuditTrialInfosByUserId(string userId)
        {
            try
            {
                return AutoMapping.Mapper.Map<List<AuditFirmTrialInfoDto>>(_adatDBContext.AuditFirmTrialInfos.ToList().Where(p => p.UserId == userId).ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<AuditFirmTrialInfoDto> GetAuditTrialInfosByOnboardingId(int OnboardingId)
        {
            try
            {
                return AutoMapping.Mapper.Map<List<AuditFirmTrialInfoDto>>(_adatDBContext.AuditFirmTrialInfos.ToList().Where(p => p.AuditFirmOnboardingId == OnboardingId).ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<NetworkFirmTrialInfoDto> GetAllNetworkFirmTrialInfos()
        {
            try
            {
                return AutoMapping.Mapper.Map<List<NetworkFirmTrialInfoDto>>(_adatDBContext.NetworkFirmTrialInfos.ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<NetworkFirmTrialInfoDto> GetNetworkFirmTrialInfosByUserId(string userId)
        {
            try
            {
                return AutoMapping.Mapper.Map<List<NetworkFirmTrialInfoDto>>(_adatDBContext.NetworkFirmTrialInfos.ToList().Where(p => p.UserId == userId).ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<NetworkFirmTrialInfoDto> GetNetworkFirmTrialInfosByOnboardingId(int OnboardingId)
        {
            try
            {
                return AutoMapping.Mapper.Map<List<NetworkFirmTrialInfoDto>>(_adatDBContext.NetworkFirmTrialInfos.ToList().Where(p => p.NetworkFirmOnboardingId == OnboardingId).ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        #endregion
    }
}
