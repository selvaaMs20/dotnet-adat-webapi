using ADATAuditProcessApp.AzureStorage;
using ADATAuditProcessApp.Repository.Definitions;
using ADATAuditProcessApp.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ADAT.Domain.DBModels;
using ADAT.Application.APIModels;
using ADAT.Application.APIModels.CommonRepo;
using System.Collections.Generic;

namespace ADATAuditProcessApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommonController : ControllerBase
    {

        private readonly ICommonRepository _commonRepository;
        private readonly APIErrorHelper _aPIErrorHelper;
        private readonly AppRemoteConfig _appRemoteConfig;
        public CommonController(ICommonRepository commonRepository, APIErrorHelper aPIErrorHelper, IOptions<AppRemoteConfig> remoteConfigSettings)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _appRemoteConfig = remoteConfigSettings.Value;
            _commonRepository = commonRepository ??
                throw new ArgumentNullException(nameof(commonRepository));
        }

        [HttpGet]
        [Route("GetRemoteConfig")]
        public IActionResult GetRemoteConfig()
        {
            try
            {
                return Ok(_appRemoteConfig);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpGet]
        [Route("TestAPIToCreateRows/{count}")]
        public IActionResult TestAPIToCreateRows(int count)
        {
            try
            {
                return Ok(_commonRepository.TestRows(count));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetMasterEngagementTypes")]
        public IActionResult GetMasterEngagementTypes()
        {
            try
            {
                var response = _commonRepository.GetMasterEngagementTypes();
                return StatusCode(response.ResponseCode, response);

               // return Ok(_commonRepository.GetMasterEngagementTypes());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetMasterLegalStatuses")]
        public IActionResult GetMasterLegalStatuses()
        {
            try
            {
                var response = _commonRepository.GetMasterLegalStatuses();
                return StatusCode(response.ResponseCode, response);

                //  return Ok(_commonRepository.GetMasterLegalStatuses());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetMasterQueries")]
        public IActionResult GetMasterQueries()
        {
            try
            {
                var response = _commonRepository.GetMasterQueries();
                return StatusCode(response.ResponseCode, response);

                // return Ok(_commonRepository.GetMasterQueries());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }



        [HttpGet]
        [Route("GetMasterApplicableAccountingStandard")]
        public IActionResult GetMasterApplicableAccountingStandard()
        {
            try
            {
                var response = _commonRepository.GetMasterApplicableAccountingStandard();
                return StatusCode(response.ResponseCode, response);


                //return Ok(_commonRepository.GetMasterApplicableAccountingStandard());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetMasterApplicableAuditingStandard")]
        public IActionResult GetMasterApplicableAuditingStandard()
        {
            try
            {
                return Ok(_commonRepository.GetMasterApplicableAuditingStandard());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetMasterEngagementRoles")]
        public IActionResult GetMasterEngagementRoles()
        {
            try
            {
                return Ok(_commonRepository.GetMasterEngagementRoles());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetMasterEngagementCategory")]
        public IActionResult GetMasterEngagementCategory()
        {
            try
            {
                return Ok(_commonRepository.GetMasterEngagementCategory());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpGet]
        [Route("UploadImage")]
        public IActionResult UploadImage()
        {
            try
            {
                AzureStorageBlob azureStorageBlob = new AzureStorageBlob();
                azureStorageBlob.UploadImage("", "");
                //SharePointHelper sharePointHelper = new SharePointHelper();
                //sharePointHelper.UploadFileInSharePointSite();
                return Ok();

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("DownloadImage")]
        public async Task<IActionResult> DownloadImage()
        {
            try
            {
                AzureStorageBlob azureStorageBlob = new AzureStorageBlob();
                azureStorageBlob.DownloadImage("");
                return Ok();

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }




        [HttpGet]
        [Route("GetDesignationsFromPrivilege/{privilegeId}")]
        public IActionResult GetDesignationsFromPrivilege(int privilegeId)
        {
            try
            {
                var response = _commonRepository.GetDesignationsFromPrivilege(privilegeId);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpPost]
        [Route("CreateCountry")]

        public IActionResult CreateCountry([FromBody] MasterCountryDto country)
        {
            try
            {
                return Ok(_commonRepository.CreateCountry(country));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpPost]
        [Route("CreateState")]
        public IActionResult CreateState([FromBody] MasterStateDto state)
        {
            try
            {
                return Ok(_commonRepository.CreateState(state));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }



        [HttpPost]
        [Route("CreateCity")]
        public IActionResult CreateCity([FromBody] MasterCityDto city)
        {
            try
            {
                return Ok(_commonRepository.CreateCity(city));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateMasterService")]
        public IActionResult CreateMasterService([FromBody] MasterServiceDto masterServiceDto)
        {
            try
            {
                return Ok(_commonRepository.CreateMasterService(masterServiceDto));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateMasterServiceStatus")]
        public IActionResult CreateMasterServiceStatus([FromBody] MasterServiceStatusDto masterServiceStatusDto)
        {
            try
            {
                return Ok(_commonRepository.CreateMasterServiceStatus(masterServiceStatusDto));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateMasterBrancheStatusDto")]
        public IActionResult CreateMasterBrancheStatusDto([FromBody] MasterBrancheStatusDto masterBrancheStatusDto)
        {
            try
            {
                return Ok(_commonRepository.CreateMasterBrancheStatusDto(masterBrancheStatusDto));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateEmailNotification")]
        public IActionResult CreateEmailNotification([FromBody] EmailNotificationDto emailNotificationDto)
        {
            try
            {
                return Ok(_commonRepository.CreateEmailNotification(emailNotificationDto));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpPost]
        [Route("CreateEmailTemplate")]
        public IActionResult CreateEmailTemplate([FromBody] EmailTemplateDto emailTemplateDto)
        {
            try
            {
                return Ok(_commonRepository.CreateEmailTemplate(emailTemplateDto));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateMasterOnboardingType")]
        public IActionResult CreateMasterOnboardingType([FromBody] MasterOnBoardingType masterOnBoardingType)
        {
            try
            {
                return Ok(_commonRepository.CreateMasterOnboardingType(masterOnBoardingType));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateMasterApprovalStatus")]
        public IActionResult CreateMasterApprovalStatus([FromBody] MasterApprovalStatus masterApprovalStatus)
        {
            try
            {
                return Ok(_commonRepository.CreateMasterApprovalStatus(masterApprovalStatus));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }




        [HttpGet]
        [Route("GetCountry")]
        public IActionResult GetCountry()
        {
            try
            {
                var response = _commonRepository.GetCountry();
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }

        [HttpGet]
        [Route("GetStates")]
        public IActionResult GetStates()
        {
            try
            {
                var response = _commonRepository.GetStates();
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }

        [HttpGet]
        [Route("GetCities")]
        public IActionResult GetCities()
        {
            try
            {
                var response = _commonRepository.GetCities();
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }

        [HttpGet]
        [Route("GetCityByState")]
        public IActionResult GetCityByState(int id)
        {
            try
            {
                var response = _commonRepository.GetCityByState(id);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }

        [HttpGet]
        [Route("GetStateByCountry")]
        public IActionResult GetStateByCountry(int id)
        {
            try
            {
                var response = _commonRepository.GetStateByCountry(id);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }

        [HttpGet]
        [Route("GetMenuItems")]
        public IActionResult GetMenuItems()
        {
            try
            {
                var response = _commonRepository.GetMenuItems();
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetMasterUserTypes")]
        public IActionResult GetMasterUserTypes()
        {
            try
            {
                var response = _commonRepository.GetMasterUserTypes();
                return StatusCode(response.ResponseCode, response);

                // return Ok(_commonRepository.GetMasterUserTypes());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetMasterUserStatuses")]
        public IActionResult GetMasterUserStatuses()
        {
            try
            {
                return Ok(_commonRepository.GetMasterUserStatuses());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetMasterClientAppointmentStatus")]
        public IActionResult GetMasterClientAppointmentStatus()
        {
            try
            {
                var response = _commonRepository.GetMasterClientAppointmentStatus();
                return StatusCode(response.ResponseCode, response);

                //return Ok(_commonRepository.GetMasterClientAppointmentStatus());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetMasterDesignations")]
        public IActionResult GetMasterDesignations()
        {
            try
            {
                var response = _commonRepository.GetMasterDesignations();
                return StatusCode(response.ResponseCode, response);

                // return Ok(_commonRepository.GetMasterDesignations());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpGet]
        [Route("GetMasterPrivileges")]
        public IActionResult GetMasterPrivileges()
        {
            try
            {
                var response = _commonRepository.GetMasterPrivileges();
                return StatusCode(response.ResponseCode, response);

                //return Ok(_commonRepository.GetMasterPrivileges());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpGet]
        [Route("GetMasterService")]
        public IActionResult GetMasterService()
        {
            try
            {
                var response = _commonRepository.GetMasterService();
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }

        [HttpGet]
        [Route("GetMasterServiceStatus")]
        public IActionResult GetMasterServiceStatus()
        {
            try
            {
                var response = _commonRepository.GetMasterServiceStatus();
                return StatusCode(response.ResponseCode, response);

                // return Ok(_commonRepository.GetMasterServiceStatus());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpGet]
        [Route("GetMasterBrancheStatus")]
        public IActionResult GetMasterBrancheStatus()
        {
            try
            {
                return Ok(_commonRepository.GetMasterBrancheStatus());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }

        [HttpGet]
        [Route("GetEmailTemplates")]
        public IActionResult GetEmailTemplates()
        {
            try
            {
                return Ok(_commonRepository.GetEmailTemplates());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }

        [HttpGet]
        [Route("GetAllMasterApprovalStatus")]
        public IActionResult GetAllMasterApprovalStatus()
        {
            try
            {
                var response = _commonRepository.GetAllMasterApprovalStatus();
                return StatusCode(response.ResponseCode, response);

                // return Ok(_commonRepository.GetAllMasterApprovalStatus());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }


        [HttpGet]
        [Route("GetMasterApprovalStatusByOnboardingTypeId/{OnboardingTypeId}")]
        public IActionResult GetMasterApprovalStatusByOnboardingTypeId(int OnboardingTypeId)
        {
            try
            {
                return Ok(_commonRepository.GetMasterApprovalStatusByOnboardingTypeId(OnboardingTypeId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }


        [HttpGet]
        [Route("GetAllMasterOnboardingType")]
        public IActionResult GetAllMasterOnboardingType()
        {
            try
            {
                return Ok(_commonRepository.GetAllMasterOnboardingType());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }





        [HttpPut]
        [Route("UpdateCountry")]
        public IActionResult UpdateCountry([FromBody] MasterCountry country)
        {
            try
            {
                return Ok(_commonRepository.UpdateCountry(country));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }



        [HttpPut]
        [Route("UpdateState")]
        public IActionResult UpdateState([FromBody] MasterStateDto state)
        {
            try
            {
                return Ok(_commonRepository.UpdateState(state));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }



        [HttpPut]
        [Route("UpdateCity")]
        public IActionResult UpdateCity([FromBody] MasterCityDto city)
        {
            try
            {
                return Ok(_commonRepository.UpdateCity(city));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPut]
        [Route("UpdateMasterService")]
        public IActionResult UpdateMasterService([FromBody] MasterServiceDto masterServiceDto)
        {
            try
            {
                return Ok(_commonRepository.UpdateMasterService(masterServiceDto));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPut]
        [Route("UpdateMasterServiceStatus")]
        public IActionResult UpdateMasterServiceStatus([FromBody] MasterServiceStatusDto masterServiceStatusDto)
        {
            try
            {
                return Ok(_commonRepository.UpdateMasterServiceStatus(masterServiceStatusDto));

            }

            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPut]
        [Route("UpdateMasterBrancheStatus")]
        public IActionResult UpdateUpdateMasterBrancheStatusCity([FromBody] MasterBrancheStatusDto masterBrancheStatusDto)
        {
            try
            {
                return Ok(_commonRepository.UpdateMasterBrancheStatus(masterBrancheStatusDto));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpPut]
        [Route("UpdateEmailTemplate")]
        public IActionResult UpdateEmailTemplate([FromBody] EmailTemplateDto emailTemplateDto)
        {
            try
            {
                return Ok(_commonRepository.UpdateEmailTemplate(emailTemplateDto));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPut]
        [Route("UpdateMasterApprovalStatus")]
        public IActionResult UpdateMasterApprovalStatus([FromBody] MasterApprovalStatus masterApprovalStatus)
        {
            try
            {
                return Ok(_commonRepository.UpdateMasterApprovalStatus(masterApprovalStatus));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        [HttpPut]
        [Route("UpdateMasterOnboardingType")]
        public IActionResult UpdateMasterOnboardingType([FromBody] MasterOnBoardingType masterOnBoardingType)
        {
            try
            {
                return Ok(_commonRepository.UpdateMasterOnboardingType(masterOnBoardingType));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }



        [HttpGet]
        [Route("GetAllMasterListedTypes")]
        public IActionResult GetAllListedTypes()
        {
            try
            {
                return Ok(_commonRepository.GetAllListedTypes());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }
        [HttpGet]
        [Route("GetAllMasterCompanyTypes")]
        public IActionResult GetAllCompanyTypes()
        {
            try
            {
                var response = _commonRepository.GetAllCompanyTypes();
                return StatusCode(response.ResponseCode, response);

                //return Ok(_commonRepository.GetAllCompanyTypes());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }
        [HttpGet]
        [Route("GetAllMasterIndustry")]
        public IActionResult GetAllIndustry()
        {
            try
            {
                var response = _commonRepository.GetAllIndustry();
                return StatusCode(response.ResponseCode, response);

                //return Ok(_commonRepository.GetAllIndustry());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }

        [HttpGet]
        [Route("GetAllMasterRiskTypes")]
        public IActionResult GetAllRiskTypes()
        {
            try
            {
                return Ok(_commonRepository.GetRiskTypes());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }


        }


        [HttpPost]
        [Route("CreateMasterListedType")]
        public IActionResult CreateMasterListedType([FromBody] MasterListedType masterListedType)
        {
            try
            {
                return Ok(_commonRepository.CreateMasterListedType(masterListedType));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpPost]
        [Route("CreateMasterCompanyType")]
        public IActionResult CreateMasterCompanyType([FromBody] MasterCompanyType masterCompanyType)
        {
            try
            {
                return Ok(_commonRepository.CreateMasterCompanyType(masterCompanyType));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("CreateMasterIndustry")]
        public IActionResult CreateMasterIndustry([FromBody] MasterIndustry masterIndustry)
        {
            try
            {
                return Ok(_commonRepository.CreateIndustry(masterIndustry));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpPost]
        [Route("CreateMasterRiskType")]
        public IActionResult CreateMasterRiskType([FromBody] MasterRiskType masterRiskType)
        {
            try
            {
                return Ok(_commonRepository.CreateRiskType(masterRiskType));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }



        [HttpPut]
        [Route("UpdateMasterListedType")]
        public IActionResult UpdateMasterListedType([FromBody] MasterListedType masterListedType)
        {
            try
            {
                return Ok(_commonRepository.UpdateMasterListedType(masterListedType));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpPut]
        [Route("UpdateMasterCompanyType")]
        public IActionResult UpdateMasterCompanyType([FromBody] MasterCompanyType masterCompanyType)
        {
            try
            {
                return Ok(_commonRepository.UpdateMasterCompanyType(masterCompanyType));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpPut]
        [Route("UpdateMasterIndustry")]
        public IActionResult UpdateMasterIndustry([FromBody] MasterIndustry masterIndustry)
        {
            try
            {
                return Ok(_commonRepository.UpdateIndustry(masterIndustry));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpPut]
        [Route("UpdateMasterRiskType")]
        public IActionResult UpdateMasterRiskType([FromBody] MasterRiskType masterRiskType)
        {
            try
            {
                return Ok(_commonRepository.UpdateRiskType(masterRiskType));


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetMasterApprovalStatusByStatusId")]
        public IActionResult GetMasterApprovalStatusByStatusId(int statusId)
        {
            try
            {

                return Ok(_commonRepository.GetMasterApprovalStatusByStatusId(statusId));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }

        [HttpGet]
        [Route("GetSectionsByPackId")]
        public IActionResult GetSectionsByPackId(int packId)
        {
            try
            {
                var response = _commonRepository.GetSectionsByPackId(packId);
                return StatusCode(response.ResponseCode, response);

              //  return Ok(_commonRepository.GetSectionsByPackId(packId));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpGet]
        [Route("GetMasterNature")]
        public IActionResult GetMasterNature()
        {
            try
            {
                var response = _commonRepository.GetNatures();
                return StatusCode(response.ResponseCode, response);

                //  return Ok(_commonRepository.GetSectionsByPackId(packId));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetSubSectionsSectionsBySectionConfigId")]
        public IActionResult GetSubSectionsSectionsBySectionConfigId(int sectionConfigId)
        {
            try
            {
                return Ok(_commonRepository.GetSubSectionsSectionsBySectionConfigId(sectionConfigId));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetMasterEngagementRiskClasses")]
        public IActionResult GetMasterEngagementRiskClasses()
        {
            try
            {
                var response = _commonRepository.GetMasterEngagementRiskClasses();
                return StatusCode(response.ResponseCode, response);

                //return Ok(_commonRepository.GetMasterEngagementRiskClasses());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("toastMessage")]
        public IActionResult GetToastMessage(string module, string key)
        {
            try
            {
                return Ok(_commonRepository.GetToastMessage(module, key));

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpGet]
        [Route("ToastDetails")]
        public IActionResult GetToastDetail()
        {
            try
            {
                return Ok(_commonRepository.GetToastDetails());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetMessageByModule")]
        public IActionResult GetToastMessageByModule(string module)
        {
            try
            {
                return Ok(_commonRepository.GetToastMessageByModule(module));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpGet]
        [Route("GetMasterEngOnboardTypes")]
        public IActionResult GetMasterEngOnboardTypes()
        {
            try
            {
                return Ok(_commonRepository.GetMasterEngOnbTypes());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpGet]
        [Route("MasterEngUsersStatus")]
        public IActionResult MasterEngUsersStatus()
        {
            try
            {
                return Ok(_commonRepository.GetMasterEngUsersStatus());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(APIResponseDTO<List<MasterStFactorsDto>>))]
        [Route("MasterStAdditionalFactors")]
        public IActionResult MasterStAdditionalFactors()
        {
            try
            {
                var response = _commonRepository.GetMasterStAdditionalFactors();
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
