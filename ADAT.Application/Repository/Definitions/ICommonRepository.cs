using ADAT.Application.APIModels;
using ADAT.Application.APIModels.CommonRepo;
using ADAT.Domain.DBModels;
using ADATAuditProcessApp.DBModels;
using System.Reflection.Metadata;

namespace ADATAuditProcessApp.Repository.Definitions
{
    public interface ICommonRepository
    {
        public string CreateCountry(MasterCountryDto country);
        public string CreateState(MasterStateDto state);
        public string CreateCity(MasterCityDto city);
        public string CreateEmailNotification(EmailNotificationDto emailNotificationDto);
        public string CreateMasterService(MasterServiceDto masterServiceDto);
        public string CreateMasterServiceStatus(MasterServiceStatusDto masterServiceStatus);
        public string CreateMasterBrancheStatusDto(MasterBrancheStatusDto masterBrancheStatusDto);
        public string CreateEmailTemplate(EmailTemplateDto emailTemplateDto);


        public List<MasterEngagementCategoryDto> GetMasterEngagementCategory();
        public List<MasterEngagementRoleDto> GetMasterEngagementRoles();
        public List<MasterApplicableAuditingStandard> GetMasterApplicableAuditingStandard();
        public APIResponseDTO<List<MasterApplicableAccountingStandard>> GetMasterApplicableAccountingStandard();

        public APIResponseDTO<List<MasterQueryDto>> GetMasterQueries();
        public APIResponseDTO<List<MasterLegalStatusDto>> GetMasterLegalStatuses();
        public APIResponseDTO<List<MasterEngagementType>> GetMasterEngagementTypes();
        public APIResponseDTO<List<MasterCountryDto>> GetCountry();
        public APIResponseDTO<List<MasterStateDto>> GetStates();
        public APIResponseDTO<List<MasterCityDto>> GetCities();
        public APIResponseDTO<List<MasterCityDto>> GetCityByState(int Stateid);
        public APIResponseDTO<List<MasterStateDto>> GetStateByCountry(int Countryid);
        public APIResponseDTO<List<TopNavigationMenuItemDto>> GetMenuItems();
        public APIResponseDTO<List<MasterServiceDto>> GetMasterService();
        public APIResponseDTO<List<MasterServiceStatusDto>> GetMasterServiceStatus();
        public List<MasterBrancheStatusDto> GetMasterBrancheStatus();
        public List<MasterUserStatusDto> GetMasterUserStatuses();
        public APIResponseDTO<List<MasterDesignationDto>> GetMasterDesignations();
        public APIResponseDTO<List<MasterPrivilegeDto>> GetMasterPrivileges();
        public APIResponseDTO<List<MasterUserTypeDto>> GetMasterUserTypes();
        public List<EmailTemplateDto> GetEmailTemplates();

        public string UpdateCountry(MasterCountry country);
        public string UpdateCity(MasterCityDto city);
        public string UpdateState(MasterStateDto state);
        public string UpdateMasterService(MasterServiceDto state);
        public string UpdateMasterServiceStatus(MasterServiceStatusDto state);
        public string UpdateMasterBrancheStatus(MasterBrancheStatusDto masterBrancheStatusDto);
        public string UpdateEmailTemplate(EmailTemplateDto emailTemplateDto);


        public string CreateMasterApprovalStatus(MasterApprovalStatus masterApprovalStatus);
        public string UpdateMasterApprovalStatus(MasterApprovalStatus masterApprovalStatus);
        public APIResponseDTO<List<MasterApprovalStatus>> GetAllMasterApprovalStatus();
        public List<MasterApprovalStatus> GetMasterApprovalStatusByOnboardingTypeId(int OnboardingTypeId);


        public string CreateMasterOnboardingType(MasterOnBoardingType masterOnboardingType);
        public string UpdateMasterOnboardingType(MasterOnBoardingType masterOnboardingType);
        public List<MasterOnBoardingType> GetAllMasterOnboardingType();

        public string CreateMasterListedType(MasterListedType masterListedType);
        public string CreateMasterCompanyType(MasterCompanyType masterCompanyType);
        public string CreateIndustry(MasterIndustry masterIndustry);
        public string CreateRiskType(MasterRiskType masterRiskType);

        public string UpdateMasterListedType(MasterListedType masterListedType);
        public string UpdateMasterCompanyType(MasterCompanyType masterCompanyType);
        public string UpdateIndustry(MasterIndustry masterIndustry);
        public string UpdateRiskType(MasterRiskType masterRiskType);

        public List<MasterListedType> GetAllListedTypes();
        public APIResponseDTO<List<MasterCompanyType>> GetAllCompanyTypes();
        public APIResponseDTO<List<MasterIndustry>> GetAllIndustry();
        public List<MasterRiskType> GetRiskTypes();
        public APIResponseDTO<List<UserDesignationPrivilegeMappingDto>> GetDesignationsFromPrivilege(int privilegeId);

        public APIResponseDTO<List<MasterClientAppointmentStatusDto>> GetMasterClientAppointmentStatus();

        public string GetMasterApprovalStatusByStatusId(int StatusId);

        public APIResponseDTO<GetSectionsByPackIdResponseDto> GetSectionsByPackId(int packId);
        public APIResponseDTO<List<MasterNature>> GetNatures();

        public List<MasterAfBasePackSectionDetailDto> GetSubSectionsSectionsBySectionConfigId(int sectionConfigId);
        public UserPrivilegesDto GetUserPrivilageByEmailId(List<UserPrivilegesDto> userPrivilageDtos, string emailId, int? firmDetailId = null);
        public List<UserPrivilegesDto> GetAllUserPrivilegeDetailsByFirmDetailId(int firmDetailId);

        public string TestRows(int Count);
        public APIResponseDTO<List<MasterRiskClassificationDto>> GetMasterEngagementRiskClasses();

        public List<ToasterMessageDto> GetToastMessageByModule(string module);

        public Dictionary<string, ToasterMessageDto> GetToastDetails();

        public string GetToastMessage(string module, string key);

        public string GetToasterMessage(string toasterKey);
        public APIResponseDTO<List<MasterEngagementOnBoardingType>> GetMasterEngOnbTypes();
        public APIResponseDTO<List<MasterEngagementUserStatus>> GetMasterEngUsersStatus();
        public APIResponseDTO<List<MasterStFactorsDto>> GetMasterStAdditionalFactors();

    }
}
