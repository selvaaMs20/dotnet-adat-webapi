using ADATAuditProcessApp.DBModels;
using ADATAuditProcessApp.Repository.Definitions;
using ADATAuditProcessApp.Mapper;
using ADATAuditProcessApp.Helpers;
using ADATAuditProcessApp.Helper.Interface;
using ADAT.Domain.DBModels;
using ADAT.Application.APIModels;
using Azure;
using PnP.Core.Services;
using ADATAuditProcessApp.Helper;
using ADAT.Application.APIModels.CommonRepo;

namespace ADATAuditProcessApp.Repository
{
    public class CommonRepository : ICommonRepository
    {
        private readonly ADATDBContext _adatDBContext;
        private readonly APIErrorHelper _aPIErrorHelper;
        private readonly ICommonService _commonService;


        public CommonRepository(ADATDBContext adatDBContext, APIErrorHelper aPIErrorHelper, ICommonService commonService)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _adatDBContext = adatDBContext ??
                throw new ArgumentNullException(nameof(adatDBContext));
            this._commonService = commonService;

        }

        #region Common - Get
        public APIResponseDTO<List<MasterEngagementType>> GetMasterEngagementTypes()
        {
            var response = new APIResponseDTO<List<MasterEngagementType>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = AutoMapping.Mapper.Map<List<MasterEngagementType>>(_adatDBContext.MasterEngagementTypes.ToList());
                //return AutoMapping.Mapper.Map<List<MasterEngagementType>>(_adatDBContext.MasterEngagementTypes.ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);
                // _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                // throw;
            }
            return response;
        }
        public APIResponseDTO<List<MasterLegalStatusDto>> GetMasterLegalStatuses()
        {
            var response = new APIResponseDTO<List<MasterLegalStatusDto>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = AutoMapping.Mapper.Map<List<MasterLegalStatusDto>>(_adatDBContext.MasterLegalStatuses.ToList());
                //return AutoMapping.Mapper.Map<List<MasterLegalStatusDto>>(_adatDBContext.MasterLegalStatuses.ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);
                //_aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                //throw;
            }
            return response;
        }
        public APIResponseDTO<List<MasterQueryDto>> GetMasterQueries()
        {
            var response = new APIResponseDTO<List<MasterQueryDto>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = AutoMapping.Mapper.Map<List<MasterQueryDto>>(_adatDBContext.MasterQueries.ToList());
                //return AutoMapping.Mapper.Map<List<MasterQueryDto>>(_adatDBContext.MasterQueries.ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);
                // _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                //throw;
            }
            return response;
        }
        public APIResponseDTO<List<MasterApplicableAccountingStandard>> GetMasterApplicableAccountingStandard()
        {
            var response = new APIResponseDTO<List<MasterApplicableAccountingStandard>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = AutoMapping.Mapper.Map<List<MasterApplicableAccountingStandard>>(_adatDBContext.MasterApplicableAccountingStandards.ToList());
                //return AutoMapping.Mapper.Map<List<MasterApplicableAccountingStandard>>(_adatDBContext.MasterApplicableAccountingStandards.ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);
                //_aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                //throw;
            }
            return response;
        }
        public List<MasterApplicableAuditingStandard> GetMasterApplicableAuditingStandard()
        {
            try
            {
                return AutoMapping.Mapper.Map<List<MasterApplicableAuditingStandard>>(_adatDBContext.MasterApplicableAuditingStandards.ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<MasterEngagementRoleDto> GetMasterEngagementRoles()
        {
            try
            {
                return AutoMapping.Mapper.Map<List<MasterEngagementRoleDto>>(_adatDBContext.MasterEngagementRoles.ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<MasterEngagementCategoryDto> GetMasterEngagementCategory()
        {
            try
            {
                return AutoMapping.Mapper.Map<List<MasterEngagementCategoryDto>>(_adatDBContext.MasterEngagementCategories.ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public APIResponseDTO<List<MasterCountryDto>> GetCountry()
        {
            var response = new APIResponseDTO<List<MasterCountryDto>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = AutoMapping.Mapper.Map<List<MasterCountryDto>>(_adatDBContext.MasterCountries.Where(p => p.Id != 2).ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public APIResponseDTO<List<MasterStateDto>> GetStates()
        {
            var response = new APIResponseDTO<List<MasterStateDto>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = AutoMapping.Mapper.Map<List<MasterStateDto>>(_adatDBContext.MasterStates.ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public APIResponseDTO<List<MasterCityDto>> GetCities()
        {
            var response = new APIResponseDTO<List<MasterCityDto>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = AutoMapping.Mapper.Map<List<MasterCityDto>>(_adatDBContext.MasterCities.ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public APIResponseDTO<List<MasterCityDto>> GetCityByState(int stateId)
        {
            var response = new APIResponseDTO<List<MasterCityDto>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = AutoMapping.Mapper.Map<List<MasterCityDto>>(_adatDBContext.MasterCities.Where(a => a.StateId == stateId).ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public APIResponseDTO<List<MasterStateDto>> GetStateByCountry(int CountryId)
        {
            var response = new APIResponseDTO<List<MasterStateDto>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = AutoMapping.Mapper.Map<List<MasterStateDto>>(_adatDBContext.MasterStates.Where(a => a.CountryId == CountryId).ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public APIResponseDTO<List<UserDesignationPrivilegeMappingDto>> GetDesignationsFromPrivilege(int privilegeId)
        {
            var response = new APIResponseDTO<List<UserDesignationPrivilegeMappingDto>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = AutoMapping.Mapper.Map<List<UserDesignationPrivilegeMappingDto>>(_adatDBContext.UserDesignationPrivilegeMappings.Where(a => a.PrivilegeId == privilegeId).ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public APIResponseDTO<List<TopNavigationMenuItemDto>> GetMenuItems()
        {
            var response = new APIResponseDTO<List<TopNavigationMenuItemDto>>();
            int index = 0;
            try
            {
                List<TopNavigationMenuItemDto> topNavigationMenuItemDtos = new List<TopNavigationMenuItemDto>();
                foreach (TopNavigationMenuItem topNavigationMenuItem in _adatDBContext.TopNavigationMenuItems.ToList())
                {
                    topNavigationMenuItemDtos.Add(AutoMapping.Mapper.Map<TopNavigationMenuItemDto>(topNavigationMenuItem));
                    List<TopNavigationSubMenuItemDto> topNavigationSubMenuItemDtos = new List<TopNavigationSubMenuItemDto>();

                    foreach (TopNavigationSubMenuItem topNavigationSubMenuItem in _adatDBContext.TopNavigationSubMenuItems.Where(p => p.MenuId == topNavigationMenuItem.Id).ToList())
                    {
                        topNavigationSubMenuItemDtos.Add(AutoMapping.Mapper.Map<TopNavigationSubMenuItemDto>(topNavigationSubMenuItem));
                    }

                    topNavigationMenuItemDtos[index].TopNavigationSubMenuItemDtos = topNavigationSubMenuItemDtos;
                    index++;
                }
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = topNavigationMenuItemDtos;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public APIResponseDTO<List<MasterDesignationDto>> GetMasterDesignations()
        {
            var response = new APIResponseDTO<List<MasterDesignationDto>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = AutoMapping.Mapper.Map<List<MasterDesignationDto>>(_adatDBContext.MasterDesignations.ToList());
                //return AutoMapping.Mapper.Map<List<MasterDesignationDto>>(_adatDBContext.MasterDesignations.ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);
                //_aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                // throw;
            }
            return response;
        }
        public APIResponseDTO<List<MasterPrivilegeDto>> GetMasterPrivileges()
        {
            var response = new APIResponseDTO<List<MasterPrivilegeDto>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = AutoMapping.Mapper.Map<List<MasterPrivilegeDto>>(_adatDBContext.MasterPrivileges.ToList());
                // return AutoMapping.Mapper.Map<List<MasterPrivilegeDto>>(_adatDBContext.MasterPrivileges.ToList());

            }
            catch (Exception ex)
            {
                //_aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                //throw;
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public APIResponseDTO<List<MasterUserTypeDto>> GetMasterUserTypes()
        {
            var response = new APIResponseDTO<List<MasterUserTypeDto>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = AutoMapping.Mapper.Map<List<MasterUserTypeDto>>(_adatDBContext.MasterUserTypes.ToList());

                //return AutoMapping.Mapper.Map<List<MasterUserTypeDto>>(_adatDBContext.MasterUserTypes.ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);
                // _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                //throw;
            }
            return response;
        }
        public List<MasterUserStatusDto> GetMasterUserStatuses()
        {
            try
            {
                return AutoMapping.Mapper.Map<List<MasterUserStatusDto>>(_adatDBContext.MasterUserStatuses.ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public APIResponseDTO<List<MasterServiceDto>> GetMasterService()
        {
            var response = new APIResponseDTO<List<MasterServiceDto>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = AutoMapping.Mapper.Map<List<MasterServiceDto>>(_adatDBContext.MasterServices.ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public APIResponseDTO<List<MasterServiceStatusDto>> GetMasterServiceStatus()
        {
            var response = new APIResponseDTO<List<MasterServiceStatusDto>>();

            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = AutoMapping.Mapper.Map<List<MasterServiceStatusDto>>(_adatDBContext.MasterServiceStatuses.ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);

            }
            return response;
        }
        public List<MasterBrancheStatusDto> GetMasterBrancheStatus()
        {
            try
            {
                return AutoMapping.Mapper.Map<List<MasterBrancheStatusDto>>(_adatDBContext.MasterBranchStatuses.ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public APIResponseDTO<List<MasterClientAppointmentStatusDto>> GetMasterClientAppointmentStatus()
        {
            var response = new APIResponseDTO<List<MasterClientAppointmentStatusDto>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = AutoMapping.Mapper.Map<List<MasterClientAppointmentStatusDto>>(_adatDBContext.MasterClientAppointmentStatuses.ToList());
                //return AutoMapping.Mapper.Map<List<MasterClientAppointmentStatusDto>>(_adatDBContext.MasterClientAppointmentStatuses.ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);
                // _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                // throw;
            }
            return response;
        }

        public List<EmailTemplateDto> GetEmailTemplates()
        {
            try
            {
                return AutoMapping.Mapper.Map<List<EmailTemplateDto>>(_adatDBContext.EmailTemplates.ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public APIResponseDTO<List<MasterApprovalStatus>> GetAllMasterApprovalStatus()
        {
            var response = new APIResponseDTO<List<MasterApprovalStatus>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = _adatDBContext.MasterApprovalStatuses.ToList();
                //return _adatDBContext.MasterApprovalStatuses.ToList();
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);

                //_aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                //throw;
            }
            return response;
        }
        public List<MasterApprovalStatus> GetMasterApprovalStatusByOnboardingTypeId(int OnboardingTypeId)
        {
            try
            {
                return _adatDBContext.MasterApprovalStatuses.ToList();
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<MasterLegalStatus> GetMasterLegalStatus()
        {
            try
            {
                return AutoMapping.Mapper.Map<List<MasterLegalStatus>>(_adatDBContext.MasterLegalStatuses.ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<MasterOnBoardingType> GetAllMasterOnboardingType()
        {
            try
            {
                return _adatDBContext.MasterOnBoardingTypes.ToList();
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<MasterListedType> GetAllListedTypes()
        {
            try
            {
                return _adatDBContext.MasterListedTypes.ToList();
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public APIResponseDTO<List<MasterCompanyType>> GetAllCompanyTypes()
        {
            var response = new APIResponseDTO<List<MasterCompanyType>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = _adatDBContext.MasterCompanyTypes.ToList();
                //return _adatDBContext.MasterCompanyTypes.ToList();
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);

                // _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                // throw;
            }
            return response;
        }
        public APIResponseDTO<List<MasterIndustry>> GetAllIndustry()
        {
            var response = new APIResponseDTO<List<MasterIndustry>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = _adatDBContext.MasterIndustries.ToList();
                //return _adatDBContext.MasterIndustries.ToList();
            }
            catch (Exception ex)
            {
                // _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                // throw;
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public List<MasterRiskType> GetRiskTypes()
        {
            try
            {
                return _adatDBContext.MasterRiskTypes.ToList();
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public APIResponseDTO<List<MasterNature>> GetNatures()
        {
            var response = new APIResponseDTO<List<MasterNature>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = _adatDBContext.MasterNatures.ToList();
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        public APIResponseDTO<List<MasterRiskClassificationDto>> GetMasterEngagementRiskClasses()
        {
            var response = new APIResponseDTO<List<MasterRiskClassificationDto>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, 200, null, null);
                response.Result = AutoMapping.Mapper.Map<List<MasterRiskClassificationDto>>(_adatDBContext.MasterRiskClassifications.ToList());
                
                //return AutoMapping.Mapper.Map<List<MasterRiskClassificationDto>>(_adatDBContext.MasterRiskClassifications.ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Helper.Constants.InternalServerErrorCode, null, ex.Message);
                // _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                //throw;
            }
            return response;
        }
        public UserPrivilegesDto GetUserPrivilageByEmailId(List<UserPrivilegesDto> userPrivilageDtos, string emailId, int? firmDetailId = null)
        {
            try
            {
                var userPrivilege = userPrivilageDtos.FirstOrDefault(o => firmDetailId != null ? o.RequestId == firmDetailId : true && o.UserId == emailId);
                return userPrivilege ?? new UserPrivilegesDto();
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public List<UserPrivilegesDto> GetAllUserPrivilegeDetailsByFirmDetailId(int firmDetailId)
        {
            try
            {
                List<UserPrivilegesDto> userDetails = new List<UserPrivilegesDto>();
                if(firmDetailId > 0)
                {
                    var allUserDetails = _adatDBContext.UserPrivileges.Where(o => o.RequestId == firmDetailId).ToList();
                    if (allUserDetails.Any())
                        userDetails = AutoMapping.Mapper.Map<List<UserPrivilegesDto>>(allUserDetails);
                }
                return userDetails;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        #endregion

        #region Common - Update
        public string UpdateCountry(MasterCountry updateCountry)
        {
            try
            {
                if (updateCountry != null)
                {
                    _adatDBContext.MasterCountries.Update(updateCountry);
                    _adatDBContext.SaveChanges();
                    return "country Item Updated Successfully.";
                }
                else
                {
                    return "country Item Updation Failed";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string UpdateCity(MasterCityDto updateCity)
        {
            try
            {
                var City = _adatDBContext.MasterCities.Where(o => o.Id == updateCity.Id).FirstOrDefault();

                if (City != null)
                {
                    City.CityName = updateCity.CityName;
                    City.StateId = updateCity.StateId;
                    City.Id = updateCity.Id;
                    _adatDBContext.MasterCities.Update(City);
                    _adatDBContext.SaveChanges();
                    return "City Item Updated Successfully.";
                }
                else
                {
                    return "City Item Updation Failed";
                }


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string UpdateState(MasterStateDto updateState)
        {
            try
            {

                var states = _adatDBContext.MasterStates.Where(o => o.Id == updateState.Id).FirstOrDefault();
                if (states != null)
                {
                    states.Id = updateState.Id;
                    states.StateName = updateState.StateName;
                    states.CountryId = updateState.CountryId;

                    _adatDBContext.MasterStates.Update(states);
                    _adatDBContext.SaveChanges();
                    return "states Item Updated Successfully.";
                }
                else
                {
                    return "states Item Updation Failed";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string UpdateMasterService(MasterServiceDto masterServiceDto)
        {
            try
            {
                var service = _adatDBContext.MasterServices.Where(o => o.Id == masterServiceDto.Id).FirstOrDefault();
                if (service != null)
                {
                    service.Id = masterServiceDto.Id;
                    service.DisplayOrder = masterServiceDto.DisplayOrder;
                    service.Description = masterServiceDto.Description;
                    service.ServiceName = masterServiceDto.ServiceName;
                    _adatDBContext.MasterServices.Update(service);
                    _adatDBContext.SaveChanges();
                    return "country Item Updated Successfully.";
                }
                else
                {
                    return "country Item Updation Failed";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string UpdateMasterServiceStatus(MasterServiceStatusDto masterServiceStatusDto)
        {
            try
            {
                var serviceStatus = _adatDBContext.MasterServiceStatuses.Where(o => o.Id == masterServiceStatusDto.Id).FirstOrDefault();
                if (serviceStatus != null)
                {
                    serviceStatus.Id = masterServiceStatusDto.Id;
                    serviceStatus.StatusName = masterServiceStatusDto.StatusName;

                    _adatDBContext.MasterServiceStatuses.Update(serviceStatus);
                    _adatDBContext.SaveChanges();
                    return "country Item Updated Successfully.";
                }
                else
                {
                    return "country Item Updation Failed";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string UpdateMasterBrancheStatus(MasterBrancheStatusDto masterBrancheStatusDto)
        {
            try
            {
                var branches = _adatDBContext.MasterBranchStatuses.Where(o => o.Id == masterBrancheStatusDto.Id).FirstOrDefault();
                if (branches != null)
                {

                    branches.Id = masterBrancheStatusDto.Id;
                    branches.StatusName = masterBrancheStatusDto.StatusName;
                    _adatDBContext.MasterBranchStatuses.Update(branches);
                    _adatDBContext.SaveChanges();
                    return "country Item Updated Successfully.";
                }
                else
                {
                    return "country Item Updation Failed";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string UpdateEmailTemplate(EmailTemplateDto emailTemplateDto)
        {
            try
            {
                var emailTemplate = _adatDBContext.EmailTemplates.Where(o => o.Id == emailTemplateDto.Id).FirstOrDefault();

                if (emailTemplate != null)
                {
                    _adatDBContext.EmailTemplates.Update(AutoMapping.Mapper.Map<EmailTemplate>(emailTemplateDto));
                    _adatDBContext.SaveChanges();
                    return "country Item Updated Successfully.";
                }
                else
                {
                    return "country Item Updation Failed";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string UpdateMasterApprovalStatus(MasterApprovalStatus masterApprovalStatus)
        {
            try
            {
                //_adatDBContext.MasterApprovalStatuses.Update(AutoMapping.Mapper.Map<MasterApprovalStatus>(masterApprovalStatusDto));
                _adatDBContext.MasterApprovalStatuses.Update(masterApprovalStatus);
                _adatDBContext.SaveChanges();
                return "Master approval status entry created successfully.";
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string UpdateMasterOnboardingType(MasterOnBoardingType masterOnboardingType)
        {
            try
            {
                //_adatDBContext.MasterOnBoardingTypes.Update(AutoMapping.Mapper.Map<MasterApprovalStatus>(masterOnboardingTypeDto));
                _adatDBContext.MasterOnBoardingTypes.Update(masterOnboardingType);
                _adatDBContext.SaveChanges();
                return "Master approval status entry created successfully.";
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string UpdateMasterListedType(MasterListedType masterListedType)
        {
            try
            {
                var masterListed = _adatDBContext.MasterListedTypes.Where(o => o.Id == masterListedType.Id).FirstOrDefault();
                if (masterListed != null)
                {
                    masterListed.Id = masterListedType.Id;
                    masterListed.Type = masterListedType.Type;
                    _adatDBContext.MasterListedTypes.Update(masterListed);
                    _adatDBContext.SaveChanges();
                    return "Master listed type updated successfully.";
                }
                else
                {

                    return "Master listed type Updation Failed";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }
        public string UpdateMasterCompanyType(MasterCompanyType masterCompanyType)
        {
            try
            {
                var masterCompany = _adatDBContext.MasterCompanyTypes.Where(o => o.Id == masterCompanyType.Id).FirstOrDefault();
                if (masterCompany != null)
                {
                    masterCompany.Id = masterCompanyType.Id;
                    masterCompany.Type = masterCompanyType.Type;
                    _adatDBContext.MasterCompanyTypes.Update(masterCompany);
                    _adatDBContext.SaveChanges();
                    return "MasterCompanyType updated successfully.";
                }
                else
                {

                    return "MasterCompanyType Updation Failed";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }
        public string UpdateIndustry(MasterIndustry masterIndustry)
        {
            try
            {
                if (masterIndustry != null)
                {
                    _adatDBContext.MasterIndustries.Update(masterIndustry);
                    _adatDBContext.SaveChanges();
                    return "Master industry updated successfully.";
                }
                else
                {

                    return "Master industry updation Failed";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }
        public string UpdateRiskType(MasterRiskType masterRiskType)
        {
            try
            {
                if (masterRiskType != null)
                {
                    _adatDBContext.MasterRiskTypes.Update(masterRiskType);
                    _adatDBContext.SaveChanges();
                    return "Master risk updated successfully.";
                }
                else
                {

                    return "Master risk updation Failed";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }

        public string GetMasterApprovalStatusByStatusId(int statusId)
        {
            try
            {
                return _adatDBContext.MasterApprovalStatuses.ToList().Where(p => p.Id == statusId).FirstOrDefault().StatusName;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        #endregion

        #region Common - Create
        public string CreateCountry(MasterCountryDto country)
        {
            try
            {


                if (country != null)
                {
                    _adatDBContext.MasterCountries.Add(AutoMapping.Mapper.Map<MasterCountry>(country));
                    _adatDBContext.SaveChanges();
                    return "country Created Successfully.";
                }
                else
                {
                    return "country Creation Failed";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }
        public string CreateState(MasterStateDto state)
        {
            try
            {

                if (state != null)
                {
                    _adatDBContext.MasterStates.Add(AutoMapping.Mapper.Map<MasterState>(state));
                    _adatDBContext.SaveChanges();
                    return "state Created Successfully.";
                }
                else
                {
                    return "state Creation Failed";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string CreateCity(MasterCityDto city)
        {
            try
            {


                if (city != null)
                {
                    _adatDBContext.MasterCities.Add(AutoMapping.Mapper.Map<MasterCity>(city));
                    _adatDBContext.SaveChanges();
                    return "city Created Successfully.";
                }
                else
                {
                    return "city Creation Failed";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string CreateMasterService(MasterServiceDto masterServiceDto)
        {
            try
            {


                if (masterServiceDto != null)
                {
                    _adatDBContext.MasterServices.Add(AutoMapping.Mapper.Map<MasterService>(masterServiceDto));
                    _adatDBContext.SaveChanges();
                    return "Service Created Successfully.";
                }
                else
                {
                    return "Service Creation Failed";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }
        public string CreateMasterServiceStatus(MasterServiceStatusDto masterServiceStatusDto)
        {
            try
            {


                if (masterServiceStatusDto != null)
                {
                    _adatDBContext.MasterServiceStatuses.Add(AutoMapping.Mapper.Map<MasterServiceStatus>(masterServiceStatusDto));
                    _adatDBContext.SaveChanges();
                    return "Service Created Successfully.";
                }
                else
                {
                    return "Service Creation Failed";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }
        public string CreateMasterBrancheStatusDto(MasterBrancheStatusDto masterBrancheStatusDto)
        {
            try
            {


                if (masterBrancheStatusDto != null)
                {
                    _adatDBContext.MasterBranchStatuses.Add(AutoMapping.Mapper.Map<MasterBranchStatus>(masterBrancheStatusDto));
                    _adatDBContext.SaveChanges();
                    return "Branch Created Successfully.";
                }
                else
                {
                    return "Branch Creation Failed";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }
        public string CreateEmailNotification(EmailNotificationDto emailNotificationDto)
        {
            try
            {
                if (emailNotificationDto != null)
                {
                    _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(emailNotificationDto));
                    _adatDBContext.SaveChanges();
                    return "EmailNotification Created Successfully.";
                }
                else
                {
                    return "EmailNotification Creation Failed";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }
        public string CreateEmailTemplate(EmailTemplateDto emailTemplateDto)
        {
            try
            {
                if (emailTemplateDto != null)
                {
                    _adatDBContext.EmailTemplates.Add(AutoMapping.Mapper.Map<EmailTemplate>(emailTemplateDto));
                    _adatDBContext.SaveChanges();
                    return "EmailNotification Created Successfully.";
                }
                else
                {
                    return "EmailNotification Creation Failed";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string CreateMasterApprovalStatus(MasterApprovalStatus masterApprovalStatus)
        {
            try
            {
                //_adatDBContext.MasterApprovalStatuses.Add(AutoMapping.Mapper.Map<MasterApprovalStatus>(masterApprovalStatusDto));
                _adatDBContext.MasterApprovalStatuses.Add(masterApprovalStatus);
                _adatDBContext.SaveChanges();
                return "Master approval status entry created successfully.";
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public string CreateMasterListedType(MasterListedType masterListedType)
        {
            try
            {

                _adatDBContext.MasterListedTypes.Add(masterListedType);
                _adatDBContext.SaveChanges();
                return "Master listed type created successfully.";
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }
        public string CreateMasterCompanyType(MasterCompanyType masterCompanyType)
        {
            try
            {
                _adatDBContext.MasterCompanyTypes.Add(masterCompanyType);
                _adatDBContext.SaveChanges();
                return "Master company  type created successfully.";
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }
        public string CreateIndustry(MasterIndustry masterIndustry)
        {
            try
            {
                _adatDBContext.MasterIndustries.Add(masterIndustry);
                _adatDBContext.SaveChanges();
                return "Master industry  created successfully.";
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }
        public string CreateRiskType(MasterRiskType masterRiskType)
        {
            try
            {
                _adatDBContext.MasterRiskTypes.Add(masterRiskType);
                _adatDBContext.SaveChanges();
                return "Master risk type  created successfully.";
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }
        public string CreateMasterOnboardingType(MasterOnBoardingType masterOnboardingTypeDto)
        {
            try
            {
                _adatDBContext.MasterOnBoardingTypes.Update(masterOnboardingTypeDto);
                _adatDBContext.SaveChanges();
                return "Master onboard entry created successfully.";
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }

        public APIResponseDTO<GetSectionsByPackIdResponseDto> GetSectionsByPackId(int packId)
        {
            var ApiResponse = new APIResponseDTO<GetSectionsByPackIdResponseDto>();
            GetSectionsByPackIdResponseDto response = new GetSectionsByPackIdResponseDto();
            response.sectionsList = new List<MasterAfBasePackSectionConfigDto>();
            response.ctrlRelModifiableList = new List<MasterAfCtrlRelConfig>();
            try
            {
                response.sectionsList = AutoMapping.Mapper.Map<List<MasterAfBasePackSectionConfigDto>>(_adatDBContext.MasterAfBasePackSectionConfigs.Where(p => p.PackId == packId && (p.SectionCode == "1010000" || p.SectionCode == "1020000" || p.SectionCode == "1060000" || p.SectionCode == "1800000" || p.SectionCode == "2020000" || p.SectionCode == "2030000")).ToList());
                foreach (var items in response.sectionsList)
                {
                    items.subsectionDetails = AutoMapping.Mapper.Map<List<MasterAfBasePackSectionDetailDto>>(_adatDBContext.MasterAfBasePackSectionDetailsConfigs.Where(p => p.BasePackSectionConfigId == items.Id).ToList());
                }

                response.ctrlRelModifiableList = _adatDBContext.MasterAfCtrlRelConfigs.ToList();
                ApiResponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(ApiResponse, 200, null, null);
                ApiResponse.Result = response;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                ApiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(ApiResponse, Helper.Constants.InternalServerErrorCode, null, ex.Message);

                // _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                //throw ex;
            }
            return ApiResponse;
        }

        public List<MasterAfBasePackSectionDetailDto> GetSubSectionsSectionsBySectionConfigId(int sectionConfigId)
        {
            try
            {
                var response = AutoMapping.Mapper.Map<List<MasterAfBasePackSectionDetailDto>>(_adatDBContext.MasterAfBasePackSectionDetailsConfigs.Where(p => p.BasePackSectionConfigId == sectionConfigId).ToList());
                return response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }

        public string TestRows(int Count)
        {
            try
            {
                List<TestTable> Test = new List<TestTable>();
                for (int i = 0; i < Count; i++)
                {
                    TestTable tt = new TestTable();
                    tt.Name = "Test";
                    Test.Add(tt);
                }

                //_adatDBContext.TestTables.AddRange(Test);
                //_adatDBContext.SaveChanges();
                return "Success";
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }



        #endregion

        public string GetToastMessage(string module, string key)
        {
            var toastMessage = _adatDBContext.ToasterMessages.FirstOrDefault(m => m.ToasterKey == key && m.Module == module);
            var message = toastMessage.ToasterMessage1;
            return message;
        }

        public List<ToasterMessageDto> GetToastDetails1()
        {
            try
            {
                var toasterMessages = _adatDBContext.ToasterMessages.ToList();
                var toasterMessagesDto = AutoMapping.Mapper.Map<List<ToasterMessageDto>>(toasterMessages);
                return toasterMessagesDto;
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }

        public List<ToasterMessageDto> GetToastMessageByModule(string module)
        {
            try
            {
                var toastMessage = _adatDBContext.ToasterMessages.Where(m => m.Module == module).ToList();
                var toasterMessagesDto = AutoMapping.Mapper.Map<List<ToasterMessageDto>>(toastMessage);

                return toasterMessagesDto;
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }

        public Dictionary<string, ToasterMessageDto> GetToastDetails()
        {
            try
            {
                var toasterMessages = _adatDBContext.ToasterMessages.ToList();
                var toasterMessagesDto = AutoMapping.Mapper.Map<List<ToasterMessageDto>>(toasterMessages);

                Dictionary<string, ToasterMessageDto> respone = new Dictionary<string, ToasterMessageDto>();


                respone = toasterMessagesDto.GroupBy(m => m.ToasterKey).ToDictionary(mm => mm.Key, mm => mm.FirstOrDefault());


                return respone;
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }

        public string GetToasterMessage(string toasterKey)
        {
            try
            {
                var toastermessage = _adatDBContext.ToasterMessages.Where(m => m.ToasterKey == toasterKey).Select(x => x.ToasterMessage1).FirstOrDefault();
                return toastermessage;
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }
        public APIResponseDTO<List<MasterEngagementOnBoardingType>> GetMasterEngOnbTypes()
        {
            var Response = new APIResponseDTO<List<MasterEngagementOnBoardingType>>();
            try
            {
                var onBoardingTypes = _adatDBContext.MasterEngagementOnBoardingTypes.ToList();
                Response.Result = onBoardingTypes;
                Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.SuccessCode, null, null);
            }
            catch (Exception Ex)
            {
                Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.InternalServerErrorCode, null, Ex.Message);
            }
            return Response;
        }
        public APIResponseDTO<List<MasterEngagementUserStatus>> GetMasterEngUsersStatus()
        {
            var Response = new APIResponseDTO<List<MasterEngagementUserStatus>>();
            try
            {
                Response.Result = _adatDBContext.MasterEngagementUserStatuses.ToList();
                Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.SuccessCode, null, null);
            }
            catch (Exception Ex)
            {
                Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.InternalServerErrorCode, null, Ex.Message);
            }
            return Response;
        }

        public APIResponseDTO<List<MasterStFactorsDto>> GetMasterStAdditionalFactors()
        {
            var response = new APIResponseDTO<List<MasterStFactorsDto>>();
            try
            {
                var stFactors = _adatDBContext.MasterStAdditionalFactors.ToList();
                var stFactorDto = stFactors.Select(f => new MasterStFactorsDto
                {
                    Id = f.Id,
                    FactorName = f.FactorName,
                }).ToList();

                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = stFactorDto;

            }
            catch (Exception Ex)
            {
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, Ex.Message);
            }
            return response;
        }
    }
}


