using ADAT.Application.ADONET;
using ADAT.Application.ADONET.Interface;
using ADAT.Application.APIModels;
using ADAT.Application.Helper;
using ADAT.Application.Repository;
using ADAT.Application.Repository.Definitions;
using ADAT.Domain.DBModels;
using ADATAuditProcessApp.DBModels;
using ADATAuditProcessApp.Helper;
using ADATAuditProcessApp.Helper.Interface;
using ADATAuditProcessApp.Helpers;
using ADATAuditProcessApp.Mapper;
using ADATAuditProcessApp.Repository.Definitions;
using AngleSharp.Io;
using Azure;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.News.DataModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SampleProjectAPI.Models;
using Spire.Pdf.General.Paper.Uof;
using System;
using System.Linq;
using System.Net.Http.Headers;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using static ADAT.Application.Helper.ToastMessagesConstants;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ADATAuditProcessApp.Repository
{
    public class EngagementOnBoardingRepository : IEngagementOnBoardingRepository
    {
        private readonly ADATDBContext _adatDBContext;
        private readonly APIErrorHelper _aPIErrorHelper;
        private readonly ICommonService _commonService;
        private readonly AppSettings _appSettings;
        public SharePointHelper sharePointHelper;
        public GraphHelper _graphHelper;
        private readonly IBLDal _blDal;
        private readonly IDateTimeConverterRepository _dateTimeConverterRepository;

        public EngagementOnBoardingRepository(ADATDBContext adatDBContext, APIErrorHelper aPIErrorHelper, IOptions<AppSettings> appSettings, ICommonService commonService, GraphHelper graphHelper, IBLDal bLDal, IDateTimeConverterRepository dateTimeConverterRepository)// IConfiguration configuration)

        {
            _aPIErrorHelper = aPIErrorHelper;
            //_configuration = configuration;
            _appSettings = appSettings.Value;
            _commonService = commonService;
            _adatDBContext = adatDBContext ??
                throw new ArgumentNullException(nameof(adatDBContext));
            sharePointHelper = new SharePointHelper(_aPIErrorHelper, _appSettings);
            _graphHelper = graphHelper;
            _blDal = bLDal;
            _dateTimeConverterRepository = dateTimeConverterRepository;


        }

        public APIResponseDTO<MessageResponse> CreateEngagementDetailsWorklist(EngagementDetailsWorklistDto engagementDetailsWorklistDto)
        {
            var apiResponse = new APIResponseDTO<MessageResponse>();
            MessageResponse response = new MessageResponse();
            try
            {
                if (engagementDetailsWorklistDto != null)
                {
                    var engagementDetailsWorklist = _adatDBContext.EngagementDetailsWorklists.Where(p => p.EngagementDetailsId == engagementDetailsWorklistDto.EngagementDetailsId).OrderBy(p => p.Versions).ToList().LastOrDefault();

                    var engagemnetDetails = _adatDBContext.EngagementDetails.Where(p => p.Id == engagementDetailsWorklistDto.EngagementDetailsId).FirstOrDefault();

                    if (engagemnetDetails != null)
                    {
                        if (engagementDetailsWorklist != null)
                        {
                            if (engagementDetailsWorklist != null && engagementDetailsWorklist.Versions > 0)
                                engagementDetailsWorklistDto.Versions = engagementDetailsWorklist.Versions + 1;
                            else
                                engagementDetailsWorklistDto.Versions = 1;

                            var engagementWorkListMapper = AutoMapping.Mapper.Map<EngagementDetailsWorklist>(engagementDetailsWorklistDto);
                            engagementWorkListMapper.Level = engagementDetailsWorklistDto.Level;
                            _adatDBContext.EngagementDetailsWorklists.Add(engagementWorkListMapper);
                            _adatDBContext.SaveChanges();

                            engagemnetDetails.EngagementApprovalStatusId = engagementDetailsWorklistDto.StatusId;
                            engagemnetDetails.LastApprovalUserId = engagementDetailsWorklistDto.ApprovalUserId;
                            engagemnetDetails.LastModifiedUserId = engagementDetailsWorklistDto.ApprovalUserId;

                            if (engagementDetailsWorklistDto.Level == 1)
                            {
                                engagemnetDetails.Level1ApprovalUserId = engagementDetailsWorklistDto.ApprovalUserId;
                                engagemnetDetails.Level1ApprovalTimeStamp = DateTime.Now;
                            }
                            else if (engagementDetailsWorklistDto.Level == 2)
                            {
                                engagemnetDetails.Level2ApprovalUserId = engagementDetailsWorklistDto.ApprovalUserId;
                                engagemnetDetails.Level2ApprovalTimeStamp = DateTime.Now;
                            }
                            _adatDBContext.EngagementDetails.Update(AutoMapping.Mapper.Map<EngagementDetail>(engagemnetDetails)).Property(p => p.Id).IsModified = false;
                            _adatDBContext.SaveChanges();

                            var status = _adatDBContext.MasterApprovalStatuses.Where(p => p.Id == engagemnetDetails.EngagementApprovalStatusId).Select(p => p.StatusName).FirstOrDefault();

                            if (status != null && engagementDetailsWorklistDto.Level == 2)
                            {
                                apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.SuccessCode, Constants.EOB_TA_AFCR_Create_Suc, null);
                                apiResponse.ResponseMessage = apiResponse.ResponseMessage.Replace(EngagementPlaceHolders.RequestId, engagemnetDetails.EngagementCode.ToString()).Replace(EngagementPlaceHolders.Status, status);
                            }
                            else
                            {
                                apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.SuccessCode, Constants.EOBR_Create_Suc, null);
                                apiResponse.ResponseMessage = apiResponse.ResponseMessage.Replace(EngagementPlaceHolders.RequestId, engagemnetDetails.EngagementCode.ToString()).Replace(EngagementPlaceHolders.Status, status);
                                //response.Title = "Success: Engagement OnBoarding Request <<span class=\"request_id\">" + engagemnetDetails.EngagementCode + "</span>> " + status;
                                //response.SubTitle = " Notification sent to Creator,Manager(s) and Partner(s) ";
                            }

                            if (engagementDetailsWorklistDto.EmailNotificationDto != null && engagementDetailsWorklistDto.EmailNotificationDto.MailTo != null && engagementDetailsWorklistDto.StatusId != Constants.Draft)
                            {
                                if (!string.IsNullOrEmpty(engagemnetDetails.EngagementCode))
                                    engagementDetailsWorklistDto.EmailNotificationDto.MailBody = engagementDetailsWorklistDto.EmailNotificationDto.MailBody.Replace("*RequestID*", engagemnetDetails.EngagementCode);
                                else
                                    engagementDetailsWorklistDto.EmailNotificationDto.MailBody = engagementDetailsWorklistDto.EmailNotificationDto.MailBody.Replace("*RequestID*", "");

                                _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(engagementDetailsWorklistDto.EmailNotificationDto));
                                _adatDBContext.SaveChanges();
                            }

                            if (engagementDetailsWorklistDto.StatusId == Constants.Approved && engagementDetailsWorklistDto.Level == 1)
                            {
                                engagemnetDetails.ApprovalLevel = engagementDetailsWorklistDto.Level;
                                engagemnetDetails.EngagementApprovalStatusId = Constants.SaveAsDraft;
                                _adatDBContext.EngagementDetails.Update(AutoMapping.Mapper.Map<EngagementDetail>(engagemnetDetails)).Property(p => p.Id).IsModified = false;
                                _adatDBContext.SaveChanges();
                                // move eng team details from parent engagement if the onboarding type is remediation
                                if (engagemnetDetails.OnboardingType == EngagementOnbTypes.Remediation || engagemnetDetails.OnboardingType == EngagementOnbTypes.Restatement)
                                {
                                    var parentEngagement = _adatDBContext.EngagementDetails.Where(x => x.EngagementCode == engagemnetDetails.ParentEngagementId).FirstOrDefault();
                                    var parentEngagementTeamDetails = _adatDBContext.EngagementTeamDetails.Where(x => x.EngagementDetailsId == parentEngagement.Id).ToList();

                                    foreach (var TeamDetail in parentEngagementTeamDetails)
                                    {
                                        TeamDetail.Id = 0;
                                        TeamDetail.EngagementDetailsId = engagemnetDetails.Id;
                                        TeamDetail.EngagementCode = engagemnetDetails.EngagementCode;
                                    }
                                    _adatDBContext.EngagementTeamDetails.AddRange(parentEngagementTeamDetails);
                                    _adatDBContext.SaveChanges();

                                    MappingEngSection_Rem_Res(engagemnetDetails);
                                }
                                else
                                    MappingEngSection(engagemnetDetails.AuditFileBasePackId.Value, engagemnetDetails);

                            }

                            if (engagementDetailsWorklistDto.StatusId == Constants.Approved && engagementDetailsWorklistDto.Level == 2)
                            {
                                MappingRiskAppicability_Rem_Res(engagemnetDetails);
                                string siteUrl = _appSettings.SPBaseUrl + "/sites/{firmCode}/{auditRequestId}";
                                var auditFirmDetail = _adatDBContext.AuditFirmClientDetails.Where(x => x.Id == engagemnetDetails.AuditFirmClientDetailsId).FirstOrDefault();
                                string? auditRequestId = string.Empty;
                                string? firmCode = string.Empty;

                                if (auditFirmDetail != null)
                                {
                                    auditRequestId = auditFirmDetail?.AuditClientRequestId;
                                    firmCode = _adatDBContext.AuditFirmDetails.FirstOrDefault(x => x.Id == auditFirmDetail.FirmDetailsId)?.FirmCode;
                                    var engagementTeams = _adatDBContext.EngagementTeamDetails.Where(x => x.EngagementDetailsId == engagementDetailsWorklistDto.EngagementDetailsId && x.Status == EngagementTeamUsersStatus.Active);
                                    var partners = engagementTeams.Where(x => x.EngagementDesignationId == Constants.EngagementPartner || x.EngagementDesignationId == Constants.EngagementManager).Select(x => x.UserId).ToList();
                                    if (firmCode != null && auditRequestId != null)
                                    {
                                        EngagementActivity engagementActivity = new EngagementActivity();
                                        engagementActivity.EngagementActivityType = Constants.Creation;
                                        engagementActivity.EngagementId = engagementDetailsWorklistDto.EngagementDetailsId;
                                        engagementActivity.Status = Constants.New;
                                        engagementActivity.Partners = string.Join(",", partners.Where(p => !string.IsNullOrEmpty(p)));
                                        engagementActivity.Users = string.Join(",", engagementTeams.Select(x => x.UserId).Where(u => !string.IsNullOrEmpty(u)));
                                        engagementActivity.EngagementCode = engagemnetDetails.EngagementCode;
                                        engagementActivity.SiteUrl = siteUrl.Replace(EngagementPlaceHolders.FirmCode, firmCode).Replace(EngagementPlaceHolders.AuditRequestId, auditRequestId);
                                        _adatDBContext.EngagementActivities.Add(engagementActivity);
                                        _adatDBContext.SaveChanges();
                                    }
                                }
                                engagemnetDetails.ApprovalLevel = engagementDetailsWorklistDto.Level;
                                _adatDBContext.EngagementDetails.Update(AutoMapping.Mapper.Map<EngagementDetail>(engagemnetDetails)).Property(p => p.Id).IsModified = false;
                                _adatDBContext.SaveChanges();
                            }
                        }

                        else
                        {
                            //Cancelling the engagement Onboarding request by the created user itself before submitting for approval  
                            if (engagemnetDetails.EngagementApprovalStatusId == Constants.Draft && engagementDetailsWorklistDto.StatusId == Constants.Cancelled)
                            {
                                engagementDetailsWorklistDto.Versions = Constants.VersionOne;
                                var statusName = _adatDBContext.MasterApprovalStatuses.FirstOrDefault(x => x.Id == engagementDetailsWorklistDto.StatusId).StatusName;
                                var engagementWorkListMapper = AutoMapping.Mapper.Map<EngagementDetailsWorklist>(engagementDetailsWorklistDto);

                                engagementWorkListMapper.Level = engagementDetailsWorklistDto.Level;
                                _adatDBContext.EngagementDetailsWorklists.Add(engagementWorkListMapper);

                                engagemnetDetails.EngagementApprovalStatusId = engagementDetailsWorklistDto.StatusId;
                                _adatDBContext.EngagementDetails.Update(engagemnetDetails);
                                _adatDBContext.SaveChanges();

                                apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.SuccessCode, Constants.EOB_TA_AFCR_Create_Suc, null);
                                apiResponse.ResponseMessage = apiResponse.ResponseMessage.Replace(EngagementPlaceHolders.RequestId, engagemnetDetails.EngagementCode.ToString()).Replace(EngagementPlaceHolders.Status, statusName);
                            }
                        }
                    }
                }
                else
                    apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.BadRequestCode, Constants.EOB_Create_Appr_Fail, null);
                apiResponse.Result = response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return apiResponse;
        }
        private void MappingEngSection_Rem_Res(EngagementDetail engDetails)
        {
            try
            {
                var ParentEngagement = _adatDBContext.EngagementDetails.Where(x => x.EngagementCode == engDetails.ParentEngagementId).FirstOrDefault();
                var RemAFSectionConfigs = _adatDBContext.EngagementAfSectionConfigs.Where(x => x.EngagementDetailsId == ParentEngagement.Id).ToList();

                foreach (var engAFSec in RemAFSectionConfigs)
                {
                    var subsections = _adatDBContext.EngagementAfSectionDetailsConfigs.Where(x => x.SectionCode == engAFSec.SectionCode && x.EngagementDetailsId == ParentEngagement.Id).ToList();
                    engAFSec.Id = 0;
                    engAFSec.EngagementDetailsId = engDetails.Id;
                    engAFSec.EngagementFileId = engDetails.EngagementCode + engAFSec.SectionCode;
                    // this flag will be true based on users choic
                    //if (engDetails.OnboardingType.ToLower() == Constants.Remediation.ToLower())
                    //{
                    //    engAFSec.RemFlg = true;
                    //}else if(engDetails.OnboardingType.ToLower() == Constants.Restatement.ToLower())
                    //{
                    //    engAFSec.ResFlg = true;
                    //}
                    _adatDBContext.EngagementAfSectionConfigs.Add(engAFSec);
                    _adatDBContext.SaveChanges();

                    foreach (var subsection in subsections)
                    {
                        subsection.Id = 0;
                        subsection.EngagementCode = engDetails.EngagementCode;
                        subsection.EngagementDetailsId = engDetails.Id;
                        subsection.EngAfsectionConfigId = engAFSec.Id;
                    }
                    _adatDBContext.EngagementAfSectionDetailsConfigs.AddRange(subsections);
                    _adatDBContext.SaveChanges();
                }

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        private void MappingEngSection(int PackId, EngagementDetail engDetails)
        {
            try
            {
                var af_SectionConfig = _adatDBContext.MasterAfBasePackSectionConfigs.Where(k => k.PackId == PackId).ToList();
                var engagementAFSectionConfig = AutoMapping.Mapper.Map<List<EngagementAfSectionConfig>>(af_SectionConfig);

                foreach (var item in engagementAFSectionConfig)
                {
                    item.Id = 0;
                    item.EngagementDetailsId = engDetails.Id;
                    item.EngagementFileId = engDetails.EngagementCode + item.SectionCode;

                    //Section Rule for ICFR
                    if (item.SectionCategory == Constants.part1)
                        item.ControlRelianceFlg = isIncluded(SectionRules.RuleIcfr, engDetails.Id);


                    if (item.AuditInScope.ToLower() == SectionRules.Rule)
                    {
                        if (item.RuleId != null)
                        {
                            item.RuleId = item.RuleId.Replace("\r\n", "");
                            item.InscopeFlg = isIncluded(item.RuleId, engDetails.Id);
                        }
                    }
                    else
                        item.InscopeFlg = true;
                }
                //adding all sections
                _adatDBContext.EngagementAfSectionConfigs.AddRange(engagementAFSectionConfig);
                _adatDBContext.SaveChanges();
                List<EngagementRiskConfiguration> engagementRiskConfigurations = MappingRiskAppicability(engDetails).Result;

                foreach (var section in engagementAFSectionConfig)
                {
                    var engagementSubSectionList = new List<EngagementAfSectionDetailsConfig>();
                    var af_SectionDetails = _adatDBContext.MasterAfBasePackSectionDetailsConfigs.Where(k => k.PackId == engDetails.AuditFileBasePackId && k.SectionCode == section.SectionCode).ToList();

                    if (af_SectionDetails != null && af_SectionDetails.Count > 0)
                        engagementSubSectionList.AddRange(AutoMapping.Mapper.Map<List<EngagementAfSectionDetailsConfig>>(af_SectionDetails));

                    var consumingSectionList = _adatDBContext.MasterAfConSectionExclusionConfigs.Where(p => p.SectionCode == section.SectionCode && p.PackId == section.PackId).ToList();
                    EngagementRiskConfiguration engagementRiskConfiguration = new EngagementRiskConfiguration();
                    engagementRiskConfiguration = engagementRiskConfigurations.FirstOrDefault(k => k.SectionNo == section.SectionCode);
                    //Check Rule
                    foreach (var engSubSection in engagementSubSectionList)
                    {
                        engSubSection.Id = 0;
                        engSubSection.EngagementDetailsId = engDetails.Id;
                        engSubSection.EngagementCode = engDetails.EngagementCode;
                        engSubSection.EngAfsectionConfigId = section.Id;

                        if (section.InscopeFlg == false)
                            engSubSection.InclusionFlg = false;
                        else
                        {
                            if (consumingSectionList != null && consumingSectionList.Count > 0)
                            {
                                var consumingSubSection = consumingSectionList.FirstOrDefault(k => (k.SubSectionCode == null || k.SubSectionCode == engSubSection.SubSectionCode) && (k.DocCode == null || k.DocCode == engSubSection.DocumentCode));

                                if (consumingSubSection != null)
                                {
                                    if (consumingSubSection.ExclusionRuleId.ToLower() == SectionRules.RuleOET.ToLower())
                                        engSubSection.InclusionFlg = section.InscopeFlg == false ? false : section.SectionCategory == Constants.Mandatory
                                                ? !(engDetails?.IcfrreportingApplicableFlg == false)
                                                : !(engDetails.IcfrreportingApplicableFlg == false && section.ControlRelianceFlg == false);
                                    else
                                        engSubSection.InclusionFlg = isIncluded(consumingSubSection.ExclusionRuleId, engDetails.Id);

                                    if (engSubSection.InclusionFlg == true && engagementRiskConfiguration != null && engSubSection.RiskStep != null && section.SectionCategory == Constants.part1)
                                        engSubSection.InclusionFlg = CheckInclusionByRiskApplicability(engSubSection.RiskStep, engagementRiskConfiguration);
                                }
                                else if (engagementRiskConfiguration != null && engSubSection.RiskStep != null && section.SectionCategory == Constants.part1)
                                    engSubSection.InclusionFlg = CheckInclusionByRiskApplicability(engSubSection.RiskStep, engagementRiskConfiguration);
                                else
                                    engSubSection.InclusionFlg = true;
                            }
                            else if (engagementRiskConfiguration != null && engSubSection.RiskStep != null && section.SectionCategory == Constants.part1)
                                engSubSection.InclusionFlg = CheckInclusionByRiskApplicability(engSubSection.RiskStep, engagementRiskConfiguration);
                            else
                                engSubSection.InclusionFlg = true;
                        }
                        // Afsection detailid is configured in AutoMapping engSubSection.AfsectionDetailId
                    }
                    _adatDBContext.EngagementAfSectionDetailsConfigs.AddRange(engagementSubSectionList);
                    _adatDBContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        private async Task<List<EngagementRiskConfiguration>> MappingRiskAppicability(EngagementDetail engagemnetDetails)
        {
            try
            {
                List<EngagementRiskConfiguration> engagementRiskConfigurations = new List<EngagementRiskConfiguration>();
                var engSubsections = _adatDBContext.EngagementAfSectionConfigs.Where(x => x.EngagementDetailsId == engagemnetDetails.Id && x.InscopeFlg == true).ToList();
                engagementRiskConfigurations = await RiskConfigurationUpdates(engagemnetDetails, engSubsections);
                return engagementRiskConfigurations;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        private async Task<List<EngagementRiskConfiguration>> MappingRiskAppicability_Rem_Res(EngagementDetail engagemnetDetails)
        {
            try
            {
                List<EngagementRiskConfiguration> engagementRiskConfigurations = new List<EngagementRiskConfiguration>();
                List<EngagementAfSectionConfig> engSubsections = new List<EngagementAfSectionConfig>();

                if (engagemnetDetails.OnboardingType == EngagementOnbTypes.Remediation)
                    engSubsections = _adatDBContext.EngagementAfSectionConfigs.Where(x => x.EngagementDetailsId == engagemnetDetails.Id && x.InscopeFlg == true && x.RemFlg == true).ToList();
                else if (engagemnetDetails.OnboardingType == EngagementOnbTypes.Restatement)
                    engSubsections = _adatDBContext.EngagementAfSectionConfigs.Where(x => x.EngagementDetailsId == engagemnetDetails.Id && x.InscopeFlg == true && x.ResFlg == true).ToList();
                engagementRiskConfigurations = await RiskConfigurationUpdates(engagemnetDetails, engSubsections);
                return engagementRiskConfigurations;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        private bool CheckInclusionByRiskApplicability(string riskStep, EngagementRiskConfiguration engagementRiskConfiguration)
        {
            try
            {
                if (riskStep == "UAB")
                {
                    return engagementRiskConfiguration.Uabapplicability != null ? (bool)engagementRiskConfiguration.Uabapplicability : false;
                }
                else if (riskStep == "ST")
                {
                    return engagementRiskConfiguration.Stapplicability != null ? (bool)engagementRiskConfiguration.Stapplicability : false;
                }
                else if (riskStep == "OET")
                {
                    return engagementRiskConfiguration.Oetapplicability != null ? (bool)engagementRiskConfiguration.Oetapplicability : false;
                }
                else if (riskStep == "UP")
                {
                    return engagementRiskConfiguration.Upapplicability != null ? (bool)engagementRiskConfiguration.Upapplicability : false;
                }
                else if (riskStep == "UC")
                {
                    return engagementRiskConfiguration.Ucapplicability != null ? (bool)engagementRiskConfiguration.Ucapplicability : false;
                }
                else if (riskStep == "DIA")
                {
                    return engagementRiskConfiguration.Diapplicability != null ? (bool)engagementRiskConfiguration.Diapplicability : false;
                }
                else if (riskStep == "APA(OE)")
                {
                    return engagementRiskConfiguration.Apaoeapplicability != null ? (bool)engagementRiskConfiguration.Apaoeapplicability : false;
                }
                else if (riskStep == "APA(ST)")
                {
                    return engagementRiskConfiguration.Apastapplicability != null ? (bool)engagementRiskConfiguration.Apastapplicability : false;
                }
                else if (riskStep == "RAP")
                {
                    return engagementRiskConfiguration.Rapapplicability != null ? (bool)engagementRiskConfiguration.Rapapplicability : false;
                }
                else if (riskStep == "UITL(UAU)")
                {
                    return engagementRiskConfiguration.UitlUaeapplicability != null ? (bool)engagementRiskConfiguration.UitlUaeapplicability : false;
                }
                else if (riskStep == "UITL(KFA)")
                {
                    return engagementRiskConfiguration.UitlKfaapplicability != null ? (bool)engagementRiskConfiguration.UitlKfaapplicability : false;
                }
                else if (riskStep == "UITL(RAIT)")
                {
                    return engagementRiskConfiguration.UitlRaitapplicability != null ? (bool)engagementRiskConfiguration.UitlRaitapplicability : false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }

        }
        private bool isIncluded(string ruleId, int engDetailId)
        {
            try
            {
                List<string> exclusionRuleId = ruleId.Trim().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();

                var engDetails = _adatDBContext.EngagementDetails.FirstOrDefault(x => x.Id == engDetailId);

                switch (exclusionRuleId.FirstOrDefault())
                {
                    case SectionRules.RuleCaro:
                        return engDetails.CaroapplicableFlg ?? false;

                    case SectionRules.RuleComAct:
                        return engDetails.CompActComplianceApplicableFlg ?? false;

                    case SectionRules.RuleEqcr:
                        return engDetails.EqcrapplicabiltyFlg ?? false;

                    case SectionRules.RuleFa:
                        return engDetails.FreshAppointmentFlg ?? false;

                    case SectionRules.RuleIcfr:
                        return engDetails.IcfrreportingApplicableFlg ?? false;

                    case SectionRules.RuleJa:
                        return engDetails.JointAuditFlg ?? false;

                    case SectionRules.RuleMar:
                        return engDetails.ModAudRepFlag ?? false;

                    default:
                        var sections = _adatDBContext.MasterAfGenSectionExclusionConfigs.Where(p => exclusionRuleId.Contains(p.ExclusionRuleId)).ToList();
                        if (sections != null && sections.Count > 0)
                        {
                            var checkAllTrue = sections.All(section =>
                            {
                                var sectionInclusion = _adatDBContext.EngagementAfSectionConfigs
                                    .Any(p => p.EngagementDetailsId == engDetailId && p.SectionCode == section.SectionCode && p.InscopeFlg == true);
                                return sectionInclusion;
                            });

                            return checkAllTrue;
                        }
                        else
                        {
                            return false;
                        }
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        public APIResponseDTO<EngagementAFSectionConfigDto> SaveSubSectionDetailsBySectionCode(EngagementAFSectionConfigDto engSecConfig, bool InScopeValue = true) //Inscope value will be given as inpit
        {
            var Apiresponse = new APIResponseDTO<EngagementAFSectionConfigDto>();
            EngagementAFSectionConfigDto response = new EngagementAFSectionConfigDto();

            try
            {
                if (engSecConfig != null)
                {
                    var engagementAFSectionConfig = AutoMapping.Mapper.Map<EngagementAfSectionConfig>(engSecConfig);
                    _adatDBContext.EngagementAfSectionConfigs.Update(engagementAFSectionConfig).Property(p => p.Id).IsModified = false;
                    _adatDBContext.SaveChanges();
                    EngagementRiskConfiguration riskConfig = CheckRiskConfigurationsToUpdate(engagementAFSectionConfig).Result;
                    ApplySectionRule(engagementAFSectionConfig, riskConfig);
                    if (engSecConfig.SectionAllocationDtos != null)
                    {
                        if (engSecConfig.SectionAllocationDtos.engagementSectionAllocationList != null && engSecConfig.SectionAllocationDtos.engagementSectionAllocationList.Count > 0)
                        {
                            List<string> preparerUsers = new List<string>();
                            List<EngagementAfDocumentAllocation> engAfDocAllocationList = new List<EngagementAfDocumentAllocation>();

                            foreach (var secAllocation in engSecConfig.SectionAllocationDtos.engagementSectionAllocationList)
                                if (secAllocation.engagementRoleId == Constants.Preparer && secAllocation.userId != null)
                                    preparerUsers.Add(secAllocation.userId);

                            if (engSecConfig.subsectionDetails != null && engSecConfig.subsectionDetails.Count > 0)
                            {
                                foreach (var subsection in engSecConfig.subsectionDetails)
                                {

                                    if (subsection.DocumentCode != null)
                                    {
                                        foreach (var preparer in preparerUsers)
                                        {
                                            EngagementAfDocumentAllocation engagementAfDocumentAllocation = new EngagementAfDocumentAllocation();
                                            engagementAfDocumentAllocation.PackId = subsection.PackId;
                                            engagementAfDocumentAllocation.EngagementDetailsId = subsection.EngagementDetailsId;
                                            engagementAfDocumentAllocation.SectionCode = subsection.SectionCode;
                                            engagementAfDocumentAllocation.EngAfSectionConfigId = subsection.EngAfsectionConfigId;
                                            engagementAfDocumentAllocation.DocumentCode = subsection.DocumentCode;
                                            engagementAfDocumentAllocation.UserId = preparer;
                                            engagementAfDocumentAllocation.EngagementRoleId = Constants.Preparer;
                                            engagementAfDocumentAllocation.UserRights = Constants.Edit;
                                            engagementAfDocumentAllocation.Status = EngagementTeamUsersStatus.Active;
                                            engagementAfDocumentAllocation.EngAfSectionDetailConfigId = subsection.Id;
                                            engAfDocAllocationList.Add(engagementAfDocumentAllocation);
                                        }
                                    }
                                }
                                _adatDBContext.EngagementAfDocumentAllocations.AddRange(engAfDocAllocationList);
                                _adatDBContext.SaveChanges();
                            }
                        }

                        _adatDBContext.EngagementAfSectionAllocations.UpdateRange(AutoMapping.Mapper.Map<List<EngagementAfSectionAllocation>>(engSecConfig.SectionAllocationDtos.engagementSectionAllocationList));
                        _adatDBContext.SaveChanges();
                    }
                    _adatDBContext.SaveChangesAsync();
                    var engAFSection = _adatDBContext.EngagementAfSectionConfigs.Where(p => p.Id == engSecConfig.Id).FirstOrDefault();
                    response = AutoMapping.Mapper.Map<EngagementAFSectionConfigDto>(engAFSection);
                    //BASEPACKID
                    //var masterUIIndication = _adatDBContext.MasterAfBasePackSectionConfigs.Where(p => p.PackId == engSecConfig.PackId && p.Id == engSecConfig.AfBasePackSectionConfigId).FirstOrDefault();
                    var masterUIIndication = _adatDBContext.MasterAfBasePackSectionConfigs.Where(p => p.PackId == engSecConfig.PackId && p.SectionCode == engSecConfig.SectionCode).FirstOrDefault();
                    response.CtrlRelUi = masterUIIndication.CtrlRelUi;
                    response.TbUi = masterUIIndication.TbUi;
                    response.MaterialUi = masterUIIndication.MaterialUi;
                    response.QualUi = masterUIIndication.QualUi;
                    response.InScopeUi = masterUIIndication.InScopeUi;
                    response.SectionAllocationDtos = new EngagemenSectionAllocationDtos();
                    response.SectionAllocationDtos.engagementSectionAllocationList = new List<EngagementAfSectionAllocationDto>();
                    //BASEPACKID
                    var engAFSectionDetails = _adatDBContext.EngagementAfSectionDetailsConfigs.Where(p => p.EngAfsectionConfigId == engagementAFSectionConfig.Id).ToList();
                    // var engAFSectionDetails = _adatDBContext.EngagementAfSectionDetailsConfigs.Where(p => p.SectionCode == engagementAFSectionConfig.SectionCode && p.PackId == engagementAFSectionConfig.PackId && p.EngagementDetailsId == engagementAFSectionConfig.EngagementDetailsId).ToList();
                    response.subsectionDetails = AutoMapping.Mapper.Map<List<EngagementAFSectionDetailConfigDto>>(engAFSectionDetails);
                    var engAFSectionAllocation = _adatDBContext.EngagementAfSectionAllocations.Where(p => p.EngAfsectionConfigId == engagementAFSectionConfig.Id).ToList();

                    if (engSecConfig.SectionAllocationDtos?.IdsToRemove?.Count > 0)
                    {
                        var engagementSectionAllocationToRemove = engAFSectionAllocation.Where(p => engSecConfig.SectionAllocationDtos.IdsToRemove.Contains(p.Id));
                        _adatDBContext.EngagementAfSectionAllocations.RemoveRange(engagementSectionAllocationToRemove);
                        _adatDBContext.SaveChanges();
                    }

                    if (engAFSectionAllocation != null && engAFSectionAllocation.Count > 0)

                        foreach (var allocation in engAFSectionAllocation)
                        {
                            var allocationDto = new EngagementAfSectionAllocationDto
                            {
                                id = allocation.Id,
                                engagementDetailsId = allocation.EngagementDetailsId,
                                engagementCode = allocation.EngagementCode,
                                engAfsectionConfigId = allocation.EngAfsectionConfigId,
                                engagementRoleId = allocation.EngagementRoleId,
                                userId = allocation.UserId,
                                status = allocation.Status
                            };

                            allocationDto.userName = !string.IsNullOrEmpty(allocationDto.userId)
                                ? GetUserNameForSectionAllocation(allocationDto.userId, response.EngagementDetailsId)
                                : null;

                            response.SectionAllocationDtos.engagementSectionAllocationList.Add(allocationDto);
                        }

                }
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                Apiresponse.Result = response;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return Apiresponse;

        }

        private string? GetUserNameForSectionAllocation(string? userId, int? engDetailsId)
        {

            var engDetail = _adatDBContext.EngagementDetails
                            .Include(o => o.AuditFirmClientDetails)
                            .FirstOrDefault(o => o.Id == engDetailsId);

            if (engDetail?.AuditFirmClientDetails == null)
                return null;

            var firmDetailsId = engDetail.AuditFirmClientDetails.FirmDetailsId;
            var userPrivilege = _adatDBContext.UserPrivileges
                .FirstOrDefault(o => o.UserId == userId && o.RequestId == firmDetailsId);

            return userPrivilege?.UserName;
        }

        public async Task<APIResponseDTO<EngagementAFSectionConfigDto>> GetSubSectionDetailsBySectionConfigId(int EngSecConfigId, bool InScopeValue) //Inscope value will be given as inpit
        {
            var Apiresponse = new APIResponseDTO<EngagementAFSectionConfigDto>();
            //In every section click also UI will send the corresponding Inscope value 
            //On InScope change also EngSecConfigId to be given as input
            EngagementAFSectionConfigDto response = new EngagementAFSectionConfigDto();
            try
            {
                var sectionInfo = _adatDBContext.EngagementAfSectionConfigs.Where(p => p.Id == EngSecConfigId).FirstOrDefault();

                if (sectionInfo != null)
                {
                    sectionInfo.InscopeFlg = InScopeValue;
                    _adatDBContext.EngagementAfSectionConfigs.Update(sectionInfo).Property(p => p.Id).IsModified = false;
                    _adatDBContext.SaveChanges();

                    var engAFSection = _adatDBContext.EngagementAfSectionConfigs.Where(p => p.Id == sectionInfo.Id).FirstOrDefault();
                    response = AutoMapping.Mapper.Map<EngagementAFSectionConfigDto>(engAFSection);

                    EngagementRiskConfiguration riskConfig = CheckRiskConfigurationsToUpdate(engAFSection).Result;
                    var resp = await ApplySectionRule(engAFSection, riskConfig);
                    var masterUIIndication = _adatDBContext.MasterAfBasePackSectionConfigs.Where(p => p.PackId == sectionInfo.PackId && p.SectionCode == sectionInfo.SectionCode).FirstOrDefault();
                    var engAFSectionDetails = _adatDBContext.EngagementAfSectionDetailsConfigs.Where(p => p.EngAfsectionConfigId == sectionInfo.Id).ToList();
                    var engAFSectionAllocation = _adatDBContext.EngagementAfSectionAllocations.Where(p => p.EngAfsectionConfigId == sectionInfo.Id).ToList();
                    var excludedSubsections = _adatDBContext.MasterAfConSectionExclusionConfigs.Where(p => p.SectionCode == sectionInfo.SectionCode).ToList();

                    response.CtrlRelUi = masterUIIndication.CtrlRelUi;
                    response.TbUi = masterUIIndication.TbUi;
                    response.MaterialUi = masterUIIndication.MaterialUi;
                    response.QualUi = masterUIIndication.QualUi;
                    response.InScopeUi = masterUIIndication.InScopeUi;
                    response.subsectionDetails = AutoMapping.Mapper.Map<List<EngagementAFSectionDetailConfigDto>>(engAFSectionDetails);
                    response.SectionAllocationDtos = new EngagemenSectionAllocationDtos();
                    if (engAFSectionAllocation != null && engAFSectionAllocation.Count > 0)
                        response.SectionAllocationDtos.engagementSectionAllocationList = AutoMapping.Mapper.Map<List<EngagementAfSectionAllocationDto>>(engAFSectionAllocation);
                    if (excludedSubsections != null && excludedSubsections.Count > 0)
                        response.ExcludedSubsectionDetails = AutoMapping.Mapper.Map<List<MasterAfConSectionExclusionConfig>>(excludedSubsections);
                }

                Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                Apiresponse.Result = response;
            }

            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return Apiresponse;
        }
        private async Task<string> ApplySectionRule(EngagementAfSectionConfig sectionInfo, EngagementRiskConfiguration engagementRiskConfiguration)
        {
            try
            {
                EngagementAFSectionConfigDto response = new EngagementAFSectionConfigDto();

                var EngSec = _adatDBContext.EngagementAfSectionConfigs.Where(p => p.Id == sectionInfo.Id).FirstOrDefault();
                var allOtherSubSections = _adatDBContext.EngagementAfSectionDetailsConfigs.Where(p => p.PackId == sectionInfo.PackId && p.EngagementDetailsId == sectionInfo.EngagementDetailsId && p.SectionCode != EngSec.SectionCode).ToList();
                var EngagementDetails = _adatDBContext.EngagementDetails.Where(p => p.Id == sectionInfo.EngagementDetailsId).FirstOrDefault();

                if (sectionInfo != null)
                {
                    response = AutoMapping.Mapper.Map<EngagementAFSectionConfigDto>(sectionInfo);

                    var masterAFSectionConfig = _adatDBContext.MasterAfBasePackSectionConfigs.Where(p => p.PackId == EngagementDetails.AuditFileBasePackId).ToList();
                    //BASEPACKID
                    //var masterUIIndication = masterAFSectionConfig.Where(p => p.Id == response.AfBasePackSectionConfigId).FirstOrDefault();
                    var masterUIIndication = masterAFSectionConfig.Where(p => p.SectionCode == response.SectionCode).FirstOrDefault();
                    response.CtrlRelUi = masterUIIndication.CtrlRelUi;
                    response.TbUi = masterUIIndication.TbUi;
                    response.MaterialUi = masterUIIndication.MaterialUi;
                    response.QualUi = masterUIIndication.QualUi;
                    response.InScopeUi = masterUIIndication.InScopeUi;
                    var subsectionDetails = _adatDBContext.EngagementAfSectionDetailsConfigs.Where(p => p.PackId == sectionInfo.PackId && p.EngagementDetailsId == sectionInfo.EngagementDetailsId && p.EngAfsectionConfigId == sectionInfo.Id).ToList();
                    var SubSectionConsumption = _adatDBContext.MasterAfConSectionExclusionConfigs.Where(p => p.SectionCode == EngSec.SectionCode && p.PackId == EngSec.PackId).ToList();

                    if (subsectionDetails != null && subsectionDetails.Count > 0)
                    {
                        foreach (var items in subsectionDetails)
                        {
                            bool ruleConsumed = false;
                            ruleConsumed = SubSectionConsumption.Exists(k => (k.SubSectionCode == null || k.SubSectionCode == items.SubSectionCode) && (k.DocCode == null || k.DocCode == items.DocumentCode));

                            if (!ruleConsumed)
                                items.InclusionFlg = EngSec.InscopeFlg; //If subsection or Doc is not affected by any other rule

                            if (!ruleConsumed && items.InclusionFlg == true && engagementRiskConfiguration != null && items.RiskStep != null && sectionInfo.SectionCategory == Constants.part1)
                                items.InclusionFlg = CheckInclusionByRiskApplicability(items.RiskStep, engagementRiskConfiguration);
                        }
                    }
                    _adatDBContext.EngagementAfSectionDetailsConfigs.UpdateRange(subsectionDetails);
                    // _adatDBContext.Entry(subsectionDetails).State = EntityState.Modified;
                    // _adatDBContext.SaveChanges();


                    //Check if section exclusion is creating any rule
                    var secExclusionGen = _adatDBContext.MasterAfGenSectionExclusionConfigs.Where(p => p.PackId == sectionInfo.PackId && p.SectionCode == sectionInfo.SectionCode).FirstOrDefault();

                    //Rule is getting generated

                    if (secExclusionGen != null)
                    {
                        //RECHECK - As of now not adding the rule id in EngRuleConf Table - TBD if we have to do this operation
                        var SectionsConsumingRule = _adatDBContext.MasterAfConSectionExclusionConfigs.Where(p => p.ExclusionRuleId == secExclusionGen.ExclusionRuleId && p.PackId == secExclusionGen.PackId).ToList();

                        foreach (var items in SectionsConsumingRule)
                        {
                            var conSubSection = _adatDBContext.EngagementAfSectionDetailsConfigs.Where(p => p.PackId == items.PackId && p.EngagementDetailsId == EngagementDetails.Id &&
                            (p.SubSectionCode == null || p.SubSectionCode == items.SubSectionCode) && (p.DocumentCode == null || p.DocumentCode == items.DocCode)).FirstOrDefault();
                            conSubSection.InclusionFlg = EngSec.InscopeFlg;

                            if (conSubSection.InclusionFlg == true && engagementRiskConfiguration != null && conSubSection.RiskStep != null && sectionInfo.SectionCategory == Constants.part1)
                            {
                                conSubSection.InclusionFlg = CheckInclusionByRiskApplicability(conSubSection.RiskStep, engagementRiskConfiguration);
                            }
                            _adatDBContext.EngagementAfSectionDetailsConfigs.Update(conSubSection).Property(p => p.Id).IsModified = false; ;
                        }
                        //Based on primary Chapter No
                        //foreach (var items in allOtherSubSections)
                        //{

                        //    if(!subsectionDetails.Contains(items))
                        //    {
                        //        if (items.SubSectionCode != null)
                        //        {
                        //            if (SectionsConsumingRule.Where(p => p.SectionCode == items.SectionCode).Select(p => p.SubSectionCode).Contains(items.SubSectionCode))
                        //            {
                        //                items.InclusionFlg = EngSec.InscopeFlg;
                        //               // break;
                        //            }
                        //        }
                        //        if (items.DocumentCode != null)
                        //        {
                        //            if (SectionsConsumingRule.Where(p => p.SectionCode == items.SectionCode).Select(p => p.DocCode).Contains(items.DocumentCode))
                        //            {
                        //                items.InclusionFlg = EngSec.InscopeFlg;
                        //                //break;
                        //            }
                        //        }
                        //    }

                        //}

                        // _adatDBContext.EngagementAfSectionDetailsConfigs.AsNoTracking();
                        // _adatDBContext.EngagementAfSectionDetailsConfigs.UpdateRange(allOtherSubSections);
                        // _adatDBContext.Entry(allSubSections).State = EntityState.Modified;

                        // _adatDBContext.SaveChanges();
                    }

                    //Check if section is consuming any rule
                    else
                    {
                        var sectionRules = _adatDBContext.MasterAfConSectionExclusionConfigs.Where(p => p.PackId == sectionInfo.PackId && p.SectionCode == sectionInfo.SectionCode).ToList();

                        if (sectionRules != null && sectionRules.Count > 0)
                        {
                            if (subsectionDetails != null && subsectionDetails.Count > 0)
                            {
                                //RECHECK - Instead of checking all subsection ins section .Choose exactly the subsection in section which is getting affected
                                foreach (var items in subsectionDetails)
                                {
                                    var ruleId = sectionRules.Where(p => (p.SubSectionCode == null || p.SubSectionCode == items.SubSectionCode)
                                    && (p.DocCode == null || p.DocCode == items.DocumentCode)).Select(y => y.ExclusionRuleId).FirstOrDefault();

                                    if (ruleId != null)
                                    {
                                        if (ruleId.ToLower() == SectionRules.RuleOET.ToLower())
                                            items.InclusionFlg = sectionInfo.InscopeFlg == false ? false : sectionInfo.SectionCategory == Constants.Mandatory
                                                ? !(EngagementDetails?.IcfrreportingApplicableFlg == false)
                                                : !(EngagementDetails?.IcfrreportingApplicableFlg == false && sectionInfo.ControlRelianceFlg == false);
                                        else
                                            items.InclusionFlg = isIncluded(ruleId, sectionInfo.EngagementDetailsId);
                                        if (items.InclusionFlg == true && engagementRiskConfiguration != null && items.RiskStep != null && sectionInfo.SectionCategory == Constants.part1)
                                        {
                                            items.InclusionFlg = CheckInclusionByRiskApplicability(items.RiskStep, engagementRiskConfiguration);
                                        }
                                    }
                                }
                                _adatDBContext.EngagementAfSectionDetailsConfigs.AsNoTracking();
                                _adatDBContext.EngagementAfSectionDetailsConfigs.UpdateRange(subsectionDetails);

                            }
                        }
                    }

                    //Null check  -if section doesnt have subsections or documents
                    _adatDBContext.SaveChanges();
                    response.subsectionDetails = AutoMapping.Mapper.Map<List<EngagementAFSectionDetailConfigDto>>(subsectionDetails);

                }
                return "";
                // return response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        public APIResponseDTO<List<EngagementTeamDetailDto>> GetUserUnderEngagement(int engagementDetailsId)
        {
            var response = new APIResponseDTO<List<EngagementTeamDetailDto>>();
            try
            {
                var result = _adatDBContext.EngagementTeamDetails.Where(p => p.EngagementDetailsId == engagementDetailsId && p.EngagementDesignationId <= 8).ToList();
                var eng = AutoMapping.Mapper.Map<List<EngagementTeamDetailDto>>(result);
                //RECHECK
                foreach (var items in eng)
                {
                    // items.UserName = _adatDBContext.UserDetails.Where(p => p.UserMailId == items.UserMailId).FirstOrDefault().UserName;
                    // items.PhoneNumber = _adatDBContext.UserDetails.Where(p => p.UserMailId == items.UserMailId).FirstOrDefault().PhoneNo;
                }
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = eng;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
            return response;
        }

        public EngagementDetailsWithOthers GetEngagementDetails(int engagementDetailsId, bool isSubSection)
        {
            try
            {
                EngagementDetailsWithOthers response = new EngagementDetailsWithOthers();
                response.engagementBranchDetailDto = new EngBranchDetailDtos();
                response.engagementTeamsDetailDto = new EngagementTeamsDetailDtos();
                //response.engagementBranchDetailDto.EngagementBranchDetailDtos = new List<EngagementBranchDetailDto>();
                var engagementDetail = _adatDBContext.EngagementDetails.Where(prop => prop.Id == engagementDetailsId).FirstOrDefault();

                if (engagementDetail != null)
                {
                    int? firmId = _adatDBContext.AuditFirmClientDetails.Where(p => p.Id == engagementDetail.AuditFirmClientDetailsId).Select(p => p.FirmDetailsId).FirstOrDefault();

                    response.engagementDetailsDto = AutoMapping.Mapper.Map<EngagementDetailsDto>(engagementDetail);
                    var engagementBranchDetail = _adatDBContext.EngagementBranchDetails.Where(p => p.EngagementDetailsId == engagementDetailsId).ToList();

                    if (engagementBranchDetail != null && engagementBranchDetail.Count > 0)
                    {
                        //Adding code to get branch details
                        response.engagementBranchDetailDto.engagementBranchDetailDtos = AutoMapping.Mapper.Map<List<EngBranchDetailDto>>(engagementBranchDetail);
                    }
                    var engagementTeamDetail = _adatDBContext.EngagementTeamDetails.Where(p => p.EngagementDetailsId == engagementDetailsId).ToList();

                    if (engagementTeamDetail != null && engagementTeamDetail.Count > 0)
                    {
                        var teamDtos = AutoMapping.Mapper.Map<List<EngagementTeamDetailDto>>(engagementTeamDetail);

                        foreach (var item in teamDtos)
                        {
                            var userDetails = _adatDBContext.UserPrivileges.Where(p => p.UserId == item.UserMailId && p.RequestId == firmId.Value);
                            item.UserName = userDetails.FirstOrDefault()?.UserName;
                            item.PhoneNumber = userDetails.FirstOrDefault()?.PhoneNo;
                            var privilegeId = userDetails.FirstOrDefault()?.PrivilegeId;
                            item.Privilege = _adatDBContext.MasterPrivileges.Where(x => x.Id == privilegeId).Select(x => x.Adatprivileges).FirstOrDefault();
                            var engagementRole = _adatDBContext.EngagementTeamDetails.Where(x => x.EngagementDesignationId == item.EngagementDesignationId && x.UserId == item.UserMailId).Select(x => x.EngagementDesignationId).FirstOrDefault();
                            item.EngagementRole = _adatDBContext.MasterEngagementRoles.Where(x => x.Id == engagementRole).Select(x => x.RoleName).FirstOrDefault();
                        }
                        response.engagementTeamsDetailDto.engagementTeamsDetailDtos = teamDtos;
                    }

                    var engagemenAFSectionConfig = _adatDBContext.EngagementAfSectionConfigs.Where(p => p.EngagementDetailsId == engagementDetailsId).ToList();
                    var masterAFSectionConfig = _adatDBContext.MasterAfBasePackSectionConfigs.Where(p => p.PackId == response.engagementDetailsDto.AuditFileBasePackId).ToList();

                    if (engagemenAFSectionConfig != null && engagemenAFSectionConfig.Count > 0)
                    {
                        response.engagementAFSectionConfigDto = AutoMapping.Mapper.Map<List<EngagementAFSectionConfigDto>>(engagemenAFSectionConfig);
                        var engRiskStatus = _adatDBContext.EngagementRiskStatuses.Where(x => x.EngCode == engagementDetail.EngagementCode).ToList();

                        foreach (var item in response.engagementAFSectionConfigDto)
                        {
                            //BASEPACKID
                            //var masterUIIndication = masterAFSectionConfig.Where(p => p.Id == item.AfBasePackSectionConfigId).FirstOrDefault();
                            var masterUIIndication = masterAFSectionConfig.Where(p => p.SectionCode == item.SectionCode).FirstOrDefault();
                            item.CtrlRelUi = masterUIIndication.CtrlRelUi;
                            item.TbUi = masterUIIndication.TbUi;
                            item.MaterialUi = masterUIIndication.MaterialUi;
                            item.QualUi = masterUIIndication.QualUi;
                            item.InScopeUi = masterUIIndication.InScopeUi;
                            item.IsUcCompleted = engRiskStatus.FirstOrDefault(x => x.ItemId == item.SectionCode && x.RiskProcess.ToLower() == Constants.UC.ToLower())?.IsCompletedOnce;
                            //item.InscopeFlg = masterUIIndication.InscopeFlgInclusion;
                            //item.TbinclusionFlg = masterUIIndication.TbflgInclusion;

                            if (isSubSection)
                            {
                                var engagemenAFSectionDetails = _adatDBContext.EngagementAfSectionDetailsConfigs.Where(p => p.EngagementDetailsId == engagementDetailsId && p.EngAfsectionConfigId == item.Id).ToList();

                                if (engagemenAFSectionDetails != null && engagemenAFSectionDetails.Count > 0)
                                    item.subsectionDetails = AutoMapping.Mapper.Map<List<EngagementAFSectionDetailConfigDto>>(engagemenAFSectionDetails);
                            }

                            var engagemenAFSectionAllocationList = _adatDBContext.EngagementAfSectionAllocations.Where(p => p.EngagementDetailsId == engagementDetailsId && p.EngAfsectionConfigId == item.Id).ToList();
                            item.SectionAllocationDtos = new EngagemenSectionAllocationDtos();

                            if (engagemenAFSectionAllocationList != null && engagemenAFSectionAllocationList.Count > 0)
                            {
                                item.SectionAllocationDtos.engagementSectionAllocationList = AutoMapping.Mapper.Map<List<EngagementAfSectionAllocationDto>>(engagemenAFSectionAllocationList);
                                var userPrivileges = _adatDBContext.UserPrivileges.ToList();

                                foreach (var EngAfSection in item.SectionAllocationDtos.engagementSectionAllocationList)
                                    EngAfSection.userName = userPrivileges.FirstOrDefault(x => x.UserId == EngAfSection.userId)?.UserName;

                            }
                        }
                    }
                    var engagemnetDetailsWorkList = _adatDBContext.EngagementDetailsWorklists.Where(p => p.EngagementDetailsId == engagementDetailsId).ToList();

                    if (engagemnetDetailsWorkList != null && engagemnetDetailsWorkList.Count > 0)
                    {
                        response.engagementDetailsWorklistDtos = AutoMapping.Mapper.Map<List<EngagementDetailsWorklistDto>>(engagemnetDetailsWorkList);
                        foreach (var worklist in response.engagementDetailsWorklistDtos)
                            worklist.ApprovalUserName = !string.IsNullOrEmpty(worklist.ApprovalUserId)
                            ? GetApprovalUserName(worklist.ApprovalUserId, response.engagementDetailsDto.AuditFirmClientDetailsId)
                            : null;
                    }

                }
                return response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }

        }

        #region Get Engagement Full Details 
        public EngagementDetailsWithOthers GetEngagementFullDetails(int engagementDetailsId, bool isSubSection)
        {
            try
            {
                EngagementDetailsWithOthers response = new EngagementDetailsWithOthers();
                response.engagementBranchDetailDto = new EngBranchDetailDtos();
                response.engagementTeamsDetailDto = new EngagementTeamsDetailDtos();

                //Get Engagement - Branch - Team - Work List
                response = GetEngagementDetailsWithTeamAndBranchAndWork(engagementDetailsId);

                //Get Engagement AF Section Config
                response.engagementAFSectionConfigDto = GetEngagementAFSectionConfig(engagementDetailsId, isSubSection, response.engagementDetailsDto.AuditFileBasePackId, response.engagementDetailsDto.EngagementCode);

                //Get User Privilege with Audit Firm Client
                response.engagementTeamsDetailDto.engagementTeamsDetailDtos = GetUserPrivilegeAFClient(response.engagementTeamsDetailDto.engagementTeamsDetailDtos, response.engagementDetailsDto.AuditFirmClientDetailsId);


                return response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }

        }

        private EngagementDetailsWithOthers GetEngagementDetailsWithTeamAndBranchAndWork(int engagementDetailsId)
        {

            try
            {
                EngagementDetailsWithOthers response = new EngagementDetailsWithOthers();
                response.engagementBranchDetailDto = new EngBranchDetailDtos();
                response.engagementTeamsDetailDto = new EngagementTeamsDetailDtos();

                var engagementMeta = (from engDetails in _adatDBContext.EngagementDetails

                                      join engBranchDetails in _adatDBContext.EngagementBranchDetails
                                      on engDetails.Id equals engBranchDetails.EngagementDetailsId

                                      join engTeamDetails in _adatDBContext.EngagementTeamDetails on engDetails.Id equals engTeamDetails.EngagementDetailsId into temp
                                      from engTeamDetails in temp.DefaultIfEmpty()

                                      join engWorkLists in _adatDBContext.EngagementDetailsWorklists on engDetails.Id equals engWorkLists.EngagementDetailsId into tempWork
                                      from engWorkLists in tempWork.DefaultIfEmpty()

                                      where engDetails.Id == engagementDetailsId
                                      select new
                                      {
                                          EngagementDetailsDto = engDetails,
                                          EngagementTeamDetail = engTeamDetails,
                                          EngagementBranchDetails = engBranchDetails,
                                          EngWorkLists = engWorkLists,

                                      }).ToList();

                var engagement = (from data in engagementMeta
                                  group data by new
                                  {
                                      data.EngagementDetailsDto,

                                  } into g
                                  select new
                                  {
                                      engagementDetailsDto = g.Select(x => x.EngagementDetailsDto).FirstOrDefault() != null ? AutoMapping.Mapper.Map<EngagementDetailsDto>(g.Select(x => x.EngagementDetailsDto).FirstOrDefault()) : null,
                                      engagementTeamsDetailDto = (g.Select(x => x.EngagementTeamDetail).FirstOrDefault() != null) ? AutoMapping.Mapper.Map<List<EngagementTeamDetailDto>>(g.Select(x => x.EngagementTeamDetail).GroupBy(x => x.Id).Select(x => x.FirstOrDefault()).ToList()) : null,
                                      engagementBranchDetailDtos = (g.Select(x => x.EngagementBranchDetails).FirstOrDefault() != null) ? AutoMapping.Mapper.Map<List<EngBranchDetailDto>>(g.Select(x => x.EngagementBranchDetails).GroupBy(x => x.Id).Select(x => x.FirstOrDefault()).ToList()) : null,
                                      engWorkLists = (g.Select(x => x.EngWorkLists).FirstOrDefault() != null) ? AutoMapping.Mapper.Map<List<EngagementDetailsWorklistDto>>(g.Select(x => x.EngWorkLists).GroupBy(x => x.Id).Select(x => x.FirstOrDefault()).ToList()) : null,

                                  }).FirstOrDefault();

                response.engagementDetailsDto = engagement.engagementDetailsDto;
                response.engagementBranchDetailDto.engagementBranchDetailDtos = engagement.engagementBranchDetailDtos;
                response.engagementTeamsDetailDto.engagementTeamsDetailDtos = engagement.engagementTeamsDetailDto;
                response.engagementDetailsWorklistDtos = engagement.engWorkLists;

                if (response.engagementDetailsDto != null)
                {
                    if (response.engagementDetailsWorklistDtos != null && response.engagementDetailsWorklistDtos.Count > 0)
                    {

                        foreach (var worklist in response.engagementDetailsWorklistDtos)
                            worklist.ApprovalUserName = !string.IsNullOrEmpty(worklist.ApprovalUserId)
                            ? GetApprovalUserName(worklist.ApprovalUserId, response.engagementDetailsDto.AuditFirmClientDetailsId)
                            : null;
                    }
                }


                return response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }

        }

        private List<EngagementAFSectionConfigDto> GetEngagementAFSectionConfig(int engagementDetailsId, bool isSubSection, int? AuditFileBasePackId, string? EngagementCode)
        {

            try
            {
                List<EngagementAFSectionConfigDto> response = new List<EngagementAFSectionConfigDto>();

                var afConfig = (from engAfSecConfig in _adatDBContext.EngagementAfSectionConfigs

                                join engAfSecConfigDetails in _adatDBContext.EngagementAfSectionDetailsConfigs on engAfSecConfig.Id equals engAfSecConfigDetails.EngAfsectionConfigId into temp
                                from engAfSecConfigDetails in temp.DefaultIfEmpty()

                                where engAfSecConfig.EngagementDetailsId == engagementDetailsId
                                select new
                                {
                                    EngagementAfSecConfig = engAfSecConfig,
                                    EngAfSecConfigDetails = engAfSecConfigDetails,
                                }).ToList();

                var af = (from data in afConfig
                          group data by new
                          {
                              data.EngagementAfSecConfig.EngagementDetailsId,

                          } into g
                          select new
                          {
                              engagemenAFSectionConfig = g.Select(x => x.EngagementAfSecConfig).Count() > 0 ? AutoMapping.Mapper.Map<List<EngagementAFSectionConfigDto>>(g.Select(x => x.EngagementAfSecConfig).GroupBy(x => x.Id).Select(x => x.FirstOrDefault()).ToList()) : null,
                              engAfSecConfigDetails = g.Select(x => x.EngAfSecConfigDetails).Count() > 0 ? AutoMapping.Mapper.Map<List<EngagementAFSectionDetailConfigDto>>(g.Select(x => x.EngAfSecConfigDetails).GroupBy(x => x.Id).Select(x => x.FirstOrDefault()).ToList()) : null,

                          }).FirstOrDefault();



                if (af != null && af.engagemenAFSectionConfig != null && af.engagemenAFSectionConfig.Count > 0)
                {
                    var masterAFSectionConfig = _adatDBContext.MasterAfBasePackSectionConfigs.Where(p => p.PackId == AuditFileBasePackId).ToList();
                    var engRiskStatus = _adatDBContext.EngagementRiskStatuses.Where(x => x.EngCode == EngagementCode).ToList();

                    foreach (var item in af.engagemenAFSectionConfig)
                    {

                        var masterUIIndication = masterAFSectionConfig.Where(p => p.SectionCode == item.SectionCode).FirstOrDefault();
                        item.CtrlRelUi = masterUIIndication.CtrlRelUi;
                        item.TbUi = masterUIIndication.TbUi;
                        item.MaterialUi = masterUIIndication.MaterialUi;
                        item.QualUi = masterUIIndication.QualUi;
                        item.InScopeUi = masterUIIndication.InScopeUi;
                        item.IsUcCompleted = engRiskStatus.FirstOrDefault(x => x.ItemId == item.SectionCode && x.RiskProcess.ToLower() == Constants.UC.ToLower())?.IsCompletedOnce;
                        if (isSubSection && af.engAfSecConfigDetails != null && af.engAfSecConfigDetails.Count > 0)
                            item.subsectionDetails = af.engAfSecConfigDetails;

                        item.SectionAllocationDtos = GetEngAfSecAllocationList(engagementDetailsId, item.Id);

                    }

                    response = af.engagemenAFSectionConfig;
                }

                return response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }

        }
        private List<EngagementTeamDetailDto> GetUserPrivilegeAFClient(List<EngagementTeamDetailDto> teamsDetail, int? AuditFirmClientDetailsId)
        {
            try
            {
                int? firmId = _adatDBContext.AuditFirmClientDetails.Where(p => p.Id == AuditFirmClientDetailsId).Select(p => p.FirmDetailsId).FirstOrDefault();

                var userDetails = (from userPrivilege in _adatDBContext.UserPrivileges

                                   join masterPrivilege in _adatDBContext.MasterPrivileges
                                   on userPrivilege.PrivilegeId equals masterPrivilege.Id

                                   where userPrivilege.RequestId == firmId.Value
                                   select new
                                   {
                                       userPrivilege.UserId,
                                       userPrivilege.UserName,
                                       userPrivilege.PhoneNo,
                                       userPrivilege.PrivilegeId,
                                       masterPrivilege.Adatprivileges

                                   }).ToList();

                if (teamsDetail != null && teamsDetail.Count() > 0)
                {
                    foreach (var item in teamsDetail)
                    {
                        var user = userDetails.Where(x => x.UserId == item.UserMailId).FirstOrDefault();
                        item.UserName = user.UserName;
                        item.PhoneNumber = user.PhoneNo;
                        item.Privilege = user.Adatprivileges;

                        var engagementRole = _adatDBContext.EngagementTeamDetails.Where(x => x.EngagementDesignationId == item.EngagementDesignationId && x.UserId == item.UserMailId).Select(x => x.EngagementDesignationId).FirstOrDefault();
                        item.EngagementRole = _adatDBContext.MasterEngagementRoles.Where(x => x.Id == engagementRole).Select(x => x.RoleName).FirstOrDefault();
                    }

                }
                return teamsDetail;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }

        }


        private EngagemenSectionAllocationDtos GetEngAfSecAllocationList(int? engagementDetailsId, int? EngAfsectionConfigId)
        {

            try
            {
                EngagemenSectionAllocationDtos enfAfSecAllocationList = new EngagemenSectionAllocationDtos();

                enfAfSecAllocationList.engagementSectionAllocationList = (from engafSecAllocation in _adatDBContext.EngagementAfSectionAllocations

                                                                          join userPrivilege in _adatDBContext.UserPrivileges
                                                                          on engafSecAllocation.UserId equals userPrivilege.UserId

                                                                          where engafSecAllocation.EngagementDetailsId == engagementDetailsId && engafSecAllocation.EngAfsectionConfigId == EngAfsectionConfigId
                                                                          select new EngagementAfSectionAllocationDto
                                                                          {
                                                                              id = engafSecAllocation.Id,
                                                                              engAfsectionConfigId = engafSecAllocation.EngAfsectionConfigId,
                                                                              engagementCode = engafSecAllocation.EngagementCode,
                                                                              engagementDetailsId = engafSecAllocation.EngagementDetailsId,
                                                                              engagementRoleId = engafSecAllocation.EngagementRoleId,
                                                                              status = engafSecAllocation.Status,
                                                                              userId = engafSecAllocation.UserId,
                                                                              userName = userPrivilege.UserName

                                                                          }).ToList();


                return enfAfSecAllocationList;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }

        }


        #endregion



        private string? GetApprovalUserName(string? approvalUserId, int? auditFirmClientDetailsId)
        {

            var userName = (from auditFCdetails in _adatDBContext.AuditFirmClientDetails

                            join userPrivilege in _adatDBContext.UserPrivileges
                            on auditFCdetails.FirmDetailsId equals userPrivilege.RequestId

                            where auditFCdetails.Id == auditFirmClientDetailsId && userPrivilege.UserId == approvalUserId
                            select new
                            {
                                userName = userPrivilege.UserName ?? null

                            }).FirstOrDefault();
            return userName.userName;
        }
        public APIResponseDTO<EngagementDetailsWithOthers> GetEngagementDetailsById(int engagementDetailsId, bool isSubSection)
        {
            var Apiresponse = new APIResponseDTO<EngagementDetailsWithOthers>();
            try
            {
                EngagementDetailsWithOthers response = new EngagementDetailsWithOthers();
                // response = GetEngagementDetails(engagementDetailsId, isSubSection);
                response = GetEngagementFullDetails(engagementDetailsId, isSubSection);
                Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                Apiresponse.Result = response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return Apiresponse;
        }
        public APIResponseDTO<List<MasterAfBasePack>> GetMasterAuditFileBasePack()
        {
            var response = new APIResponseDTO<List<MasterAfBasePack>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = _adatDBContext.MasterAfBasePacks.ToList();
            }
            catch (Exception ex)
            {

                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }

            return response;
        }

        public APIResponseDTO<List<MappingLegalStatusAccountingStandard>> GetLegalStatusesByAccStds(int AccStdId)
        {
            var Apiresponse = new APIResponseDTO<List<MappingLegalStatusAccountingStandard>>();

            try
            {
                Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);

                Apiresponse.Result = _adatDBContext.MappingLegalStatusAccountingStandards.Where(x => x.AccStdId == AccStdId).ToList();

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, ex.Message);

                // _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);

            }
            return Apiresponse;
        }

        public APIResponseDTO<GetEngTypeByAccStdResponseDto> GetEngTypesByAccStd(int AccStdId)
        {
            var Apiresponse = new APIResponseDTO<GetEngTypeByAccStdResponseDto>();
            GetEngTypeByAccStdResponseDto response = new GetEngTypeByAccStdResponseDto();
            try
            {

                response.EngType = (from mapEngType in _adatDBContext.MappingEngagementTypeAccountingStandards
                                    join masterEngType in _adatDBContext.MasterEngagementTypes
                                         on mapEngType.EngTypeId equals masterEngType.Id
                                    where mapEngType.AccStdId == AccStdId
                                    select new MappingEngTypeAccStdResponseDto
                                    {
                                        Id = mapEngType.Id,
                                        EngTypeId = mapEngType.EngTypeId,
                                        AccStdId = mapEngType.AccStdId,
                                        EngTypeName = masterEngType.EngType
                                    }).ToList();
                Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                Apiresponse.Result = response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return Apiresponse;
        }

        public APIResponseDTO<GetAuditingStdsAccStdResponseDto> GetAudStdByAccStd(int AccStdId)
        {
            var Apiresponse = new APIResponseDTO<GetAuditingStdsAccStdResponseDto>();

            GetAuditingStdsAccStdResponseDto resp = new GetAuditingStdsAccStdResponseDto();
            try
            {

                resp.audstd = (from mapAudStd in _adatDBContext.MappingAuditingStandardsAccountingStandards
                               join masterAudStd in _adatDBContext.MasterApplicableAuditingStandards
                                         on mapAudStd.AuditStdId equals masterAudStd.Id
                               where mapAudStd.AccStdId == AccStdId
                               select new MappingAuditingStandardAccountingStdDto
                               {
                                   Id = mapAudStd.Id,
                                   AccStdId = mapAudStd.AccStdId,
                                   AuditStdId = mapAudStd.AuditStdId,
                                   AudName = masterAudStd.Value
                               }).ToList();

                Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                Apiresponse.Result = resp;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return Apiresponse;
        }

        public APIResponseDTO<GetAccStdByCountryResponseDto> GetAccStdsByCountryId(int countryId)
        {
            var Apiresponse = new APIResponseDTO<GetAccStdByCountryResponseDto>();

            GetAccStdByCountryResponseDto response = new GetAccStdByCountryResponseDto();
            try
            {

                response.AccStd = (from accStd in _adatDBContext.MappingAccountingStandardsCountries
                                   join masteraccStd in _adatDBContext.MasterApplicableAccountingStandards
                                   on accStd.AccountingStandardId equals masteraccStd.Id
                                   where accStd.CountryId == countryId
                                   select new MappingAccountingStandardsCountryDto
                                   {
                                       Id = accStd.Id,
                                       AccountingStandardId = accStd.AccountingStandardId,
                                       CountryId = accStd.CountryId,
                                       AccStdName = masteraccStd.Value
                                   }).ToList();

                Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                Apiresponse.Result = response;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return Apiresponse;
        }

        public APIResponseDTO<GetLegalStatusByAccStdResponseDto> GetLegalStatusesByAccStd(int AccStdId)
        {
            var Apiresponse = new APIResponseDTO<GetLegalStatusByAccStdResponseDto>();

            GetLegalStatusByAccStdResponseDto res = new GetLegalStatusByAccStdResponseDto();
            try
            {

                res.legalStatusAccStd = (from legalAccStd in _adatDBContext.MappingLegalStatusAccountingStandards
                                         join masterleagalstatus in _adatDBContext.MasterLegalStatuses
                                         on legalAccStd.LegalStatusId equals masterleagalstatus.Id
                                         where legalAccStd.AccStdId == AccStdId
                                         select new MappingLegalStatusAccStdDto
                                         {
                                             Id = legalAccStd.Id,
                                             AccStdId = legalAccStd.AccStdId,
                                             LegalStatusId = legalAccStd.LegalStatusId,
                                             LegalStatusName = masterleagalstatus.StatusName
                                         }).ToList();
                Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                Apiresponse.Result = res;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return Apiresponse;
        }

        public APIResponseDTO<FlagPropertiesResponse> GetEntityClassificationAndBranchProperties(EngagementReqDto req)
        {
            var Apiresponse = new APIResponseDTO<FlagPropertiesResponse>();
            FlagPropertiesResponse response = new FlagPropertiesResponse();
            try
            {

                if ((req.AccStdId == Constants.IndAs || req.AccStdId == Constants.AS) && (req.EngTypeId == Constants.SA || req.EngTypeId == Constants.QA || req.EngTypeId == Constants.SPA))
                    response.isBranchApplicable = true;

                //RECHECK
                //if ((req.AccStdId == Constants.AS || req.AccStdId == Constants.IndAs) && (req.EngTypeId == Constants.SA || req.EngTypeId == Constants.SPA) && (req.LegalStatusId != Constants.Bank && req.LegalStatusId != Constants.LLP && req.LegalStatusId != Constants.Trust && req.LegalStatusId != Constants.OtherThanCorporate && req.LegalStatusId != Constants.AnyOther))
                //{
                //    response.IsCompActComAppFlag = true;
                //}
                var legCat = _adatDBContext.MasterLegalStatuses.Where(p => p.Id == req.LegalStatusId).Select(p => p.LegalStatusCategory).FirstOrDefault();

                if (legCat == 1) //Company Ctegory
                                 //RECHECK
                    response.IsCompActComAppFlag = true;


                if (req.EngTypeId == Constants.SA || req.EngTypeId == Constants.SPA || req.EngTypeId == Constants.QA || req.EngTypeId == Constants.LR)
                    response.IsEntityEnable = true;

                else
                    response.IsEntityEnable = false;

                if (response.IsEntityEnable == true)
                {
                    if (req.AccStdId == Constants.IndAs || req.AccStdId == Constants.AS)
                        response.EntityQueriesList = AutoMapping.Mapper.Map<List<MasterQueryDto>>(_adatDBContext.MasterQueries.Where(o => o.QueryCategoryId == 1).ToList()); //Entity Queries

                    else
                        response.EntityQueriesList = AutoMapping.Mapper.Map<List<MasterQueryDto>>(_adatDBContext.MasterQueries.Where(o => o.QueryId == "Ent_QID_001" || o.QueryId == "Ent_QID_011").ToList());

                    if ((req.AccStdId == Constants.IndAs || req.AccStdId == Constants.AS) && (req.EngTypeId == Constants.SA || req.EngTypeId == Constants.SPA || req.EngTypeId == Constants.QA))
                    {
                        response.NonPIESmallQueryList = AutoMapping.Mapper.Map<List<MasterQueryDto>>(_adatDBContext.MasterQueries.Where(o => o.QueryCategoryId == 3).ToList()); //Entity Queries
                        response.NonPIEMedQueryList = AutoMapping.Mapper.Map<List<MasterQueryDto>>(_adatDBContext.MasterQueries.Where(o => o.QueryCategoryId == 2).ToList()); //Entity Queries
                    }
                }

                Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                Apiresponse.Result = response;
            }

            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return Apiresponse;
        }

        public APIResponseDTO<FlagPropertiesResponse> GetCaroFlagProperties(EngagementReqDto request)
        {
            var Apiresponse = new APIResponseDTO<FlagPropertiesResponse>();
            FlagPropertiesResponse response = new FlagPropertiesResponse();
            try
            {
                if (request.AccStdId == Constants.AS || request.AccStdId == Constants.IndAs)
                {
                    if (request.EngTypeId == Constants.SA)
                    {
                        response.IsCAROEnable = true;
                        if (request.LegalStatusId == Constants.NBFC || request.LegalStatusId == Constants.ListedCompany || request.LegalStatusId == Constants.UnlistedPublicCompany)
                        {
                            response.CaroFlag = true;
                        }
                        else if (request.LegalStatusId == Constants.Private)
                        {
                            response.CaroQueriesList = AutoMapping.Mapper.Map<List<MasterQueryDto>>(_adatDBContext.MasterQueries.Where(o => o.QueryCategoryId == 4 && o.QueryId != Constants.CAROQUERY).ToList()); //RECHECK //Other than SPA
                        }

                        var ICFRLegalStatuses = _adatDBContext.MasterLegalStatuses.Where(o => o.LegalStatusCategory == 1).Select(x => x.Id).ToList();
                        if (ICFRLegalStatuses.Contains(request.LegalStatusId.Value) && (request.LegalStatusId != Constants.Private && request.LegalStatusId != Constants.Small && request.LegalStatusId != Constants.OnePerson))
                        {
                            response.ICFRFlag = true;
                        }
                        else if (request.LegalStatusId == Constants.Private || request.LegalStatusId == Constants.OnePerson || request.LegalStatusId == Constants.Small)
                        {
                            response.ICFRQueriesList = AutoMapping.Mapper.Map<List<MasterQueryDto>>(_adatDBContext.MasterQueries.Where(p => p.QueryCategoryId == 5).ToList()); //ICFR Queries //RECHECK  -Add query category to const file.
                        }
                    }
                    else if (request.EngTypeId == Constants.SPA)
                    {
                        response.IsCAROEnable = true;
                        response.CaroQueriesList = AutoMapping.Mapper.Map<List<MasterQueryDto>>(_adatDBContext.MasterQueries.Where(o => o.QueryCategoryId == 4 && o.QueryId == Constants.CAROQUERY).ToList());
                    }


                    if (request.EngTypeId == Constants.SA || request.EngTypeId == Constants.SPA || request.EngTypeId == Constants.QA)
                    {
                        response.EQCRQueryDetails = AutoMapping.Mapper.Map<List<MasterQueryDto>>(_adatDBContext.MasterQueries.Where(p => p.QueryCategoryId == Constants.EQCRCategory).ToList());

                        if (request.EntityClassificationId == 1) //PIE
                        {
                            response.EQCRQueryDetails.ForEach(p =>
                            {
                                if (p.QueryId == "EQCR_QID_001")
                                {
                                    p.Answer = true;
                                    p.IsDefaulted = true;
                                }
                            });
                        }

                        if (request.RiskClassificationId == 2 || request.RiskClassificationId == 3)
                        {
                            response.EQCRQueryDetails.ForEach(p =>
                            {
                                if (p.QueryId == "EQCR_QID_002")
                                {
                                    p.Answer = true;
                                    p.IsDefaulted = true;
                                }
                            });
                        }
                    }
                    else if (request.EngTypeId == Constants.LR)
                    {
                        response.EQCRQueryDetails = AutoMapping.Mapper.Map<List<MasterQueryDto>>(_adatDBContext.MasterQueries.Where(p => p.QueryCategoryId == Constants.EQCRCategory && (p.QueryId == "EQCR_QID_001" || p.QueryId == "EQCR_QID_002" || p.QueryId == "EQCR_QID_003")).ToList());

                        if (request.EntityClassificationId == 1) //PIE
                        {
                            response.EQCRQueryDetails.ForEach(p =>
                            {
                                if (p.QueryId == "EQCR_QID_001")
                                {
                                    p.Answer = true;
                                    p.IsDefaulted = true;
                                }
                            });
                        }
                        if (request.RiskClassificationId == 2 || request.RiskClassificationId == 3)
                        {
                            response.EQCRQueryDetails.ForEach(p =>
                            {
                                if (p.QueryId == "EQCR_QID_002")
                                {
                                    p.Answer = true;
                                    p.IsDefaulted = true;
                                }
                            });
                        }//S
                    }
                    else if (request.EngTypeId == Constants.Tax || request.EngTypeId == Constants.Certification)
                    {
                        response.EQCRQueryDetails = AutoMapping.Mapper.Map<List<MasterQueryDto>>(_adatDBContext.MasterQueries.Where(p => p.QueryCategoryId == Constants.EQCRCategory && p.QueryId == "EQCR_QID_011").ToList());
                    }
                }
                else
                {
                    response.IsCAROEnable = false;
                    response.CaroFlag = false;
                    if (request.EngTypeId == Constants.SA || request.EngTypeId == Constants.SPA || request.EngTypeId == Constants.QA)
                    {
                        response.EQCRQueryDetails = AutoMapping.Mapper.Map<List<MasterQueryDto>>(_adatDBContext.MasterQueries.Where(p => p.QueryCategoryId == Constants.EQCRCategory && (p.QueryId != "EQCR_QID_004" || p.QueryId != "EQCR_QID_008")).ToList());

                        if (request.EntityClassificationId == 1) //PIE
                        {
                            response.EQCRQueryDetails.ForEach(p =>
                            {
                                if (p.QueryId == "EQCR_QID_001")
                                {
                                    p.Answer = true;
                                    p.IsDefaulted = true;
                                }
                            });
                        }

                        if (request.RiskClassificationId == 2 || request.RiskClassificationId == 3)
                        {
                            response.EQCRQueryDetails.ForEach(p =>
                            {
                                if (p.QueryId == "EQCR_QID_002")
                                {
                                    p.Answer = true;
                                    p.IsDefaulted = true;
                                }
                            });
                        }//S
                    }
                    else if (request.EngTypeId == Constants.LR)
                    {
                        response.EQCRQueryDetails = AutoMapping.Mapper.Map<List<MasterQueryDto>>(_adatDBContext.MasterQueries.Where(p => p.QueryCategoryId == Constants.EQCRCategory && (p.QueryId == "EQCR_QID_001" || p.QueryId == "EQCR_QID_002" || p.QueryId == "EQCR_QID_003")).ToList());

                        if (request.EntityClassificationId == 1) //PIE
                        {
                            response.EQCRQueryDetails.ForEach(p =>
                            {
                                if (p.QueryId == "EQCR_QID_001")
                                {
                                    p.Answer = true;
                                    p.IsDefaulted = true;
                                }
                            });
                        }

                        if (request.RiskClassificationId == 2 || request.RiskClassificationId == 3)
                        {
                            response.EQCRQueryDetails.ForEach(p =>
                            {
                                if (p.QueryId == "EQCR_QID_002")
                                {
                                    p.Answer = true;
                                    p.IsDefaulted = true;
                                }
                            });
                        }//S
                    }
                }



                var legalCatId = _adatDBContext.MasterLegalStatuses.Where(p => p.Id == request.LegalStatusId).Select(p => p.LegalStatusCategory).FirstOrDefault();

                response.basePackId = _adatDBContext.MasterBasePackRuleSets.Where(p => p.EngTypeId == request.EngTypeId && p.AccStdId == request.AccStdId && p.AudStdId == request.AudStdId && (p.LegalStatusId == legalCatId || p.LegalStatusId == 4) && (p.EntityClassId == request.EntityClassificationId || p.EntityClassId == 5) && p.CountryId == request.CountryId).Select(p => p.BasePackId).FirstOrDefault();
                if (response.basePackId == null)
                {
                    response.basePackId = _adatDBContext.MasterBasePackRuleSets.Where(p => p.EngTypeId == request.EngTypeId && p.AccStdId == request.AccStdId && p.AudStdId == request.AudStdId && p.CountryId == request.CountryId && (p.LegalStatusId == legalCatId || p.LegalStatusId == 4)).Select(p => p.BasePackId).FirstOrDefault();

                }
                if (response.basePackId != null)
                {
                    response.basePAckName = _adatDBContext.MasterAfBasePacks.Where(p => p.Id == response.basePackId).FirstOrDefault().BasePackName;
                }
                Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                Apiresponse.Result = response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, ex.Message);

                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
            return Apiresponse;
        }

        public APIResponseDTO<CreateOrUpdateEngagementDetailsResponse> CreateEngagementDetails(EngagementDetailsWithOthers engagementDetailsWithOthers, bool isSubSection)
        {
            var apiresponse = new APIResponseDTO<CreateOrUpdateEngagementDetailsResponse>();
            CreateOrUpdateEngagementDetailsResponse response = new CreateOrUpdateEngagementDetailsResponse();
            EngagementDetailsWithOthers resp = new EngagementDetailsWithOthers();

            TrialInfo beforeSnapshot = new TrialInfo();
            TrialInfo afterSnapShot = new TrialInfo();
            TrialInfo engActTrialInfo = new TrialInfo();
            AuditEngagementTrialInfo auditEngagementTrialInfo = new AuditEngagementTrialInfo();
            try
            {
                if (engagementDetailsWithOthers != null)
                {
                    //check wth engdetails id //db compare
                    var engagementDetail = AutoMapping.Mapper.Map<EngagementDetail>(engagementDetailsWithOthers.engagementDetailsDto);

                    var legCat = _adatDBContext.MasterLegalStatuses.FirstOrDefault(p => p.Id == engagementDetailsWithOthers.engagementDetailsDto.LegalStatusId).LegalStatusCategory;

                    if (legCat == Constants.Category_CO) //Company Ctegory
                        engagementDetail.CompActComplianceApplicableFlg = true;


                    var existingEngagementDetails = new EngagementDetail();
                    // var EngagementDetail
                    if (engagementDetailsWithOthers.engagementDetailsDto != null)
                    {
                        var auditFirmClientDetails = _adatDBContext.AuditFirmClientDetails.Where(p => p.Id == engagementDetailsWithOthers.engagementDetailsDto.AuditFirmClientDetailsId).FirstOrDefault();
                        string engName = "";
                        if (engagementDetailsWithOthers.engagementDetailsDto.EngagementTypeName != null)
                            engName = engagementDetailsWithOthers.engagementDetailsDto.EngagementTypeName;
                        else
                        {
                            engName = _adatDBContext.MasterEngagementTypes.Where(p => p.Id == engagementDetailsWithOthers.engagementDetailsDto.EngagementTypeId).Select(p => p.EngType).FirstOrDefault();
                        }

                        // Engagement code creation based on type
                        if (engagementDetailsWithOthers.engagementDetailsDto.OnboardingType == EngagementOnbTypes.Remediation)
                            engagementDetail.EngagementCode = $"{auditFirmClientDetails.ClientAcronym}-{engName}-{engagementDetailsWithOthers.engagementDetailsDto.PeriodEnd.Value.Date.ToString(Constants.FormattedDateString)}_REM";

                        else if (engagementDetailsWithOthers.engagementDetailsDto.OnboardingType == EngagementOnbTypes.Restatement)
                            engagementDetail.EngagementCode = $"{auditFirmClientDetails.ClientAcronym}-{engName}-{engagementDetailsWithOthers.engagementDetailsDto.PeriodEnd.Value.Date.ToString(Constants.FormattedDateString)}_RES";

                        else
                            engagementDetail.EngagementCode = $"{auditFirmClientDetails.ClientAcronym}-{engName}-{engagementDetailsWithOthers.engagementDetailsDto.PeriodEnd.Value.Date.ToString(Constants.FormattedDateString)}";

                        if (engagementDetailsWithOthers.engagementDetailsDto.Id == 0)
                        {
                            var existingEng = _adatDBContext.EngagementDetails.Where(p => p.EngagementCode == engagementDetail.EngagementCode && p.EngagementApprovalStatusId != Constants.Cancelled).FirstOrDefault();
                            if (existingEng != null)
                            {
                                apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.BadRequestCode, Constants.EOB_Create_Exist_Fail, null);
                                apiresponse.ResponseMessage = apiresponse.ResponseMessage.Replace(EngagementPlaceHolders.EngagementCode, engagementDetail.EngagementCode.ToString());
                                return apiresponse;
                            }
                            _adatDBContext.EngagementDetails.Add(engagementDetail);
                            _adatDBContext.SaveChanges();

                            //if the engagement onboarding type is Remediation
                            if ((engagementDetailsWithOthers.engagementDetailsDto.OnboardingType == EngagementOnbTypes.Remediation || engagementDetailsWithOthers.engagementDetailsDto.OnboardingType == EngagementOnbTypes.Restatement) && engagementDetail.ParentEngagementId != null)
                            {
                                var parentEngagement = _adatDBContext.EngagementDetails.Where(x => x.EngagementCode == engagementDetail.ParentEngagementId).FirstOrDefault();
                                engagementDetail.CaroapplicableFlg = parentEngagement.CaroapplicableFlg;
                                engagementDetail.EqcrapplicabiltyFlg = parentEngagement.EqcrapplicabiltyFlg;
                                engagementDetail.EntityClassification = parentEngagement.EntityClassification;
                                engagementDetail.EntitySize = parentEngagement.EntitySize;
                                engagementDetail.IcfrreportingApplicableFlg = parentEngagement.IcfrreportingApplicableFlg;
                                engagementDetail.BranchDetailsApplicableFlg = parentEngagement.BranchDetailsApplicableFlg;
                                engagementDetail.QandAdetailsJson = parentEngagement.QandAdetailsJson;
                                _adatDBContext.EngagementDetails.Update(engagementDetail);
                                _adatDBContext.SaveChanges();
                                var parentBranchDetails = _adatDBContext.EngagementBranchDetails.Where(x => x.EngagementCode == engagementDetail.ParentEngagementId && x.EngagementDetailsId != engagementDetail.Id).ToList();
                                foreach (var BranchDetail in parentBranchDetails)
                                {
                                    BranchDetail.Id = 0;
                                    BranchDetail.EngagementDetailsId = engagementDetail.Id;
                                    BranchDetail.EngagementCode = engagementDetail.EngagementCode;
                                    BranchDetail.AuditFirmClientDetailsId = engagementDetail.AuditFirmClientDetailsId;
                                }
                                _adatDBContext.EngagementBranchDetails.AddRange(parentBranchDetails);
                                _adatDBContext.SaveChanges();
                            }
                            else
                            {
                                var clientAcronym = _adatDBContext.AuditFirmClientDetails.Where(x => x.Id == engagementDetailsWithOthers.engagementDetailsDto.AuditFirmClientDetailsId).FirstOrDefault();

                                var branchDetail = new EngagementBranchDetail();
                                branchDetail.Id = 0;
                                branchDetail.AuditFirmClientDetailsId = engagementDetailsWithOthers.engagementDetailsDto.AuditFirmClientDetailsId;
                                branchDetail.EngagementDetailsId = engagementDetail.Id;
                                branchDetail.EngagementCode = engagementDetail.EngagementCode;
                                branchDetail.BranchType = Constants.HeadOffice;
                                branchDetail.BranchCode = clientAcronym.ClientAcronym;
                                branchDetail.BranchLocation = clientAcronym.ClientOrganizationName;

                                _adatDBContext.EngagementBranchDetails.Add(branchDetail);
                                _adatDBContext.SaveChanges();

                            }
                        }
                        else
                        {
                            existingEngagementDetails = _adatDBContext.EngagementDetails.Where(p => p.Id == engagementDetailsWithOthers.engagementDetailsDto.Id).FirstOrDefault();
                            //When  level 1 is still in pending further updates are not allowed 
                            if (existingEngagementDetails.EngagementApprovalStatusId == Constants.Pending && existingEngagementDetails.ApprovalLevel == null && engagementDetailsWithOthers.engagementDetailsDto.ApprovalLevel == null && engagementDetailsWithOthers.engagementDetailsDto.EngagementApprovalStatusId == Constants.Pending)
                            {
                                apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.BadRequestCode, Constants.EOB_Create_Pend_Fail, null);
                                return apiresponse;
                            }
                            if (existingEngagementDetails.ApprovalLevel == null && engagementDetailsWithOthers.engagementDetailsDto.ApprovalLevel == null && engagementDetailsWithOthers.engagementDetailsDto.EngagementApprovalStatusId == Constants.Pending)
                            {
                                //Create a pending in Worklist table too 
                                var engagementDetailsWorklist = _adatDBContext.EngagementDetailsWorklists.Where(p => p.EngagementDetailsId == engagementDetailsWithOthers.engagementDetailsDto.Id).ToList();
                                var engagementWorkListMapper = new EngagementDetailsWorklist();
                                engagementWorkListMapper.Id = 0;
                                engagementWorkListMapper.ApprovalUserId = engagementDetailsWithOthers.engagementDetailsWorklistDtos[0].ApprovalUserId;
                                engagementWorkListMapper.Level = engagementDetailsWithOthers.engagementDetailsWorklistDtos[0].Level;
                                engagementWorkListMapper.ApprovalTimeStamp = DateTime.Now;
                                engagementWorkListMapper.StatusId = engagementDetailsWithOthers.engagementDetailsWorklistDtos[0].StatusId;
                                engagementWorkListMapper.EngagementDetailsId = engagementDetailsWithOthers.engagementDetailsWorklistDtos[0].EngagementDetailsId;
                                engagementWorkListMapper.Comment = engagementDetailsWithOthers.engagementDetailsWorklistDtos[0].Comment;

                                if (engagementDetailsWorklist == null || engagementDetailsWorklist.Count == 0)
                                    engagementWorkListMapper.Versions = 1;
                                else
                                {
                                    var lastEng = engagementDetailsWorklist.OrderBy(p => p.Versions).ToList().LastOrDefault();
                                    engagementWorkListMapper.Versions = lastEng.Versions + 1;
                                }
                                _adatDBContext.EngagementDetailsWorklists.Add(engagementWorkListMapper);
                                _adatDBContext.SaveChanges();
                            }
                            else if (existingEngagementDetails.ApprovalLevel == 1 && engagementDetailsWithOthers.engagementDetailsDto.ApprovalLevel == 1 && engagementDetailsWithOthers.engagementDetailsDto.EngagementApprovalStatusId == Constants.Pending)
                            {
                                var engagementDetailsWorklist = _adatDBContext.EngagementDetailsWorklists.Where(p => p.EngagementDetailsId == engagementDetailsWithOthers.engagementDetailsDto.Id).ToList();
                                var engagementWorkListMapper = new EngagementDetailsWorklist();
                                engagementWorkListMapper.Id = 0;
                                engagementWorkListMapper.ApprovalUserId = engagementDetailsWithOthers.engagementDetailsWorklistDtos[0].ApprovalUserId;
                                engagementWorkListMapper.Level = engagementDetailsWithOthers.engagementDetailsWorklistDtos[0].Level;
                                engagementWorkListMapper.ApprovalTimeStamp = DateTime.Now;
                                engagementWorkListMapper.StatusId = engagementDetailsWithOthers.engagementDetailsWorklistDtos[0].StatusId;
                                engagementWorkListMapper.EngagementDetailsId = engagementDetailsWithOthers.engagementDetailsWorklistDtos[0].EngagementDetailsId;
                                engagementWorkListMapper.Comment = engagementDetailsWithOthers.engagementDetailsWorklistDtos[0].Comment;

                                var lastEng = engagementDetailsWorklist.OrderBy(p => p.Versions).ToList().LastOrDefault();
                                engagementWorkListMapper.Versions = lastEng.Versions + 1;

                                _adatDBContext.EngagementDetailsWorklists.Add(engagementWorkListMapper);
                                _adatDBContext.SaveChanges();
                            }

                            if (existingEngagementDetails.ApprovalLevel != null && existingEngagementDetails.ApprovalLevel >= 1)
                            {

                                if (existingEngagementDetails.ApprovalLevel == 1)
                                {
                                    //If the user change the PeriodEnd the engagement code also chage based on period end date
                                    if (engagementDetailsWithOthers.engagementDetailsDto.OnboardingType == EngagementOnbTypes.Remediation)
                                        engagementDetail.EngagementCode = $"{auditFirmClientDetails.ClientAcronym}-{engName}-{engagementDetailsWithOthers.engagementDetailsDto.PeriodEnd.Value.Date.ToString(Constants.FormattedDateString)}_REM";

                                    else if (engagementDetailsWithOthers.engagementDetailsDto.OnboardingType == EngagementOnbTypes.Restatement)
                                        engagementDetail.EngagementCode = $"{auditFirmClientDetails.ClientAcronym}-{engName}-{engagementDetailsWithOthers.engagementDetailsDto.PeriodEnd.Value.Date.ToString(Constants.FormattedDateString)}_RES";

                                    else
                                        engagementDetail.EngagementCode = $"{auditFirmClientDetails.ClientAcronym}-{engName}-{engagementDetailsWithOthers.engagementDetailsDto.PeriodEnd.Value.Date.ToString(Constants.FormattedDateString)}";


                                    existingEngagementDetails.EngagementApprovalStatusId = engagementDetailsWithOthers.engagementDetailsDto.EngagementApprovalStatusId;

                                    existingEngagementDetails = AutoMapping.Mapper.Map<EngagementDetail>(engagementDetailsWithOthers.engagementDetailsDto);
                                    _adatDBContext.EngagementDetails.Update(existingEngagementDetails).Property(p => p.Id).IsModified = false;
                                    _adatDBContext.SaveChanges();
                                }
                                //Updation will not happen if the approval level is either 1 or greater than 1.
                                //No cases handled
                            }
                            else
                            {
                                _adatDBContext.EngagementDetails.Update(engagementDetail).Property(p => p.Id).IsModified = false;
                                _adatDBContext.SaveChanges();
                            }
                        }


                        //This will be handled after 1st level approval
                        if (engagementDetail.ApprovalLevel != null && engagementDetail.ApprovalLevel >= 1)
                        {
                            //affter level 1  branch details edit/update
                            if (engagementDetailsWithOthers.engagementBranchDetailDto != null && engagementDetailsWithOthers.engagementDetailsDto.OnboardingType != EngagementOnbTypes.Remediation)
                            {
                                //before snapshot for eng branch details

                                if (engagementDetail.ApprovalLevel == 2 && engagementDetailsWithOthers.engagementBranchDetailDto != null)
                                {
                                    beforeSnapshot.engBranchDetailDto = new EngBranchDetailDtos();
                                    beforeSnapshot.engBranchDetailDto.engagementBranchDetailDtos = new List<EngBranchDetailDto>();
                                    var beforeBranchDetailsDto = AutoMapping.Mapper.Map<List<EngBranchDetailDto>>(_adatDBContext.EngagementBranchDetails.Where(y => y.EngagementDetailsId == engagementDetailsWithOthers.engDetailId).ToList());
                                    beforeSnapshot.engBranchDetailDto.engagementBranchDetailDtos.AddRange(beforeBranchDetailsDto);
                                }
                                if (engagementDetailsWithOthers.engagementBranchDetailDto.IdToRemove != null && engagementDetailsWithOthers.engagementBranchDetailDto.IdToRemove.Count > 0)
                                {
                                    // Store necessary details before deletion from the EngagementBranchDetails
                                    var engagementDetailsId = engagementDetailsWithOthers.engagementDetailsDto.Id;

                                    var engCode = _adatDBContext.EngagementBranchDetails
                                                .Where(p => p.EngagementDetailsId == engagementDetailsId)
                                                .Select(p => p.EngagementCode)
                                                .FirstOrDefault();

                                    if (engagementDetail.ApprovalLevel == 2)
                                    {
                                        // Check if any item with the current engCode has RiskStepUC completed (status 11)
                                        var riskStepUCCompleted = _adatDBContext.EngagementRiskStatuses
                                                              .Where(p => p.EngCode == engCode && p.RiskProcess == Constants.UC && p.Status == Constants.Completed)
                                                              .Any();

                                        if (riskStepUCCompleted)
                                            throw new InvalidOperationException(Branch.NoOperationExcuted);
                                    }


                                    var branchCodesToRemove = _adatDBContext.EngagementBranchDetails
                                                              .Where(p => engagementDetailsWithOthers.engagementBranchDetailDto.IdToRemove.Contains(p.Id))
                                                              .Select(p => p.BranchCode).ToList();

                                    bool isBranchCodeExitInEngAfSectionConfig = _adatDBContext.EngagementAfSectionDetailsConfigs
                                                                                .Any(x => x.EngagementCode == engCode &&
                                                                                branchCodesToRemove.Contains(x.RiskStep));
                                    if (isBranchCodeExitInEngAfSectionConfig)
                                        // Perform additional deletions and updates within the boundary for eng af scetion details confic
                                        DeleteBranchEngAfSectionConfig(engCode, engagementDetailsId, branchCodesToRemove);

                                    // If no exception is thrown from DeleteBranchEngAfSectionConfig, proceed to remove the branch details
                                    var engagementBranchDetailToRemove = _adatDBContext.EngagementBranchDetails.Where(p => engagementDetailsWithOthers.engagementBranchDetailDto.IdToRemove.Contains(p.Id));
                                    _adatDBContext.EngagementBranchDetails.RemoveRange(engagementBranchDetailToRemove);
                                    _adatDBContext.SaveChanges();

                                }

                                if (engagementDetailsWithOthers.engagementBranchDetailDto.engagementBranchDetailDtos != null && engagementDetailsWithOthers.engagementBranchDetailDto.engagementBranchDetailDtos.Any())
                                {
                                    var engagementBranchDetailToUpdate = AutoMapping.Mapper.Map<List<EngagementBranchDetail>>(engagementDetailsWithOthers.engagementBranchDetailDto.engagementBranchDetailDtos.Where(k => k.Id != 0));
                                    if (engagementBranchDetailToUpdate != null && engagementBranchDetailToUpdate.Any())
                                    {
                                        foreach (var items in engagementBranchDetailToUpdate)
                                        {
                                            items.EngagementDetailsId = engagementDetail.Id;
                                            items.AuditFirmClientDetailsId = engagementDetail.AuditFirmClientDetailsId;
                                            items.EngagementCode = engagementDetail.EngagementCode;
                                        }
                                        _adatDBContext.EngagementBranchDetails.UpdateRange(engagementBranchDetailToUpdate);
                                        _adatDBContext.SaveChanges();
                                    }
                                    var engagementBranchDetailToAdd = AutoMapping.Mapper.Map<List<EngagementBranchDetail>>(engagementDetailsWithOthers.engagementBranchDetailDto.engagementBranchDetailDtos.Where(k => k.Id == 0));
                                    if (engagementBranchDetailToAdd != null && engagementBranchDetailToAdd.Count > 0)
                                    {
                                        foreach (var items in engagementBranchDetailToAdd)
                                        {
                                            items.EngagementDetailsId = engagementDetail.Id;
                                            items.AuditFirmClientDetailsId = engagementDetail.AuditFirmClientDetailsId;
                                            items.EngagementCode = engagementDetail.EngagementCode;
                                            if (items.BranchType == Constants.Branch_Division)
                                            {

                                                List<string> existingBranchCodes = _adatDBContext.EngagementBranchDetails
                                                        .Where(e => e.BranchType == Constants.Branch_Division &&
                                                             e.AuditFirmClientDetailsId == items.AuditFirmClientDetailsId &&
                                                             e.EngagementDetailsId == items.EngagementDetailsId)
                                                            .Select(e => e.BranchCode)
                                                              .ToList();

                                                if (existingBranchCodes.Contains(items.BranchCode))
                                                {
                                                    apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.BadRequestCode, Constants.EOB_Upsert_Branch_Fail, null);
                                                    apiresponse.ResponseMessage = apiresponse.ResponseMessage.Replace(EngagementPlaceHolders.BranchCode, items.BranchCode);

                                                    return apiresponse;
                                                }
                                            }
                                            else if (items.BranchType == Constants.Subsidiary)
                                            {

                                                List<string> existingBranchCodes = _adatDBContext.EngagementBranchDetails.Where(e => e.BranchType == Constants.Subsidiary && e.AuditFirmClientDetailsId == items.AuditFirmClientDetailsId && e.EngagementDetailsId == items.EngagementDetailsId).Select(e => e.BranchCode)
                                                              .ToList();
                                                if (existingBranchCodes.Contains(items.BranchCode))
                                                {
                                                    apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.BadRequestCode, Constants.EOB_Upsert_Branch_Fail, null);
                                                    apiresponse.ResponseMessage = apiresponse.ResponseMessage.Replace(EngagementPlaceHolders.BranchCode, items.BranchCode);
                                                    return apiresponse;
                                                }
                                            }
                                        }
                                        _adatDBContext.EngagementBranchDetails.AddRange(engagementBranchDetailToAdd);
                                        _adatDBContext.SaveChanges();

                                        if (engagementDetail.ApprovalLevel == 2)
                                        {
                                            afterSnapShot.engBranchDetailDto = new EngBranchDetailDtos();
                                            afterSnapShot.engBranchDetailDto.engagementBranchDetailDtos = new List<EngBranchDetailDto>();

                                            //after snapshot
                                            var afterBranchDetails = AutoMapping.Mapper.Map<List<EngBranchDetailDto>>(_adatDBContext.EngagementBranchDetails.Where(y => y.EngagementDetailsId == engagementDetailsWithOthers.engDetailId).ToList());
                                            afterSnapShot.engBranchDetailDto.engagementBranchDetailDtos.AddRange(afterBranchDetails);
                                        }
                                        _adatDBContext.EngagementBranchDetails.UpdateRange(engagementBranchDetailToUpdate);
                                        _adatDBContext.SaveChanges();

                                        // HobranchUpdate logic for EngagementAfSectionDetailsConfigs
                                        var headOfficeDetail = _adatDBContext.EngagementBranchDetails.FirstOrDefault(x => x.EngagementCode == engagementDetail.EngagementCode);
                                        if (headOfficeDetail != null)
                                        {
                                            // Check if the HO branch details exist in EngagementAfSectionDetailsConfigs
                                            var headOfficeExistsInConfig = _adatDBContext.EngagementAfSectionDetailsConfigs
                                                .Any(e => e.EngagementCode == headOfficeDetail.EngagementCode && e.DocumentType == DocumentType.TBHO && e.RiskStep == headOfficeDetail.BranchCode);

                                            if (!headOfficeExistsInConfig)
                                                AddBranchDetailsToEngAfSectionDetailsConfigs(headOfficeDetail.BranchType, headOfficeDetail.BranchCode, headOfficeDetail.EngagementCode, headOfficeDetail.EngagementDetailsId);

                                        }


                                        //Handle Addition logic for branch details add or update in the EngagementAfSectionDetailsConfigs table
                                        foreach (var branchDetail in engagementBranchDetailToAdd)
                                            AddBranchDetailsToEngAfSectionDetailsConfigs(branchDetail.BranchType, branchDetail.BranchCode, branchDetail.EngagementCode, branchDetail.EngagementDetailsId);


                                        bool isBranch = engagementBranchDetailToAdd.Any(x => x.BranchType == Constants.Branch_Division);
                                        bool isSub = engagementBranchDetailToAdd.Any(x => x.BranchType == Constants.Subsidiary);

                                        if (isBranch)
                                            ProcessConAndCapRecords(engagementDetail.EngagementCode, engagementDetailsWithOthers.engagementDetailsDto.Id, DocumentType.TBBR, DocumentType.TBSACONS, ConsolidationConstants.SAFileName, DocumentType.TBSACAP);

                                        if (isSub)
                                            ProcessConAndCapRecords(engagementDetail.EngagementCode, engagementDetailsWithOthers.engagementDetailsDto.Id, DocumentType.TBSUB, DocumentType.TBCFS, ConsolidationConstants.CFSFileName, DocumentType.TBCFSCAP);


                                    }
                                }
                            }
                        }


                        //This will be handled after 1st level approval
                        if (engagementDetail.ApprovalLevel != null && engagementDetail.ApprovalLevel >= 1)
                        {

                            if (engagementDetailsWithOthers.engagementTeamsDetailDto != null && engagementDetailsWithOthers.engagementDetailsDto.OnboardingType != EngagementOnbTypes.Remediation)
                            {
                                if (engagementDetailsWithOthers.engagementTeamsDetailDto.engagementTeamsDetailDtos != null && engagementDetailsWithOthers.engagementTeamsDetailDto.engagementTeamsDetailDtos.Any())
                                {
                                    beforeSnapshot.engTeamsDtos = new EngagementTeamsDetailDtos();
                                    beforeSnapshot.engTeamsDtos.engagementTeamsDetailDtos = new List<EngagementTeamDetailDto>();

                                    // Before snapshot
                                    var beforeEngTeamsDto = AutoMapping.Mapper.Map<List<EngagementTeamDetailDto>>(_adatDBContext.EngagementTeamDetails.Where(y => y.EngagementDetailsId == engagementDetailsWithOthers.engDetailId).ToList());
                                    beforeSnapshot.engTeamsDtos.engagementTeamsDetailDtos.AddRange(beforeEngTeamsDto);
                                }

                                if (existingEngagementDetails.ApprovalLevel != 2 && engagementDetailsWithOthers.engagementTeamsDetailDto.IdToRemove != null && engagementDetailsWithOthers.engagementTeamsDetailDto.IdToRemove.Any())
                                {
                                    var engagementTeamsDetailToRemove = _adatDBContext.EngagementTeamDetails.Where(p => engagementDetailsWithOthers.engagementTeamsDetailDto.IdToRemove.Contains(p.Id));
                                    _adatDBContext.EngagementTeamDetails.RemoveRange(engagementTeamsDetailToRemove);
                                    _adatDBContext.SaveChanges();
                                }

                                var engagementTeamsDetailToUpdate = AutoMapping.Mapper.Map<List<EngagementTeamDetail>>(engagementDetailsWithOthers.engagementTeamsDetailDto.engagementTeamsDetailDtos.Where(k => k.Id != 0));
                                var engagementTeamUsers = _adatDBContext.EngagementTeamDetails.Where(c => c.EngagementDetailsId == engagementDetail.Id).ToList();

                                if (engagementTeamsDetailToUpdate != null)
                                {
                                    if (existingEngagementDetails.ApprovalLevel == 2 && existingEngagementDetails.EngagementApprovalStatusId == Constants.Approved)
                                    {
                                        var updateEngagementTeamUsersStatus = new List<EngagementTeamDetail>();

                                        foreach (var items in engagementTeamsDetailToUpdate)
                                        {
                                            items.EngagementDetailsId = engagementDetail.Id;
                                            items.EngagementCode = engagementDetail.EngagementCode;
                                            if (engagementTeamUsers.Any(x => x.Id == items.Id && x.Status != items.Status)) // Check whether the users having same status, At that case we need to ignore
                                                updateEngagementTeamUsersStatus.Add(items);
                                        }
                                        _adatDBContext.EngagementTeamDetails.UpdateRange(engagementTeamsDetailToUpdate);
                                        _adatDBContext.SaveChanges();

                                        ChangeAllocationUsersStatus(updateEngagementTeamUsersStatus, engagementDetail.Id); // Modify under engAf allocations & Doc allocations 
                                    }
                                    else
                                    {
                                        foreach (var items in engagementTeamsDetailToUpdate)
                                        {
                                            items.EngagementDetailsId = engagementDetail.Id;
                                            items.EngagementCode = engagementDetail.EngagementCode;
                                        }
                                        _adatDBContext.EngagementTeamDetails.UpdateRange(engagementTeamsDetailToUpdate);
                                        _adatDBContext.SaveChanges();
                                    }
                                }

                                var engagementTeamsDetailToAdd = AutoMapping.Mapper.Map<List<EngagementTeamDetail>>(engagementDetailsWithOthers.engagementTeamsDetailDto.engagementTeamsDetailDtos.Where(k => k.Id == 0));
                                if (engagementTeamsDetailToAdd != null)
                                {
                                    foreach (var items in engagementTeamsDetailToAdd)
                                    {
                                        items.EngagementDetailsId = engagementDetail.Id;
                                        items.EngagementCode = engagementDetail.EngagementCode;
                                        items.Status = EngagementTeamUsersStatus.Active;
                                    }
                                    _adatDBContext.EngagementTeamDetails.AddRange(engagementTeamsDetailToAdd);
                                    _adatDBContext.SaveChanges();
                                }

                                if (engagementDetailsWithOthers.engagementTeamsDetailDto.engagementTeamsDetailDtos != null && engagementDetailsWithOthers.engagementTeamsDetailDto.engagementTeamsDetailDtos.Any())
                                {
                                    afterSnapShot.engTeamsDtos = new EngagementTeamsDetailDtos();
                                    afterSnapShot.engTeamsDtos.engagementTeamsDetailDtos = new List<EngagementTeamDetailDto>();

                                    //after snapshot
                                    var afterEngTeamsDto = AutoMapping.Mapper.Map<List<EngagementTeamDetailDto>>(_adatDBContext.EngagementTeamDetails.Where(y => y.EngagementDetailsId == engagementDetailsWithOthers.engDetailId).ToList());
                                    afterSnapShot.engTeamsDtos.engagementTeamsDetailDtos.AddRange(afterEngTeamsDto);
                                }
                            }


                            if (engagementDetailsWithOthers.engagementAFSectionConfigDto != null && engagementDetailsWithOthers.engagementAFSectionConfigDto.Count > 0)
                            {
                                var existingSectionConfig = _adatDBContext.EngagementAfSectionConfigs.Where(y => y.EngagementDetailsId == engagementDetailsWithOthers.engDetailId).ToList();
                                //before snapshot
                                if (engagementDetail.ApprovalLevel == 2)
                                {
                                    beforeSnapshot.engAFSecConfigDtos = new List<EngagementAFSectionConfigDto>();
                                    var beforeEngAFSecConfigDto = AutoMapping.Mapper.Map<List<EngagementAFSectionConfigDto>>(existingSectionConfig);
                                    beforeSnapshot.engAFSecConfigDtos.AddRange(beforeEngAFSecConfigDto);
                                }
                                var engagementAFSectionConfigDto = AutoMapping.Mapper.Map<List<EngagementAfSectionConfig>>(engagementDetailsWithOthers.engagementAFSectionConfigDto);


                                // var upDatedSectionConfig = _adatDBContext.EngagementAfSectionConfigs.Where(y => y.EngagementDetailsId == engagementDetailsWithOthers.engDetailId).ToList();
                                var sectionsToBeIncluded = engagementAFSectionConfigDto.Where(x => x.InscopeFlg == true).ToList();
                                var sectionsToBeExcluded = engagementAFSectionConfigDto.Where(x => x.InscopeFlg == false).ToList();

                                //get the lsit of the Tb Inclusion flag as true
                                var sectionToBeIncluededForTb = engagementAFSectionConfigDto.Where(x => x.TbinclusionFlg.HasValue && x.TbinclusionFlg.Value).ToList();

                                UpdateRiskConfigurationOnSubmit(engagementDetail, sectionsToBeIncluded, sectionsToBeExcluded);

                                if (existingEngagementDetails.ApprovalLevel == 2 && existingEngagementDetails.EngagementApprovalStatusId == Constants.Approved && engagementDetailsWithOthers.engagementDetailsDto.CurrentPage == 7)
                                    HandleInscopeChanges(existingEngagementDetails, engagementAFSectionConfigDto);

                                _adatDBContext.EngagementAfSectionConfigs.UpdateRange(engagementAFSectionConfigDto);
                                _adatDBContext.SaveChanges();
                                //Get the branch details based on eng code
                                var branchDetailsForHeadOfficeAndDivision = _adatDBContext.EngagementBranchDetails
                                    .Where(b => b.EngagementCode == engagementDetailsWithOthers.engagementDetailsDto.EngagementCode
                                    && (b.BranchType == Constants.HeadOffice || b.BranchType == Constants.Branch_Division)).ToList();

                                //sheets details to add or update for section
                                if (branchDetailsForHeadOfficeAndDivision != null && branchDetailsForHeadOfficeAndDivision.Any())
                                    ProcessSectionsForTB(branchDetailsForHeadOfficeAndDivision, sectionsToBeIncluded, sectionsToBeExcluded, sectionToBeIncluededForTb);

                                // after snapshot
                                if (engagementDetail.ApprovalLevel == 2)
                                {
                                    afterSnapShot.engAFSecConfigDtos = new List<EngagementAFSectionConfigDto>();
                                    var afterEngAFSecConfigDto = AutoMapping.Mapper.Map<List<EngagementAFSectionConfigDto>>(existingSectionConfig);
                                    afterSnapShot.engAFSecConfigDtos.AddRange(afterEngAFSecConfigDto);
                                }

                                foreach (var sectionAlloc in engagementDetailsWithOthers.engagementAFSectionConfigDto)
                                {
                                    if (sectionAlloc.SectionAllocationDtos != null)
                                    {
                                        if (existingEngagementDetails.ApprovalLevel != 2 && sectionAlloc.SectionAllocationDtos.IdsToRemove != null)
                                        {
                                            var engagementSectionAllocationToRemove = _adatDBContext.EngagementAfSectionAllocations.Where(p => sectionAlloc.SectionAllocationDtos.IdsToRemove.Contains(p.Id));
                                            _adatDBContext.EngagementAfSectionAllocations.RemoveRange(engagementSectionAllocationToRemove);
                                            _adatDBContext.SaveChanges();
                                        }

                                        var engagementSectionAllocationsToUpdate = AutoMapping.Mapper.Map<List<EngagementAfSectionAllocation>>(sectionAlloc.SectionAllocationDtos.engagementSectionAllocationList.Where(k => k.id != 0));
                                        if (engagementSectionAllocationsToUpdate != null)
                                        {
                                            if (existingEngagementDetails.ApprovalLevel == 2 && existingEngagementDetails.EngagementApprovalStatusId == Constants.Approved)
                                            {
                                                var updateSectionAllocation = new List<EngagementAfSectionAllocation>();
                                                var engagementAfSectionAllocation = _adatDBContext.EngagementAfSectionAllocations.Where(x => x.EngagementCode == engagementDetail.EngagementCode).ToList();

                                                foreach (var items in engagementSectionAllocationsToUpdate)
                                                {
                                                    items.EngagementDetailsId = engagementDetail.Id;
                                                    items.EngagementCode = engagementDetail.EngagementCode;

                                                    if (engagementAfSectionAllocation.Any(x => x.Id == items.Id && x.Status != items.Status)) // Check whether the users having same status, At that case we need to ignore
                                                        updateSectionAllocation.Add(items);
                                                }

                                                _adatDBContext.EngagementAfSectionAllocations.UpdateRange(engagementSectionAllocationsToUpdate);
                                                _adatDBContext.SaveChanges();

                                                ChangeAFDocAllocationUsersStatus(updateSectionAllocation, sectionAlloc.EngagementDetailsId, sectionAlloc.SectionCode);
                                            }
                                            else
                                            {
                                                foreach (var items in engagementSectionAllocationsToUpdate)
                                                {
                                                    items.EngagementDetailsId = engagementDetail.Id;
                                                    items.EngagementCode = engagementDetail.EngagementCode;
                                                }

                                                _adatDBContext.EngagementAfSectionAllocations.UpdateRange(engagementSectionAllocationsToUpdate);
                                                _adatDBContext.SaveChanges();

                                            }

                                        }

                                        var engagementSectionAllocationsToAdd = AutoMapping.Mapper.Map<List<EngagementAfSectionAllocation>>(sectionAlloc.SectionAllocationDtos.engagementSectionAllocationList.Where(k => k.id == 0));
                                        if (engagementSectionAllocationsToAdd != null)
                                        {
                                            foreach (var items in engagementSectionAllocationsToAdd)
                                            {
                                                if (!(_adatDBContext.EngagementAfSectionAllocations.Any(x => x.UserId == items.UserId && x.EngagementCode == engagementDetail.EngagementCode)))
                                                {
                                                    items.EngagementDetailsId = engagementDetail.Id;
                                                    items.EngagementCode = engagementDetail.EngagementCode;
                                                    items.Status = EngagementTeamUsersStatus.Active;
                                                    _adatDBContext.EngagementAfSectionAllocations.Add(items);
                                                    _adatDBContext.SaveChanges();
                                                }
                                            }
                                        }
                                    }
                                }
                                //To check if sectionDetails to be saved here or in seperate  API
                            }


                        }
                        if (engagementDetail.ApprovalLevel == 2)
                        {
                            if (engagementDetailsWithOthers.engagementTeamsDetailDto != null && engagementDetailsWithOthers.engagementTeamsDetailDto.engagementTeamsDetailDtos != null && engagementDetailsWithOthers.engagementTeamsDetailDto.engagementTeamsDetailDtos.Any())
                            {
                                engActTrialInfo.engTeamsDtos = new EngagementTeamsDetailDtos();
                                engActTrialInfo.engTeamsDtos.engagementTeamsDetailDtos = new List<EngagementTeamDetailDto>();
                                engActTrialInfo.engTeamsDtos.engagementTeamsDetailDtos.AddRange(engagementDetailsWithOthers.engagementTeamsDetailDto.engagementTeamsDetailDtos);

                            }
                            if (engagementDetailsWithOthers.engagementAFSectionConfigDto != null && engagementDetailsWithOthers.engagementAFSectionConfigDto.Any())
                            {
                                engActTrialInfo.engAFSecConfigDtos = new List<EngagementAFSectionConfigDto>();
                                engActTrialInfo.engAFSecConfigDtos.AddRange(engagementDetailsWithOthers.engagementAFSectionConfigDto);
                            }
                            if (engagementDetail.EngagementApprovalStatusId == Constants.Approved && engagementDetailsWithOthers.engagementDetailsDto.CurrentPage == 7)
                            {
                                string siteUrl = _appSettings.SPBaseUrl + "/sites/{firmCode}/{auditRequestId}";
                                var auditFirmDetail = _adatDBContext.AuditFirmClientDetails.FirstOrDefault(x => x.Id == engagementDetail.AuditFirmClientDetailsId);
                                string? auditRequestId = string.Empty;
                                string? firmCode = string.Empty;
                                if (auditFirmDetail != null)
                                {
                                    auditRequestId = auditFirmDetail?.AuditClientRequestId;
                                    firmCode = _adatDBContext.AuditFirmDetails.FirstOrDefault(x => x.Id == auditFirmDetail.FirmDetailsId)?.FirmCode;
                                    if (firmCode != null && auditRequestId != null)
                                    {
                                        EngagementActivity engagementActivity = new EngagementActivity();
                                        engagementActivity.EngagementActivityType = Constants.Updation;
                                        engagementActivity.EngagementId = engagementDetailsWithOthers.engDetailId;
                                        engagementActivity.Status = Constants.New;
                                        engagementActivity.UpdationDetails = JsonConvert.SerializeObject(engActTrialInfo).ToString();
                                        engagementActivity.EngagementCode = engagementDetail.EngagementCode;
                                        engagementActivity.SiteUrl = siteUrl.Replace(EngagementPlaceHolders.FirmCode, firmCode).Replace(EngagementPlaceHolders.AuditRequestId, auditRequestId);
                                        _adatDBContext.EngagementActivities.Add(engagementActivity);
                                        _adatDBContext.SaveChanges();
                                    }
                                }
                            }
                        }

                        if (engagementDetail.ApprovalLevel == 2)
                        {
                            auditEngagementTrialInfo.BeforeSnapshot = JsonConvert.SerializeObject(beforeSnapshot).ToString();
                            auditEngagementTrialInfo.AfterSnapshot = JsonConvert.SerializeObject(afterSnapShot).ToString();
                            auditEngagementTrialInfo.TimeStamp = DateTime.Now;
                            auditEngagementTrialInfo.EngagementDetailsId = engagementDetail.Id;
                            _adatDBContext.AuditEngagementTrialInfos.Add(auditEngagementTrialInfo);
                            _adatDBContext.SaveChanges();
                        }

                        if (engagementDetailsWithOthers.emailNotificationDto != null && engagementDetailsWithOthers.emailNotificationDto.MailTo != null && engagementDetailsWithOthers.engagementDetailsDto.EngagementApprovalStatusId != Constants.Draft && engagementDetailsWithOthers.engagementDetailsDto.ApprovalLevel != 2)
                        {
                            //
                            if (!string.IsNullOrEmpty(engagementDetailsWithOthers.engagementDetailsDto.EngagementCode))
                                engagementDetailsWithOthers.emailNotificationDto.MailBody = engagementDetailsWithOthers.emailNotificationDto.MailBody.Replace("*RequestID*", engagementDetailsWithOthers.engagementDetailsDto.EngagementCode);
                            else
                                engagementDetailsWithOthers.emailNotificationDto.MailBody = engagementDetailsWithOthers.emailNotificationDto.MailBody.Replace("*RequestID*", "");
                            _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(engagementDetailsWithOthers.emailNotificationDto));
                            _adatDBContext.SaveChanges();
                        }
                        else if (engagementDetailsWithOthers.emailNotificationDto != null && engagementDetailsWithOthers.emailNotificationDto.MailTo != null && engagementDetailsWithOthers.engagementDetailsDto.EngagementApprovalStatusId != 7)
                        {
                            if (!string.IsNullOrEmpty(engagementDetailsWithOthers.engagementDetailsDto.EngagementCode) && engagementDetailsWithOthers.engagementTeamsDetailDto != null && engagementDetailsWithOthers.engagementAFSectionConfigDto != null)
                                if (engagementDetailsWithOthers.engagementDetailsDto.ApprovalLevel == LevelConstants.Level2 && engagementDetailsWithOthers.engagementDetailsDto.EngagementApprovalStatusId == Constants.Approved && engagementDetailsWithOthers.engagementDetailsDto.CurrentPage == 7)
                                    engagementDetailsWithOthers.emailNotificationDto.MailBody = GenerateEngagementMailBody(engagementDetailsWithOthers.engagementDetailsDto, engagementDetailsWithOthers.engagementBranchDetailDto, engagementDetailsWithOthers.engagementTeamsDetailDto, engagementDetailsWithOthers.engagementAFSectionConfigDto);
                            //else
                            //    engagementDetailsWithOthers.emailNotificationDto.MailBody = ApprovalLevel2MailBody(engagementDetailsWithOthers.engagementDetailsDto.EngagementCode, engagementDetail.Id, engagementDetailsWithOthers.engagementTeamsDetailDto, engagementDetailsWithOthers.engagementAFSectionConfigDto);

                            _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(engagementDetailsWithOthers.emailNotificationDto));
                            _adatDBContext.SaveChanges();
                        }

                        response.id = engagementDetail.Id.ToString();
                        //response.engagementDetails = GetEngagementDetails(engagementDetail.Id, isSubSection);
                        response.engagementDetails = GetEngagementFullDetails(engagementDetail.Id, isSubSection);
                        var status = _adatDBContext.MasterApprovalStatuses.FirstOrDefault(x => x.Id == engagementDetail.EngagementApprovalStatusId).StatusName;
                        apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.SuccessCode, Constants.EOBR_Create_Suc, null);
                        apiresponse.ResponseMessage = apiresponse.ResponseMessage.Replace(EngagementPlaceHolders.RequestId, engagementDetail.EngagementCode).Replace(EngagementPlaceHolders.Status, status);
                        apiresponse.Result = response;
                    }
                    else
                        apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.BadRequestCode, Constants.EOB_Create_Fail, null);
                }

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return apiresponse;
        }

        #region Engagement Create and Update



        public APIResponseDTO<CreateOrUpdateEngagementDetailsResponse> CreateOrUpdateEngagementDetails(EngagementDetailsWithOthers engagementDetailsWithOthers, bool isSubSection)
        {
            var apiresponse = new APIResponseDTO<CreateOrUpdateEngagementDetailsResponse>();
            CreateOrUpdateEngagementDetailsResponse response = new CreateOrUpdateEngagementDetailsResponse();
            EngagementDetailsWithOthers resp = new EngagementDetailsWithOthers();

            TrialInfo beforeSnapshot = new TrialInfo();
            TrialInfo afterSnapShot = new TrialInfo();
            TrialInfo engActTrialInfo = new TrialInfo();
            AuditEngagementTrialInfo auditEngagementTrialInfo = new AuditEngagementTrialInfo();
            try
            {
                if (engagementDetailsWithOthers != null)
                {
                    if (engagementDetailsWithOthers.engagementDetailsDto != null)
                    {

                        var existingEngagementDetails = new EngagementDetail();
                        var engagementDetail = AutoMapping.Mapper.Map<EngagementDetail>(engagementDetailsWithOthers.engagementDetailsDto);

                        var legCat = _adatDBContext.MasterLegalStatuses.FirstOrDefault(p => p.Id == engagementDetailsWithOthers.engagementDetailsDto.LegalStatusId).LegalStatusCategory;

                        if (legCat == Constants.Category_CO) //Company Ctegory
                            engagementDetail.CompActComplianceApplicableFlg = true;

                        var auditFirmClientDetails = _adatDBContext.AuditFirmClientDetails.FirstOrDefault(p => p.Id == engagementDetailsWithOthers.engagementDetailsDto.AuditFirmClientDetailsId);


                        string engName = "";
                        if (engagementDetailsWithOthers.engagementDetailsDto.EngagementTypeName != null)
                            engName = engagementDetailsWithOthers.engagementDetailsDto.EngagementTypeName;
                        else
                            engName = _adatDBContext.MasterEngagementTypes.Where(p => p.Id == engagementDetailsWithOthers.engagementDetailsDto.EngagementTypeId).Select(p => p.EngType).FirstOrDefault();

                        // Engagement code creation based on type
                        if (engagementDetailsWithOthers.engagementDetailsDto.OnboardingType == EngagementOnbTypes.Remediation)
                            engagementDetail.EngagementCode = $"{auditFirmClientDetails.ClientAcronym}-{engName}-{engagementDetailsWithOthers.engagementDetailsDto.PeriodEnd.Value.Date.ToString(Constants.FormattedDateString)}_REM";

                        else if (engagementDetailsWithOthers.engagementDetailsDto.OnboardingType == EngagementOnbTypes.Restatement)
                            engagementDetail.EngagementCode = $"{auditFirmClientDetails.ClientAcronym}-{engName}-{engagementDetailsWithOthers.engagementDetailsDto.PeriodEnd.Value.Date.ToString(Constants.FormattedDateString)}_RES";

                        else
                            engagementDetail.EngagementCode = $"{auditFirmClientDetails.ClientAcronym}-{engName}-{engagementDetailsWithOthers.engagementDetailsDto.PeriodEnd.Value.Date.ToString(Constants.FormattedDateString)}";



                        if (engagementDetailsWithOthers.engagementDetailsDto.Id == 0)
                        {
                            //Check EngagementCode is Already Exits 
                            var existingEng = _adatDBContext.EngagementDetails.Where(p => p.EngagementCode == engagementDetail.EngagementCode && p.EngagementApprovalStatusId != Constants.Cancelled).FirstOrDefault();
                            if (existingEng != null)
                            {
                                apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.BadRequestCode, Constants.EOB_Create_Exist_Fail, null);
                                apiresponse.ResponseMessage = apiresponse.ResponseMessage.Replace(EngagementPlaceHolders.EngagementCode, engagementDetail.EngagementCode.ToString());
                                return apiresponse;
                            }

                            CreateEngagement(engagementDetailsWithOthers, engagementDetail, auditFirmClientDetails);
                        }
                        else
                        {
                            existingEngagementDetails = _adatDBContext.EngagementDetails.Where(p => p.Id == engagementDetailsWithOthers.engagementDetailsDto.Id).FirstOrDefault();
                            //When  level 1 is still in pending further updates are not allowed 
                            if (existingEngagementDetails.EngagementApprovalStatusId == Constants.Pending && existingEngagementDetails.ApprovalLevel == null && engagementDetailsWithOthers.engagementDetailsDto.ApprovalLevel == null && engagementDetailsWithOthers.engagementDetailsDto.EngagementApprovalStatusId == Constants.Pending)
                            {
                                apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.BadRequestCode, Constants.EOB_Create_Pend_Fail, null);
                                return apiresponse;
                            }

                            //Check EngagementCode is Already Exits 
                            var existingEng = _adatDBContext.EngagementDetails.Where(p => p.EngagementCode == engagementDetail.EngagementCode && p.EngagementApprovalStatusId != Constants.Cancelled && p.Id != existingEngagementDetails.Id).FirstOrDefault();
                            if (existingEng != null)
                            {
                                apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.BadRequestCode, Constants.EOB_Create_Exist_Fail, null);
                                apiresponse.ResponseMessage = apiresponse.ResponseMessage.Replace(EngagementPlaceHolders.EngagementCode, engagementDetail.EngagementCode.ToString());
                                return apiresponse;
                            }
                            UpdateEngagement(engagementDetailsWithOthers, existingEngagementDetails, engagementDetail);
                        }

                        //This will be handled after 1st level approval
                        if (engagementDetail.ApprovalLevel != null && engagementDetail.ApprovalLevel >= EngagementApprovalLevel.Level1)
                        {
                            //affter level 1  branch details edit/update
                            if (engagementDetailsWithOthers.engagementDetailsDto.CurrentPage == EngagementPage.EngagementBranch && engagementDetailsWithOthers.engagementBranchDetailDto != null && engagementDetailsWithOthers.engagementDetailsDto.OnboardingType != EngagementOnbTypes.Remediation)
                            {
                                //before snapshot for eng branch details

                                if (engagementDetail.ApprovalLevel == EngagementApprovalLevel.Level2 && engagementDetailsWithOthers.engagementBranchDetailDto != null)
                                {
                                    beforeSnapshot.engBranchDetailDto = new EngBranchDetailDtos();
                                    beforeSnapshot.engBranchDetailDto.engagementBranchDetailDtos = new List<EngBranchDetailDto>();
                                    var beforeBranchDetailsDto = AutoMapping.Mapper.Map<List<EngBranchDetailDto>>(_adatDBContext.EngagementBranchDetails.Where(y => y.EngagementDetailsId == engagementDetailsWithOthers.engDetailId).ToList());
                                    beforeSnapshot.engBranchDetailDto.engagementBranchDetailDtos.AddRange(beforeBranchDetailsDto);
                                }
                                if (engagementDetailsWithOthers.engagementBranchDetailDto.IdToRemove != null && engagementDetailsWithOthers.engagementBranchDetailDto.IdToRemove.Count > 0)
                                {
                                    // Store necessary details before deletion from the EngagementBranchDetails
                                    var engagementDetailsId = engagementDetailsWithOthers.engagementDetailsDto.Id;

                                    var engCode = _adatDBContext.EngagementBranchDetails
                                                .Where(p => p.EngagementDetailsId == engagementDetailsId)
                                                .Select(p => p.EngagementCode)
                                                .FirstOrDefault();

                                    if (engagementDetail.ApprovalLevel == EngagementApprovalLevel.Level2)
                                    {
                                        // Check if any item with the current engCode has RiskStepUC completed (status 11)
                                        var riskStepUCCompleted = _adatDBContext.EngagementRiskStatuses
                                                              .Where(p => p.EngCode == engCode && p.RiskProcess == Constants.UC && p.Status == Constants.Completed)
                                                              .Any();

                                        if (riskStepUCCompleted)
                                            throw new InvalidOperationException(Branch.NoOperationExcuted);
                                    }


                                    var branchCodesToRemove = _adatDBContext.EngagementBranchDetails
                                                              .Where(p => engagementDetailsWithOthers.engagementBranchDetailDto.IdToRemove.Contains(p.Id))
                                                              .Select(p => p.BranchCode).ToList();

                                    bool isBranchCodeExitInEngAfSectionConfig = _adatDBContext.EngagementAfSectionDetailsConfigs
                                                                                .Any(x => x.EngagementCode == engCode &&
                                                                                branchCodesToRemove.Contains(x.RiskStep));
                                    if (isBranchCodeExitInEngAfSectionConfig)
                                        // Perform additional deletions and updates within the boundary for eng af scetion details confic
                                        DeleteBranchEngAfSectionConfig(engCode, engagementDetailsId, branchCodesToRemove);

                                    // If no exception is thrown from DeleteBranchEngAfSectionConfig, proceed to remove the branch details
                                    var engagementBranchDetailToRemove = _adatDBContext.EngagementBranchDetails.Where(p => engagementDetailsWithOthers.engagementBranchDetailDto.IdToRemove.Contains(p.Id));
                                    _adatDBContext.EngagementBranchDetails.RemoveRange(engagementBranchDetailToRemove);
                                    _adatDBContext.SaveChanges();

                                }

                                if (engagementDetailsWithOthers.engagementBranchDetailDto.engagementBranchDetailDtos != null && engagementDetailsWithOthers.engagementBranchDetailDto.engagementBranchDetailDtos.Any())
                                {
                                    var engagementBranchDetailToUpdate = AutoMapping.Mapper.Map<List<EngagementBranchDetail>>(engagementDetailsWithOthers.engagementBranchDetailDto.engagementBranchDetailDtos.Where(k => k.Id != 0));
                                    if (engagementBranchDetailToUpdate != null && engagementBranchDetailToUpdate.Any())
                                    {
                                        foreach (var items in engagementBranchDetailToUpdate)
                                        {
                                            items.EngagementDetailsId = engagementDetail.Id;
                                            items.AuditFirmClientDetailsId = engagementDetail.AuditFirmClientDetailsId;
                                            items.EngagementCode = engagementDetail.EngagementCode;
                                        }
                                        _adatDBContext.EngagementBranchDetails.UpdateRange(engagementBranchDetailToUpdate);
                                        _adatDBContext.SaveChanges();
                                    }
                                    var engagementBranchDetailToAdd = AutoMapping.Mapper.Map<List<EngagementBranchDetail>>(engagementDetailsWithOthers.engagementBranchDetailDto.engagementBranchDetailDtos.Where(k => k.Id == 0));
                                    if (engagementBranchDetailToAdd != null && engagementBranchDetailToAdd.Count > 0)
                                    {
                                        foreach (var items in engagementBranchDetailToAdd)
                                        {
                                            items.EngagementDetailsId = engagementDetail.Id;
                                            items.AuditFirmClientDetailsId = engagementDetail.AuditFirmClientDetailsId;
                                            items.EngagementCode = engagementDetail.EngagementCode;
                                            if (items.BranchType == Constants.Branch_Division)
                                            {

                                                List<string> existingBranchCodes = _adatDBContext.EngagementBranchDetails
                                                        .Where(e => e.BranchType == Constants.Branch_Division &&
                                                             e.AuditFirmClientDetailsId == items.AuditFirmClientDetailsId &&
                                                             e.EngagementDetailsId == items.EngagementDetailsId)
                                                            .Select(e => e.BranchCode)
                                                              .ToList();

                                                if (existingBranchCodes.Contains(items.BranchCode))
                                                {
                                                    apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.BadRequestCode, Constants.EOB_Upsert_Branch_Fail, null);
                                                    apiresponse.ResponseMessage = apiresponse.ResponseMessage.Replace(EngagementPlaceHolders.BranchCode, items.BranchCode);

                                                    return apiresponse;
                                                }
                                            }
                                            else if (items.BranchType == Constants.Subsidiary)
                                            {

                                                List<string> existingBranchCodes = _adatDBContext.EngagementBranchDetails.Where(e => e.BranchType == Constants.Subsidiary && e.AuditFirmClientDetailsId == items.AuditFirmClientDetailsId && e.EngagementDetailsId == items.EngagementDetailsId).Select(e => e.BranchCode)
                                                              .ToList();
                                                if (existingBranchCodes.Contains(items.BranchCode))
                                                {
                                                    apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.BadRequestCode, Constants.EOB_Upsert_Branch_Fail, null);
                                                    apiresponse.ResponseMessage = apiresponse.ResponseMessage.Replace(EngagementPlaceHolders.BranchCode, items.BranchCode);
                                                    return apiresponse;
                                                }
                                            }
                                        }
                                        _adatDBContext.EngagementBranchDetails.AddRange(engagementBranchDetailToAdd);
                                        _adatDBContext.SaveChanges();

                                        if (engagementDetail.ApprovalLevel == EngagementApprovalLevel.Level2)
                                        {
                                            afterSnapShot.engBranchDetailDto = new EngBranchDetailDtos();
                                            afterSnapShot.engBranchDetailDto.engagementBranchDetailDtos = new List<EngBranchDetailDto>();

                                            //after snapshot
                                            var afterBranchDetails = AutoMapping.Mapper.Map<List<EngBranchDetailDto>>(_adatDBContext.EngagementBranchDetails.Where(y => y.EngagementDetailsId == engagementDetailsWithOthers.engDetailId).ToList());
                                            afterSnapShot.engBranchDetailDto.engagementBranchDetailDtos.AddRange(afterBranchDetails);
                                        }
                                        _adatDBContext.EngagementBranchDetails.UpdateRange(engagementBranchDetailToUpdate);
                                        _adatDBContext.SaveChanges();

                                        // HobranchUpdate logic for EngagementAfSectionDetailsConfigs
                                        var headOfficeDetail = _adatDBContext.EngagementBranchDetails.FirstOrDefault(x => x.EngagementCode == engagementDetail.EngagementCode);
                                        if (headOfficeDetail != null)
                                        {
                                            // Check if the HO branch details exist in EngagementAfSectionDetailsConfigs
                                            var headOfficeExistsInConfig = _adatDBContext.EngagementAfSectionDetailsConfigs
                                                .Any(e => e.EngagementCode == headOfficeDetail.EngagementCode && e.DocumentType == DocumentType.TBHO && e.RiskStep == headOfficeDetail.BranchCode);

                                            if (!headOfficeExistsInConfig)
                                                AddBranchDetailsToEngAfSectionDetailsConfigs(headOfficeDetail.BranchType, headOfficeDetail.BranchCode, headOfficeDetail.EngagementCode, headOfficeDetail.EngagementDetailsId);

                                        }


                                        //Handle Addition logic for branch details add or update in the EngagementAfSectionDetailsConfigs table
                                        foreach (var branchDetail in engagementBranchDetailToAdd)
                                            AddBranchDetailsToEngAfSectionDetailsConfigs(branchDetail.BranchType, branchDetail.BranchCode, branchDetail.EngagementCode, branchDetail.EngagementDetailsId);


                                        bool isBranch = engagementBranchDetailToAdd.Any(x => x.BranchType == Constants.Branch_Division);
                                        bool isSub = engagementBranchDetailToAdd.Any(x => x.BranchType == Constants.Subsidiary);

                                        if (isBranch)
                                            ProcessConAndCapRecords(engagementDetail.EngagementCode, engagementDetailsWithOthers.engagementDetailsDto.Id, DocumentType.TBBR, DocumentType.TBSACONS, ConsolidationConstants.SAFileName, DocumentType.TBSACAP);

                                        if (isSub)
                                            ProcessConAndCapRecords(engagementDetail.EngagementCode, engagementDetailsWithOthers.engagementDetailsDto.Id, DocumentType.TBSUB, DocumentType.TBCFS, ConsolidationConstants.CFSFileName, DocumentType.TBCFSCAP);


                                    }
                                }
                            }

                            if (engagementDetailsWithOthers.engagementDetailsDto.CurrentPage == EngagementPage.EngagementTeam && engagementDetailsWithOthers.engagementTeamsDetailDto != null && engagementDetailsWithOthers.engagementDetailsDto.OnboardingType != EngagementOnbTypes.Remediation)
                            {
                                UpdateEngagementTeam(engagementDetailsWithOthers, existingEngagementDetails, engagementDetail);
                            }

                            if (engagementDetailsWithOthers.engagementDetailsDto.CurrentPage == EngagementPage.EngagementAFC && (engagementDetailsWithOthers.engagementDetailsDto.EngagementApprovalStatusId == Constants.Draft || engagementDetailsWithOthers.engagementDetailsDto.EngagementApprovalStatusId == Constants.Approved) && engagementDetailsWithOthers.engagementAFSectionConfigDto != null && engagementDetailsWithOthers.engagementAFSectionConfigDto.Count > 0)
                            {
                                UpdateEngagementAFC(engagementDetailsWithOthers, existingEngagementDetails, engagementDetail);
                            }

                            if (existingEngagementDetails.ApprovalLevel == EngagementApprovalLevel.Level2 && existingEngagementDetails.EngagementApprovalStatusId == Constants.Approved && engagementDetailsWithOthers.engagementDetailsDto.CurrentPage == EngagementPage.EngagementReviewPage)
                            {
                                var engagementAFSectionConfigDto = AutoMapping.Mapper.Map<List<EngagementAfSectionConfig>>(engagementDetailsWithOthers.engagementAFSectionConfigDto);
                                HandleInscopeChanges(existingEngagementDetails, engagementAFSectionConfigDto);
                            }

                            if (engagementDetail.ApprovalLevel == LevelConstants.Level2)
                            {
                                if (engagementDetailsWithOthers.engagementTeamsDetailDto != null && engagementDetailsWithOthers.engagementTeamsDetailDto.engagementTeamsDetailDtos != null && engagementDetailsWithOthers.engagementTeamsDetailDto.engagementTeamsDetailDtos.Any())
                                {
                                    engActTrialInfo.engTeamsDtos = new EngagementTeamsDetailDtos();
                                    engActTrialInfo.engTeamsDtos.engagementTeamsDetailDtos = new List<EngagementTeamDetailDto>();
                                    engActTrialInfo.engTeamsDtos.engagementTeamsDetailDtos.AddRange(engagementDetailsWithOthers.engagementTeamsDetailDto.engagementTeamsDetailDtos);

                                }
                                if (engagementDetailsWithOthers.engagementAFSectionConfigDto != null && engagementDetailsWithOthers.engagementAFSectionConfigDto.Any())
                                {
                                    engActTrialInfo.engAFSecConfigDtos = new List<EngagementAFSectionConfigDto>();
                                    engActTrialInfo.engAFSecConfigDtos.AddRange(engagementDetailsWithOthers.engagementAFSectionConfigDto);
                                }
                                if (engagementDetail.EngagementApprovalStatusId == Constants.Approved && engagementDetailsWithOthers.engagementDetailsDto.CurrentPage == 7)
                                {
                                    string siteUrl = _appSettings.SPBaseUrl + "/sites/{firmCode}/{auditRequestId}";
                                    var auditFirmDetail = _adatDBContext.AuditFirmClientDetails.FirstOrDefault(x => x.Id == engagementDetail.AuditFirmClientDetailsId);
                                    string? auditRequestId = string.Empty;
                                    string? firmCode = string.Empty;
                                    if (auditFirmDetail != null)
                                    {
                                        auditRequestId = auditFirmDetail?.AuditClientRequestId;
                                        firmCode = _adatDBContext.AuditFirmDetails.FirstOrDefault(x => x.Id == auditFirmDetail.FirmDetailsId)?.FirmCode;
                                        if (firmCode != null && auditRequestId != null)
                                        {
                                            EngagementActivity engagementActivity = new EngagementActivity();
                                            engagementActivity.EngagementActivityType = Constants.Updation;
                                            engagementActivity.EngagementId = engagementDetailsWithOthers.engDetailId;
                                            engagementActivity.Status = Constants.New;
                                            engagementActivity.UpdationDetails = JsonConvert.SerializeObject(engActTrialInfo).ToString();
                                            engagementActivity.EngagementCode = engagementDetail.EngagementCode;
                                            engagementActivity.SiteUrl = siteUrl.Replace(EngagementPlaceHolders.FirmCode, firmCode).Replace(EngagementPlaceHolders.AuditRequestId, auditRequestId);
                                            _adatDBContext.EngagementActivities.Add(engagementActivity);
                                            _adatDBContext.SaveChanges();
                                        }
                                    }
                                }

                                auditEngagementTrialInfo.BeforeSnapshot = JsonConvert.SerializeObject(beforeSnapshot).ToString();
                                auditEngagementTrialInfo.AfterSnapshot = JsonConvert.SerializeObject(afterSnapShot).ToString();
                                auditEngagementTrialInfo.TimeStamp = DateTime.Now;
                                auditEngagementTrialInfo.EngagementDetailsId = engagementDetail.Id;
                                _adatDBContext.AuditEngagementTrialInfos.Add(auditEngagementTrialInfo);
                                _adatDBContext.SaveChanges();
                            }
                        }



                        if (engagementDetailsWithOthers.emailNotificationDto != null && engagementDetailsWithOthers.emailNotificationDto.MailTo != null && engagementDetailsWithOthers.engagementDetailsDto.EngagementApprovalStatusId != Constants.Draft && engagementDetailsWithOthers.engagementDetailsDto.ApprovalLevel != 2)
                        {
                            //
                            if (!string.IsNullOrEmpty(engagementDetailsWithOthers.engagementDetailsDto.EngagementCode))
                                engagementDetailsWithOthers.emailNotificationDto.MailBody = engagementDetailsWithOthers.emailNotificationDto.MailBody.Replace("*RequestID*", engagementDetailsWithOthers.engagementDetailsDto.EngagementCode);
                            else
                                engagementDetailsWithOthers.emailNotificationDto.MailBody = engagementDetailsWithOthers.emailNotificationDto.MailBody.Replace("*RequestID*", "");
                            _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(engagementDetailsWithOthers.emailNotificationDto));
                            _adatDBContext.SaveChanges();
                        }
                        else if (engagementDetailsWithOthers.emailNotificationDto != null && engagementDetailsWithOthers.emailNotificationDto.MailTo != null && engagementDetailsWithOthers.engagementDetailsDto.EngagementApprovalStatusId != 7)
                        {
                            if (!string.IsNullOrEmpty(engagementDetailsWithOthers.engagementDetailsDto.EngagementCode) && engagementDetailsWithOthers.engagementTeamsDetailDto != null && engagementDetailsWithOthers.engagementAFSectionConfigDto != null)
                                if (engagementDetailsWithOthers.engagementDetailsDto.ApprovalLevel == LevelConstants.Level2 && engagementDetailsWithOthers.engagementDetailsDto.EngagementApprovalStatusId == Constants.Approved && engagementDetailsWithOthers.engagementDetailsDto.CurrentPage == 7)
                                {
                                    var engagementDesignation = _adatDBContext.MasterEngagementRoles.ToList();
                                    engagementDetailsWithOthers.emailNotificationDto.MailTo = string.Join(";", engagementDetailsWithOthers.engagementTeamsDetailDto.engagementTeamsDetailDtos.Select(x => x.UserMailId));
                                    engagementDetailsWithOthers.emailNotificationDto.MailSubject = engagementDetailsWithOthers.engagementDetailsDto.EngagementCode + " - Engagement Details Updated";
                                    engagementDetailsWithOthers.emailNotificationDto.MailBody = GenerateEngagementMailBody(engagementDetailsWithOthers.engagementDetailsDto, engagementDetailsWithOthers.engagementBranchDetailDto, engagementDetailsWithOthers.engagementTeamsDetailDto, engagementDetailsWithOthers.engagementAFSectionConfigDto);
                                }
                            //else
                            //engagementDetailsWithOthers.emailNotificationDto.MailBody = ApprovalLevel2MailBody(engagementDetailsWithOthers.engagementDetailsDto.EngagementCode, engagementDetail.Id, engagementDetailsWithOthers.engagementTeamsDetailDto, engagementDetailsWithOthers.engagementAFSectionConfigDto);

                            _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(engagementDetailsWithOthers.emailNotificationDto));
                            _adatDBContext.SaveChanges();
                        }

                        response.id = engagementDetail.Id.ToString();
                        //response.engagementDetails = GetEngagementDetails(engagementDetail.Id, isSubSection);
                        response.engagementDetails = GetEngagementFullDetails(engagementDetail.Id, isSubSection);
                        var status = _adatDBContext.MasterApprovalStatuses.FirstOrDefault(x => x.Id == engagementDetail.EngagementApprovalStatusId).StatusName;
                        apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.SuccessCode, Constants.EOBR_Create_Suc, null);
                        apiresponse.ResponseMessage = apiresponse.ResponseMessage.Replace(EngagementPlaceHolders.RequestId, engagementDetail.EngagementCode).Replace(EngagementPlaceHolders.Status, status);
                        apiresponse.Result = response;
                    }
                    else
                        apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.BadRequestCode, Constants.EOB_Create_Fail, null);
                }

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return apiresponse;
        }


        private bool UpdateEngagement(EngagementDetailsWithOthers engagementDetailsWithOthers, EngagementDetail existingEngagementDetails, EngagementDetail engagementDetail)
        {
            bool _result = false;
            try
            {
                if (existingEngagementDetails.ApprovalLevel == null && engagementDetailsWithOthers.engagementDetailsDto.ApprovalLevel == null && engagementDetailsWithOthers.engagementDetailsDto.EngagementApprovalStatusId == Constants.Pending)
                {
                    //Create a pending in Worklist table too 
                    var engagementDetailsWorklist = _adatDBContext.EngagementDetailsWorklists.Where(p => p.EngagementDetailsId == engagementDetailsWithOthers.engagementDetailsDto.Id).ToList();
                    var engagementWorkListMapper = new EngagementDetailsWorklist();
                    engagementWorkListMapper.Id = 0;
                    engagementWorkListMapper.ApprovalUserId = engagementDetailsWithOthers.engagementDetailsWorklistDtos[0].ApprovalUserId;
                    engagementWorkListMapper.Level = engagementDetailsWithOthers.engagementDetailsWorklistDtos[0].Level;
                    engagementWorkListMapper.ApprovalTimeStamp = DateTime.Now;
                    engagementWorkListMapper.StatusId = engagementDetailsWithOthers.engagementDetailsWorklistDtos[0].StatusId;
                    engagementWorkListMapper.EngagementDetailsId = engagementDetailsWithOthers.engagementDetailsWorklistDtos[0].EngagementDetailsId;
                    engagementWorkListMapper.Comment = engagementDetailsWithOthers.engagementDetailsWorklistDtos[0].Comment;

                    if (engagementDetailsWorklist == null || engagementDetailsWorklist.Count == 0)
                        engagementWorkListMapper.Versions = 1;
                    else
                    {
                        var lastEng = engagementDetailsWorklist.OrderBy(p => p.Versions).ToList().LastOrDefault();
                        engagementWorkListMapper.Versions = lastEng.Versions + 1;
                    }
                    _adatDBContext.EngagementDetailsWorklists.Add(engagementWorkListMapper);
                    _adatDBContext.SaveChanges();
                }
                else if (existingEngagementDetails.ApprovalLevel == EngagementApprovalLevel.Level1 && engagementDetailsWithOthers.engagementDetailsDto.ApprovalLevel == 1 && engagementDetailsWithOthers.engagementDetailsDto.EngagementApprovalStatusId == Constants.Pending)
                {
                    var engagementDetailsWorklist = _adatDBContext.EngagementDetailsWorklists.Where(p => p.EngagementDetailsId == engagementDetailsWithOthers.engagementDetailsDto.Id).ToList();
                    var engagementWorkListMapper = new EngagementDetailsWorklist();
                    engagementWorkListMapper.Id = 0;
                    engagementWorkListMapper.ApprovalUserId = engagementDetailsWithOthers.engagementDetailsWorklistDtos[0].ApprovalUserId;
                    engagementWorkListMapper.Level = engagementDetailsWithOthers.engagementDetailsWorklistDtos[0].Level;
                    engagementWorkListMapper.ApprovalTimeStamp = DateTime.Now;
                    engagementWorkListMapper.StatusId = engagementDetailsWithOthers.engagementDetailsWorklistDtos[0].StatusId;
                    engagementWorkListMapper.EngagementDetailsId = engagementDetailsWithOthers.engagementDetailsWorklistDtos[0].EngagementDetailsId;
                    engagementWorkListMapper.Comment = engagementDetailsWithOthers.engagementDetailsWorklistDtos[0].Comment;

                    var lastEng = engagementDetailsWorklist.OrderBy(p => p.Versions).ToList().LastOrDefault();
                    engagementWorkListMapper.Versions = lastEng.Versions + 1;

                    _adatDBContext.EngagementDetailsWorklists.Add(engagementWorkListMapper);
                    _adatDBContext.SaveChanges();
                }

                if (existingEngagementDetails.ApprovalLevel != null && existingEngagementDetails.ApprovalLevel >= EngagementApprovalLevel.Level1)
                {

                    if (existingEngagementDetails.ApprovalLevel == EngagementApprovalLevel.Level1)
                    {

                        //existingEngagementDetails.EngagementApprovalStatusId = engagementDetailsWithOthers.engagementDetailsDto.EngagementApprovalStatusId;
                        existingEngagementDetails = AutoMapping.Mapper.Map<EngagementDetail>(engagementDetailsWithOthers.engagementDetailsDto);
                        _adatDBContext.EngagementDetails.Update(existingEngagementDetails).Property(p => p.Id).IsModified = false;
                        _adatDBContext.SaveChanges();
                    }
                    //Updation will not happen if the approval level is either 1 or greater than 1.
                    //No cases handled
                }
                else
                {
                    _adatDBContext.EngagementDetails.Update(engagementDetail).Property(p => p.Id).IsModified = false;
                    _adatDBContext.SaveChanges();
                }
                _result = true;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
            return _result;
        }

        private bool CreateEngagement(EngagementDetailsWithOthers engagementDetailsWithOthers, EngagementDetail engagementDetail, AuditFirmClientDetail clientAcronym)
        {
            bool _result = false;
            try
            {


                _adatDBContext.EngagementDetails.Add(engagementDetail);
                _adatDBContext.SaveChanges();

                //if the engagement onboarding type is Remediation
                if ((engagementDetailsWithOthers.engagementDetailsDto.OnboardingType == EngagementOnbTypes.Remediation || engagementDetailsWithOthers.engagementDetailsDto.OnboardingType == EngagementOnbTypes.Restatement) && engagementDetail.ParentEngagementId != null)
                {
                    var parentEngagement = _adatDBContext.EngagementDetails.Where(x => x.EngagementCode == engagementDetail.ParentEngagementId).FirstOrDefault();
                    engagementDetail.CaroapplicableFlg = parentEngagement.CaroapplicableFlg;
                    engagementDetail.EqcrapplicabiltyFlg = parentEngagement.EqcrapplicabiltyFlg;
                    engagementDetail.EntityClassification = parentEngagement.EntityClassification;
                    engagementDetail.EntitySize = parentEngagement.EntitySize;
                    engagementDetail.IcfrreportingApplicableFlg = parentEngagement.IcfrreportingApplicableFlg;
                    engagementDetail.BranchDetailsApplicableFlg = parentEngagement.BranchDetailsApplicableFlg;
                    engagementDetail.QandAdetailsJson = parentEngagement.QandAdetailsJson;
                    _adatDBContext.EngagementDetails.Update(engagementDetail);
                    _adatDBContext.SaveChanges();
                    var parentBranchDetails = _adatDBContext.EngagementBranchDetails.Where(x => x.EngagementCode == engagementDetail.ParentEngagementId && x.EngagementDetailsId != engagementDetail.Id).ToList();
                    foreach (var BranchDetail in parentBranchDetails)
                    {
                        BranchDetail.Id = 0;
                        BranchDetail.EngagementDetailsId = engagementDetail.Id;
                        BranchDetail.EngagementCode = engagementDetail.EngagementCode;
                        BranchDetail.AuditFirmClientDetailsId = engagementDetail.AuditFirmClientDetailsId;
                    }
                    _adatDBContext.EngagementBranchDetails.AddRange(parentBranchDetails);
                    _adatDBContext.SaveChanges();
                }
                else
                {

                    var branchDetail = new EngagementBranchDetail();
                    branchDetail.Id = 0;
                    branchDetail.AuditFirmClientDetailsId = engagementDetailsWithOthers.engagementDetailsDto.AuditFirmClientDetailsId;
                    branchDetail.EngagementDetailsId = engagementDetail.Id;
                    branchDetail.EngagementCode = engagementDetail.EngagementCode;
                    branchDetail.BranchType = Constants.HeadOffice;
                    branchDetail.BranchCode = clientAcronym.ClientAcronym;
                    branchDetail.BranchLocation = clientAcronym.ClientOrganizationName;

                    _adatDBContext.EngagementBranchDetails.Add(branchDetail);
                    _adatDBContext.SaveChanges();

                }

                _result = true;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
            return _result;
        }

        private bool UpdateEngagementTeam(EngagementDetailsWithOthers engagementDetailsWithOthers, EngagementDetail existingEngagementDetails, EngagementDetail engagementDetail)
        {
            bool _result = false;
            try
            {
                TrialInfo beforeSnapshot = new TrialInfo();
                TrialInfo afterSnapShot = new TrialInfo();


                if (engagementDetailsWithOthers.engagementTeamsDetailDto.engagementTeamsDetailDtos != null && engagementDetailsWithOthers.engagementTeamsDetailDto.engagementTeamsDetailDtos.Any())
                {
                    beforeSnapshot.engTeamsDtos = new EngagementTeamsDetailDtos();
                    beforeSnapshot.engTeamsDtos.engagementTeamsDetailDtos = new List<EngagementTeamDetailDto>();

                    // Before snapshot
                    var beforeEngTeamsDto = AutoMapping.Mapper.Map<List<EngagementTeamDetailDto>>(_adatDBContext.EngagementTeamDetails.Where(y => y.EngagementDetailsId == engagementDetailsWithOthers.engDetailId).ToList());
                    beforeSnapshot.engTeamsDtos.engagementTeamsDetailDtos.AddRange(beforeEngTeamsDto);
                }

                if (existingEngagementDetails.ApprovalLevel != EngagementApprovalLevel.Level2 && engagementDetailsWithOthers.engagementTeamsDetailDto.IdToRemove != null && engagementDetailsWithOthers.engagementTeamsDetailDto.IdToRemove.Any())
                {
                    var engagementTeamsDetailToRemove = _adatDBContext.EngagementTeamDetails.Where(p => engagementDetailsWithOthers.engagementTeamsDetailDto.IdToRemove.Contains(p.Id));
                    _adatDBContext.EngagementTeamDetails.RemoveRange(engagementTeamsDetailToRemove);
                    _adatDBContext.SaveChanges();
                }

                var engagementTeamsDetailToUpdate = AutoMapping.Mapper.Map<List<EngagementTeamDetail>>(engagementDetailsWithOthers.engagementTeamsDetailDto.engagementTeamsDetailDtos.Where(k => k.Id != 0));
                var engagementTeamUsers = _adatDBContext.EngagementTeamDetails.Where(c => c.EngagementDetailsId == engagementDetail.Id).ToList();

                if (engagementTeamsDetailToUpdate != null)
                {
                    if (existingEngagementDetails.ApprovalLevel == EngagementApprovalLevel.Level2 && existingEngagementDetails.EngagementApprovalStatusId == Constants.Approved)
                    {
                        var updateEngagementTeamUsersStatus = new List<EngagementTeamDetail>();

                        foreach (var items in engagementTeamsDetailToUpdate)
                        {
                            items.EngagementDetailsId = engagementDetail.Id;
                            items.EngagementCode = engagementDetail.EngagementCode;
                            if (engagementTeamUsers.Any(x => x.Id == items.Id && x.Status != items.Status)) // Check whether the users having same status, At that case we need to ignore
                                updateEngagementTeamUsersStatus.Add(items);
                        }
                        _adatDBContext.EngagementTeamDetails.UpdateRange(engagementTeamsDetailToUpdate);
                        _adatDBContext.SaveChanges();

                        ChangeAllocationUsersStatus(updateEngagementTeamUsersStatus, engagementDetail.Id); // Modify under engAf allocations & Doc allocations 
                    }
                    else
                    {
                        foreach (var items in engagementTeamsDetailToUpdate)
                        {
                            items.EngagementDetailsId = engagementDetail.Id;
                            items.EngagementCode = engagementDetail.EngagementCode;
                        }
                        _adatDBContext.EngagementTeamDetails.UpdateRange(engagementTeamsDetailToUpdate);
                        _adatDBContext.SaveChanges();
                    }
                }

                var engagementTeamsDetailToAdd = AutoMapping.Mapper.Map<List<EngagementTeamDetail>>(engagementDetailsWithOthers.engagementTeamsDetailDto.engagementTeamsDetailDtos.Where(k => k.Id == 0));
                if (engagementTeamsDetailToAdd != null)
                {
                    foreach (var items in engagementTeamsDetailToAdd)
                    {
                        items.EngagementDetailsId = engagementDetail.Id;
                        items.EngagementCode = engagementDetail.EngagementCode;
                        items.Status = EngagementTeamUsersStatus.Active;
                    }
                    _adatDBContext.EngagementTeamDetails.AddRange(engagementTeamsDetailToAdd);
                    _adatDBContext.SaveChanges();
                }

                if (engagementDetailsWithOthers.engagementTeamsDetailDto.engagementTeamsDetailDtos != null && engagementDetailsWithOthers.engagementTeamsDetailDto.engagementTeamsDetailDtos.Any())
                {
                    afterSnapShot.engTeamsDtos = new EngagementTeamsDetailDtos();
                    afterSnapShot.engTeamsDtos.engagementTeamsDetailDtos = new List<EngagementTeamDetailDto>();

                    //after snapshot
                    var afterEngTeamsDto = AutoMapping.Mapper.Map<List<EngagementTeamDetailDto>>(_adatDBContext.EngagementTeamDetails.Where(y => y.EngagementDetailsId == engagementDetailsWithOthers.engDetailId).ToList());
                    afterSnapShot.engTeamsDtos.engagementTeamsDetailDtos.AddRange(afterEngTeamsDto);
                }

                _result = true;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
            return _result;
        }

        private bool UpdateEngagementAFC(EngagementDetailsWithOthers engagementDetailsWithOthers, EngagementDetail existingEngagementDetails, EngagementDetail engagementDetail)
        {
            bool _result = false;
            try
            {
                TrialInfo beforeSnapshot = new TrialInfo();
                TrialInfo afterSnapShot = new TrialInfo();


                var existingSectionConfig = _adatDBContext.EngagementAfSectionConfigs.Where(y => y.EngagementDetailsId == engagementDetailsWithOthers.engDetailId).ToList();
                //before snapshot
                if (engagementDetail.ApprovalLevel == EngagementApprovalLevel.Level2)
                {
                    beforeSnapshot.engAFSecConfigDtos = new List<EngagementAFSectionConfigDto>();
                    var beforeEngAFSecConfigDto = AutoMapping.Mapper.Map<List<EngagementAFSectionConfigDto>>(existingSectionConfig);
                    beforeSnapshot.engAFSecConfigDtos.AddRange(beforeEngAFSecConfigDto);
                }
                var engagementAFSectionConfigDto = AutoMapping.Mapper.Map<List<EngagementAfSectionConfig>>(engagementDetailsWithOthers.engagementAFSectionConfigDto);


                // var upDatedSectionConfig = _adatDBContext.EngagementAfSectionConfigs.Where(y => y.EngagementDetailsId == engagementDetailsWithOthers.engDetailId).ToList();
                var sectionsToBeIncluded = engagementAFSectionConfigDto.Where(x => x.InscopeFlg == true).ToList();
                var sectionsToBeExcluded = engagementAFSectionConfigDto.Where(x => x.InscopeFlg == false).ToList();

                //get the lsit of the Tb Inclusion flag as true
                var sectionToBeIncluededForTb = engagementAFSectionConfigDto.Where(x => x.TbinclusionFlg.HasValue && x.TbinclusionFlg.Value).ToList();

                UpdateRiskConfigurationOnSubmit(engagementDetail, sectionsToBeIncluded, sectionsToBeExcluded);



                _adatDBContext.EngagementAfSectionConfigs.UpdateRange(engagementAFSectionConfigDto);
                _adatDBContext.SaveChanges();
                //Get the branch details based on eng code
                var branchDetailsForHeadOfficeAndDivision = _adatDBContext.EngagementBranchDetails
                    .Where(b => b.EngagementCode == engagementDetailsWithOthers.engagementDetailsDto.EngagementCode
                    && (b.BranchType == Constants.HeadOffice || b.BranchType == Constants.Branch_Division)).ToList();

                //sheets details to add or update for section
                if (branchDetailsForHeadOfficeAndDivision != null && branchDetailsForHeadOfficeAndDivision.Any())
                    ProcessSectionsForTB(branchDetailsForHeadOfficeAndDivision, sectionsToBeIncluded, sectionsToBeExcluded, sectionToBeIncluededForTb);

                // after snapshot
                if (engagementDetail.ApprovalLevel == EngagementApprovalLevel.Level2)
                {
                    afterSnapShot.engAFSecConfigDtos = new List<EngagementAFSectionConfigDto>();
                    var afterEngAFSecConfigDto = AutoMapping.Mapper.Map<List<EngagementAFSectionConfigDto>>(existingSectionConfig);
                    afterSnapShot.engAFSecConfigDtos.AddRange(afterEngAFSecConfigDto);
                }

                foreach (var sectionAlloc in engagementDetailsWithOthers.engagementAFSectionConfigDto)
                {
                    if (sectionAlloc.SectionAllocationDtos != null)
                    {
                        if (existingEngagementDetails.ApprovalLevel != EngagementApprovalLevel.Level2 && sectionAlloc.SectionAllocationDtos.IdsToRemove != null)
                        {
                            var engagementSectionAllocationToRemove = _adatDBContext.EngagementAfSectionAllocations.Where(p => sectionAlloc.SectionAllocationDtos.IdsToRemove.Contains(p.Id));
                            _adatDBContext.EngagementAfSectionAllocations.RemoveRange(engagementSectionAllocationToRemove);
                            _adatDBContext.SaveChanges();
                        }

                        var engagementSectionAllocationsToUpdate = AutoMapping.Mapper.Map<List<EngagementAfSectionAllocation>>(sectionAlloc.SectionAllocationDtos.engagementSectionAllocationList.Where(k => k.id != 0));
                        if (engagementSectionAllocationsToUpdate != null)
                        {
                            if (existingEngagementDetails.ApprovalLevel == EngagementApprovalLevel.Level2 && existingEngagementDetails.EngagementApprovalStatusId == Constants.Approved)
                            {
                                var updateSectionAllocation = new List<EngagementAfSectionAllocation>();
                                var engagementAfSectionAllocation = _adatDBContext.EngagementAfSectionAllocations.Where(x => x.EngagementCode == engagementDetail.EngagementCode).ToList();

                                foreach (var items in engagementSectionAllocationsToUpdate)
                                {
                                    items.EngagementDetailsId = engagementDetail.Id;
                                    items.EngagementCode = engagementDetail.EngagementCode;

                                    if (engagementAfSectionAllocation.Any(x => x.Id == items.Id && x.Status != items.Status)) // Check whether the users having same status, At that case we need to ignore
                                        updateSectionAllocation.Add(items);
                                }

                                _adatDBContext.EngagementAfSectionAllocations.UpdateRange(engagementSectionAllocationsToUpdate);
                                _adatDBContext.SaveChanges();

                                ChangeAFDocAllocationUsersStatus(updateSectionAllocation, sectionAlloc.EngagementDetailsId, sectionAlloc.SectionCode);
                            }
                            else
                            {
                                foreach (var items in engagementSectionAllocationsToUpdate)
                                {
                                    items.EngagementDetailsId = engagementDetail.Id;
                                    items.EngagementCode = engagementDetail.EngagementCode;
                                }

                                _adatDBContext.EngagementAfSectionAllocations.UpdateRange(engagementSectionAllocationsToUpdate);
                                _adatDBContext.SaveChanges();

                            }

                        }

                        var engagementSectionAllocationsToAdd = AutoMapping.Mapper.Map<List<EngagementAfSectionAllocation>>(sectionAlloc.SectionAllocationDtos.engagementSectionAllocationList.Where(k => k.id == 0));
                        if (engagementSectionAllocationsToAdd != null)
                        {
                            foreach (var items in engagementSectionAllocationsToAdd)
                            {
                                if (!(_adatDBContext.EngagementAfSectionAllocations.Any(x => x.UserId == items.UserId && x.EngagementCode == engagementDetail.EngagementCode)))
                                {
                                    items.EngagementDetailsId = engagementDetail.Id;
                                    items.EngagementCode = engagementDetail.EngagementCode;
                                    items.Status = EngagementTeamUsersStatus.Active;
                                    _adatDBContext.EngagementAfSectionAllocations.Add(items);
                                    _adatDBContext.SaveChanges();
                                }
                            }
                        }
                    }
                }
                //To check if sectionDetails to be saved here or in seperate  API
                _result = true;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
            return _result;
        }


        #endregion
        private void ProcessConAndCapRecords(string engagementCode, int? engDetailsId, string initialDocType, string consDocType, string fileName, string capDocType)
        {
            // Check if any record matches the given engagement code and initial document type(TBBR or TBSUB), and has a non-null RiskStep
            bool initialDocExistsWithRiskStep = _adatDBContext.EngagementAfSectionDetailsConfigs
                                            .Any(e => e.EngagementCode == engagementCode && e.DocumentType == initialDocType && e.RiskStep != null);



            if (initialDocExistsWithRiskStep)
            {
                // Check if a consolidation document(TBSACONS or TBCFS) is non- nullable then it maeans the record is already update for consolidations documnets
                bool consDocExistsWithNullOrEmptyDocCode = _adatDBContext.EngagementAfSectionDetailsConfigs
                    .Any(e => e.EngagementCode == engagementCode && e.DocumentType == consDocType && string.IsNullOrEmpty(e.DocumentCode));

                if (consDocExistsWithNullOrEmptyDocCode)
                {
                    //Update document type TBSACONS or TBCFS
                    UpdateConsolidationDoc(engagementCode, engDetailsId, consDocType, fileName);

                    // Update SA Cap record flags for TBSACAP or TCCFSCAP
                    UpdateFlagsForDocumentType(engagementCode, engDetailsId, capDocType);
                }
            }
        }

        private void ProcessSectionsForTB(List<EngagementBranchDetail> branchDetailsForHeadOfficeAndDivision, List<EngagementAfSectionConfig> sectionsToBeIncluded, List<EngagementAfSectionConfig> sectionsToBeExcluded, List<EngagementAfSectionConfig> sectionToBeIncluededForTb)
        {
            //this will be proced for all the section whoes inscop is true irreseptive of  when the inscop yes
            // Combine all sections to process
            var sectionsToProcess = sectionsToBeIncluded.Concat(sectionsToBeExcluded).Concat(sectionToBeIncluededForTb).Distinct().ToList();

            // Loop through each branch
            foreach (var branchDetails in branchDetailsForHeadOfficeAndDivision)
            {
                // Loop through each section for the current branch
                foreach (var section in sectionsToProcess)
                {
                    if (section.TbinclusionFlg.HasValue && section.TbinclusionFlg.Value)
                    {
                        if (section.InscopeFlg.HasValue && section.InscopeFlg.Value)
                        {
                            // Process TBPAP for sections with TB and Inscope both true
                            ProcessSectionDetailsForSaConficDetial(branchDetails.BranchCode, branchDetails.EngagementCode, branchDetails.EngagementDetailsId, section.SectionCode, DocumentType.TBPAP, SaConficDetailsRiskStep.PAP);

                            // Process TBST for sections with TB and Inscope both true
                            ProcessSectionDetailsForSaConficDetial(branchDetails.BranchCode, branchDetails.EngagementCode, branchDetails.EngagementDetailsId, section.SectionCode, DocumentType.TBST, SaConficDetailsRiskStep.ST);
                        }
                        else
                            // Process TBST only for sections with TB true and Inscope false
                            ProcessSectionDetailsForSaConficDetial(branchDetails.BranchCode, branchDetails.EngagementCode, branchDetails.EngagementDetailsId, section.SectionCode, DocumentType.TBST, SaConficDetailsRiskStep.ST);
                    }
                }
            }
        }

        private void ProcessSectionDetailsForSaConficDetial(string branchCode, string engagementCode, int? engDetailsId, string? sectionCode, string docType, string riskStep)
        {
            var sectionDetails = _adatDBContext.EngagementAfSectionDetailsConfigs.Where(x => x.EngagementCode == engagementCode &&
                                 x.SectionCode == sectionCode && x.DocumentType == docType).ToList();
            if (sectionDetails.Count > 0)
            {
                if (sectionDetails.Count == 1 && sectionDetails.Any(e => e.RiskStep == SaConficDetailsRiskStep.PAP || e.RiskStep == SaConficDetailsRiskStep.ST))
                {
                    // Update the existing record with  RiskStep as branch code
                    sectionDetails[0].RiskStep = branchCode;

                    _adatDBContext.EngagementAfSectionDetailsConfigs.Update(sectionDetails[0]);
                    _adatDBContext.SaveChanges();
                }

                else
                {
                    if (!sectionDetails.Any(e => e.RiskStep == branchCode && e.DocumentType == docType))
                    {
                        var existingSectionDetails = sectionDetails.OrderByDescending(e => e.DocumentCode).FirstOrDefault();

                        CreateNewRecordForEngAfSecDetailsConfig(existingSectionDetails, engagementCode, engDetailsId, branchCode, docType, sectionDetails);
                    }
                }
            }
        }

        public void AddBranchDetailsToEngAfSectionDetailsConfigs(int? branchType, string branchCode, string engagementCode, int? engagementDetailsId)
        {
            switch (branchType)
            {
                case Constants.HeadOffice:
                    AssignDocTypeAndRiskStepForHO(branchCode, engagementCode, engagementDetailsId);
                    break;

                case Constants.Branch_Division:
                    AssignDocTypeAndRiskStepForBranch(branchCode, engagementCode, engagementDetailsId);
                    break;

                case Constants.Subsidiary:
                    AssignDocTypeAndRiskStepForSubsidiary(branchCode, engagementCode, engagementDetailsId);
                    break;

                default:
                    throw new ArgumentException(Branch.InvalidBranchType);
            }
        }

        private void AssignDocTypeAndRiskStepForHO(string branchCode, string? engagementCode, int? engagementDetailsId)
        {
            var recordExitsForHo = _adatDBContext.EngagementAfSectionDetailsConfigs
                             .FirstOrDefault(e => e.EngagementCode == engagementCode && e.EngagementDetailsId == engagementDetailsId
                              && e.DocumentType == DocumentType.TBHO);

            if (recordExitsForHo != null)
            {
                if (int.TryParse(recordExitsForHo.SubSectionCode, out int subSectionCode))
                {
                    var newDocId = (subSectionCode + 1).ToString();
                    recordExitsForHo.DocumentCode = newDocId;
                    recordExitsForHo.RiskStep = branchCode;
                    recordExitsForHo.DocumentName = $"Trial Balance – {branchCode}.xlsx";
                    recordExitsForHo.InclusionFlg = true;
                    recordExitsForHo.PresenceInSpflg = false;

                    _adatDBContext.EngagementAfSectionDetailsConfigs.Update(recordExitsForHo);
                    _adatDBContext.SaveChanges();
                }

            }
            else
                throw new InvalidOperationException(Branch.HeadOfficeEntryRequired);

        }

        private void AssignDocTypeAndRiskStepForBranch(string branchCode, string engagementCode, int? engagementDetailsId)
        {
            // Check if a record exists for the branch
            var branchRecord = _adatDBContext.EngagementAfSectionDetailsConfigs.Where
                               (e => e.EngagementCode == engagementCode && e.EngagementDetailsId == engagementDetailsId
                                              && e.DocumentType == DocumentType.TBBR).ToList();

            if (branchRecord != null)
                // Assign or update document type and risk step for the branch 
                AssignOrUpdateDocTypeAndRiskStep(engagementCode, engagementDetailsId, branchRecord, branchCode, DocumentType.TBBR);
            else
                throw new InvalidOperationException(Branch.NoValidBranchRecordFound);
        }


        private void AssignDocTypeAndRiskStepForSubsidiary(string branchCode, string engagementCode, int? engagementDetailsId)
        {
            // Check if a record exists for the subsidiary
            var subRecord = _adatDBContext.EngagementAfSectionDetailsConfigs
                                  .Where(e => e.EngagementCode == engagementCode && e.EngagementDetailsId == engagementDetailsId
                                                   && e.DocumentType == DocumentType.TBSUB).ToList();


            if (subRecord != null)
                // Assign or update document type and risk step for the subsidary
                AssignOrUpdateDocTypeAndRiskStep(engagementCode, engagementDetailsId, subRecord, branchCode, DocumentType.TBSUB);

            else
                throw new InvalidOperationException(Branch.NoValidSubsidaryRecordFound);
        }

        private void AssignOrUpdateDocTypeAndRiskStep(string engagementCode, int? engagementDetailsId, List<EngagementAfSectionDetailsConfig> records, string branchCode, string docType)
        {
            if (records.Count == 1 && records.Any(e => string.IsNullOrEmpty(e.DocumentCode)))
            {
                // There is exactly one record in the list
                var record = records.First();

                UpdateExistingRecordForBranchOrSubsidary(record, branchCode);

            }
            else if (records.Count >= 1 && records.Any(e => !string.IsNullOrEmpty(e.DocumentCode)))
            {
                // There are multiple records in the list and at least one has a non-null DocumentCode
                var existingRecord = records.OrderByDescending(e => e.DocumentCode).FirstOrDefault(e => !string.IsNullOrEmpty(e.DocumentCode));

                if (existingRecord != null)
                    CreateNewRecordForEngAfSecDetailsConfig(existingRecord, engagementCode, engagementDetailsId, branchCode, docType, records);
                else
                    throw new InvalidOperationException(Branch.NoValidExistingRecordWithDocumentCode);
            }
            else
                throw new InvalidOperationException(Branch.NoValidSubRecordsToUpdateOrCreate);
        }

        private void UpdateExistingRecordForBranchOrSubsidary(EngagementAfSectionDetailsConfig record, string branchCode)
        {
            // Get the maximum sub_section_id and increment by 1 to get the new Doc_ID
            // Increment the existing SubSectionCode by 1
            if (int.TryParse(record.SubSectionCode, out int subSectionCode))
            {
                string newDocCode = (subSectionCode + 1).ToString();

                // Update the existing record with the new Doc_ID, DocumentName, and RiskStep
                record.DocumentCode = newDocCode;
                record.RiskStep = branchCode;
                record.DocumentName = $"Trial Balance – {branchCode}.xlsx";
                record.InclusionFlg = true;
                record.PresenceInSpflg = false;

                _adatDBContext.EngagementAfSectionDetailsConfigs.Update(record);
                _adatDBContext.SaveChanges();
            }
        }

        private void CreateNewRecordForEngAfSecDetailsConfig(EngagementAfSectionDetailsConfig existingRecord, string engagementCode, int? engagementDetailsId, string branchCode, string docType, List<EngagementAfSectionDetailsConfig> records)
        {
            // Get the maximum DocumentCode and increment by 1
            var maxDocCode = records.Max(e => e.DocumentCode);
            if (int.TryParse(maxDocCode, out int docCode))
            {
                var newDocCode = (docCode + 1).ToString();

                // Determine the document name based on the document type
                string documentName = GenerateDocumentName(existingRecord.DocumentName, docType, branchCode);

                // Create a new record with the specified details
                var newRecord = new EngagementAfSectionDetailsConfig
                {
                    EngagementCode = engagementCode,
                    EngagementDetailsId = engagementDetailsId,
                    DocumentType = docType,
                    DocumentCode = newDocCode,
                    DocumentName = documentName,
                    RiskStep = branchCode,
                    // Add remaining data based on last record
                    EngAfsectionConfigId = existingRecord.EngAfsectionConfigId,
                    AfsectionDetailId = existingRecord.AfsectionDetailId,
                    InclusionFlg = true,
                    PresenceInSpflg = false,
                    SubSectionCode = existingRecord.SubSectionCode,
                    SubSectionName = existingRecord.SubSectionName,
                    PrimaryChapterNo = existingRecord.PrimaryChapterNo,
                    SecondaryChapterNo = existingRecord.SecondaryChapterNo,
                    SectionCode = existingRecord.SectionCode,
                    PackId = existingRecord.PackId,
                    SubSectionUserRights = existingRecord.SubSectionUserRights,
                    DocumentUserRights = existingRecord.DocumentUserRights,
                    PhaseCode = existingRecord.PhaseCode,
                    PhaseName = existingRecord.PhaseName
                };

                _adatDBContext.EngagementAfSectionDetailsConfigs.Add(newRecord);
                _adatDBContext.SaveChanges();
            }
        }
        private void UpdateConsolidationDoc(string engagementCode, int? engagementDetailsId, string docType, string fileName)
        {
            // Check if a record exists for the specified document type
            var existingRecord = _adatDBContext.EngagementAfSectionDetailsConfigs
                               .FirstOrDefault(e => e.EngagementCode == engagementCode && e.EngagementDetailsId == engagementDetailsId
                                                && e.DocumentType == docType);

            // If record exists and its DocumentCode is null
            if (existingRecord != null && string.IsNullOrEmpty(existingRecord.DocumentCode))
            {
                if (int.TryParse(existingRecord.SubSectionCode, out int subSectionCode))
                {
                    // Get the maximum sub_section_id and increment by 1 to get the new Doc_ID
                    string newDocCode = (subSectionCode + 1).ToString();

                    // Update the existing record with the new Doc_ID, DocumentName
                    existingRecord.DocumentCode = newDocCode;
                    existingRecord.DocumentName = fileName;


                    _adatDBContext.EngagementAfSectionDetailsConfigs.Update(existingRecord);
                    _adatDBContext.SaveChanges();
                }

            }
            else
                throw new InvalidOperationException(Branch.RecordNotFoundOrDocumentCodeSet);
        }

        private void UpdateFlagsForDocumentType(string engagementCode, int? engagementDetailsId, string docType)
        {
            var record = _adatDBContext.EngagementAfSectionDetailsConfigs
                             .FirstOrDefault(e => e.EngagementCode == engagementCode && e.EngagementDetailsId == engagementDetailsId
                                              && e.DocumentType == docType);

            if (record != null)
            {
                record.InclusionFlg = true;
                record.PresenceInSpflg = false;

                _adatDBContext.EngagementAfSectionDetailsConfigs.Update(record);
                _adatDBContext.SaveChanges();
            }
            else
                throw new Exception($"{docType} record not found.");
        }

        private string GenerateDocumentName(string existingDocumentName, string docType, string branchCode)
        {
            if (docType == DocumentType.TBST || docType == DocumentType.TBPAP)
                // Use the existing document name for TBST and TBPAP
                return existingDocumentName;
            else
                // Default document name format
                return $"Trial Balance – {branchCode}.xlsx";
        }

        private void DeleteBranchEngAfSectionConfig(string engCode, int? engagementDetailsId, List<string> branchCodesToRemove)
        {
            // Filter the branches to remove only those where TB process is not done
            var branchesToRemove = branchCodesToRemove.Where(branchCode => !CheckIfTbSetupDone(engCode, branchCode)).ToList();

            // If all branches have TB process done, throw an exception
            if (!branchesToRemove.Any())
                throw new InvalidOperationException(Branch.TbProcessDone);
            //if any one branch is tb setup not done then only remove that branch not complet and inprogress - UI  

            foreach (var branchCode in branchesToRemove)
            {
                // Get the branch type for the current branch code
                var branchType = GetBranchType(branchCode);

                // Handle the branch based on its type
                switch (branchType)
                {
                    case Constants.Branch_Division:
                        HandleBranchDivision(engCode, engagementDetailsId, branchCode);
                        break;

                    case Constants.Subsidiary:
                        HandleSubsidiary(engCode, engagementDetailsId, branchCode);
                        break;

                    default:
                        throw new ArgumentException(Branch.InvalidBranchType);
                }
            }
        }

        private void HandleBranchDivision(string engCode, int? engagementDetailsId, string branchCode)
        {
            // Process document types for branch type "BranchDivision"
            var documentTypes = new List<string> { DocumentType.TBBR, DocumentType.TBPAP, DocumentType.TBST };

            foreach (var docType in documentTypes)
                UpdateOrDeleteEntriesForAfSectionDetailsConfig(engCode, engagementDetailsId, branchCode, docType);
        }

        private void HandleSubsidiary(string engCode, int? engagementDetailsId, string branchCode)
        {
            // Process document types for branch type "Subsidary"
            UpdateOrDeleteEntriesForAfSectionDetailsConfig(engCode, engagementDetailsId, branchCode, DocumentType.TBSUB);
        }

        private void UpdateOrDeleteEntriesForAfSectionDetailsConfig(string engCode, int? engagementDetailsId, string branchCode, string docType)
        {
            // Retrieve entries from the database matching the specified criteria
            var entries = _adatDBContext.EngagementAfSectionDetailsConfigs.Where(a => a.EngagementCode == engCode
                          && a.EngagementDetailsId == engagementDetailsId
                          && a.DocumentType == docType).ToList();

            // If there is only one entry, update certain fileds
            if (entries.Count == 1)
            {
                var entry = entries.First();
                entry.RiskStep = GetRiskStepName(docType);
                UpdateDocumentCodeAndName(entry, docType);
                entry.InclusionFlg = false;
                _adatDBContext.EngagementAfSectionDetailsConfigs.Update(entry);
                _adatDBContext.SaveChanges();
                // Additional updates based on document type

                if (entry.DocumentType == DocumentType.TBBR && entry.RiskStep == SaConficDetailsRiskStep.BR)
                {
                    UpdateConsolidationsRecord(engCode, engagementDetailsId, DocumentType.TBSACONS);
                    UpdateCapRecord(engCode, engagementDetailsId, DocumentType.TBSACAP);
                }
                else if (entry.DocumentType == DocumentType.TBSUB && entry.RiskStep == SaConficDetailsRiskStep.SUB)
                {
                    UpdateConsolidationsRecord(engCode, engagementDetailsId, DocumentType.TBCFS);
                    UpdateCapRecord(engCode, engagementDetailsId, DocumentType.TBCFSCAP);
                }
            }

            // If there are multiple entries, delete the entry with the matching RiskStep (branchCode)
            else if (entries.Count > 1)
            {

                var entriesToDelete = entries.Where(e => e.RiskStep == branchCode).ToList();

                if (entriesToDelete.Any())
                {
                    _adatDBContext.EngagementAfSectionDetailsConfigs.RemoveRange(entriesToDelete);

                    _adatDBContext.SaveChanges();
                }
            }
            else
                throw new InvalidOperationException(Branch.NoSectionDetailsFound);

        }

        private object GetBranchType(string branchCode)
        {
            // Retrieve the branch type based on the branch code
            return _adatDBContext.EngagementBranchDetails
                .Where(b => b.BranchCode == branchCode)
                .Select(b => b.BranchType)
                .FirstOrDefault();
        }

        private string GetRiskStepName(string docType)
        {
            switch (docType)
            {
                case DocumentType.TBBR:
                    return SaConficDetailsRiskStep.BR;
                case DocumentType.TBSUB:
                    return SaConficDetailsRiskStep.SUB;
                case DocumentType.TBPAP:
                    return SaConficDetailsRiskStep.PAP;
                case DocumentType.TBST:
                    return SaConficDetailsRiskStep.ST;
                case DocumentType.TBSACONS:
                    return SaConficDetailsRiskStep.SACONS;
                case DocumentType.TBCFS:
                    return SaConficDetailsRiskStep.CFS;
                default:
                    return null;
            }
        }

        private void UpdateDocumentCodeAndName(EngagementAfSectionDetailsConfig entry, string docType)
        {
            if (docType != DocumentType.TBPAP && docType != DocumentType.TBST)
            {
                // Set DocumentCode and DocumentName to null for document types other than TBPAP and TBST
                entry.DocumentCode = null;
                entry.DocumentName = null;
            }
            // If docType is TBPAP or TBST, their existing values should be retained,
            // so we don't need an explicit else block here.
        }

        private void UpdateCapRecord(string engCode, int? engagementDetailsId, string docType)
        {
            // Retrieve and update TBSACAP or TBCFSCAP
            var capDetails = _adatDBContext.EngagementAfSectionDetailsConfigs
                           .FirstOrDefault(e => e.EngagementCode == engCode && e.EngagementDetailsId == engagementDetailsId && e.DocumentType == docType);
            if (capDetails != null)
            {

                capDetails.InclusionFlg = false;
                _adatDBContext.EngagementAfSectionDetailsConfigs.Update(capDetails);
                _adatDBContext.SaveChanges();
            }
        }

        private void UpdateConsolidationsRecord(string engCode, int? engagementDetailsId, string docType)
        {
            // Retrieve and update TBSACONS or TBCFS
            var consDetails = _adatDBContext.EngagementAfSectionDetailsConfigs
                            .FirstOrDefault(e => e.EngagementCode == engCode && e.EngagementDetailsId == engagementDetailsId && e.DocumentType == docType);

            if (consDetails != null)
            {
                consDetails.DocumentCode = null;
                consDetails.DocumentName = null;
                consDetails.InclusionFlg = false;
                _adatDBContext.EngagementAfSectionDetailsConfigs.Update(consDetails);
                _adatDBContext.SaveChanges();
            }
        }
        private bool CheckIfTbSetupDone(string engCode, string branchCode)
        {
            return _adatDBContext.EngagementBranchDetails.Any(t => t.EngagementCode == engCode && t.BranchCode == branchCode && t.IsTbsetUp == Constants.TBCompleted);
        }
        private string? ApprovalLevel2MailBody(string engagementCode, int engagementDetailId, EngagementTeamsDetailDtos engagementTeamsDetailDtos, List<EngagementAFSectionConfigDto> engagementAFSectionConfigDto)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                string headerPart = @"<!DOCTYPE html>

<html>

<body>

<p>The Engagement Details with <ENG_CODE> has been modified</p>

<p>Please check the updates made on Team or Audit File Index Sections below,</p>

";
                headerPart.Replace("<ENG_CODE>", engagementCode);
                sb.Append(headerPart);
                var userPrivileges = _adatDBContext.UserPrivileges.ToList();
                var activeUsers = engagementTeamsDetailDtos.engagementTeamsDetailDtos.Where(x => x.Status == EngagementTeamUsersStatus.Active).ToList();
                var inActiveUsers = engagementTeamsDetailDtos.engagementTeamsDetailDtos.Where(x => x.Status == EngagementTeamUsersStatus.InActive).ToList();

                sb.Append("<h4>Teams Details:</h4>");
                sb.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'>");
                sb.Append("<tr>");
                sb.Append("<th>User Name</th>");
                sb.Append("<th>User Mail</th>");
                sb.Append("<th>Status</th>");
                sb.Append("</tr>");

                foreach (var item in activeUsers)
                {
                    sb.Append("<tr>");
                    sb.Append($"<td>{Convert.ToString(item.UserName)}</td>");
                    sb.Append($"<td>{Convert.ToString(item.UserMailId)}</td>");
                    sb.Append("<td>Added </td>");
                    sb.Append("</tr>");
                }

                if (inActiveUsers != null && inActiveUsers.Any())
                {
                    foreach (var item in inActiveUsers)
                    {
                        sb.Append("<tr>");
                        sb.Append($"<td>{Convert.ToString(item.UserName)}</td>");
                        sb.Append($"<td>{Convert.ToString(item.UserMailId)}</td>");
                        sb.Append("<td>Added </td>");
                        sb.Append("</tr>");
                    }
                }
                sb.Append("</table>");

                if (engagementAFSectionConfigDto != null && engagementAFSectionConfigDto.Any())
                {
                    var engDetail = _adatDBContext.EngagementDetails.Where(x => x.Id == engagementDetailId).FirstOrDefault();

                    sb.Append("<h4>Audit File Index Details:</h4>");
                    sb.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'>");
                    sb.Append("<tr>");
                    sb.Append("<th>Section Code</th>");
                    sb.Append("<th>Section Name</th>");
                    sb.Append("</tr>");

                    foreach (var item in engagementAFSectionConfigDto)
                    {
                        sb.Append("<tr>");
                        sb.Append($"<td>{Convert.ToString(item.SectionCode)}</td>");
                        sb.Append($"<td>{Convert.ToString(item.SectionName)}</td>");
                        sb.Append("</tr>");
                    }
                    sb.Append("</table>");
                    sb.Append("<p>Regards</p>");

                    var userName = userPrivileges.FirstOrDefault(y => y.UserId == engDetail.CreatedUserId)?.UserName;
                    sb.Append($"<p>{userName}</p>");
                }

                sb.Append("</body>");
                sb.Append("</html>");
                return Convert.ToString(sb);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }

        private string? GenerateEngagementMailBody(EngagementDetailsDto engagementDetailsDto, EngBranchDetailDtos engagementBranchDetailDto, EngagementTeamsDetailDtos engagementTeamsDetailDtos, List<EngagementAFSectionConfigDto> engagementAFSectionConfigDto)
        {
            try
            {
                StringBuilder sb = new StringBuilder();

                var userPrivileges = _adatDBContext.UserPrivileges.ToList();
                var engagementDesignation = _adatDBContext.MasterEngagementRoles.ToList();
                var index = 1;

                sb.AppendLine(@"<!DOCTYPE html><html><body>");
                sb.AppendLine("<p>Dear Team,</p>");
                sb.AppendLine("<p>Please note that the Engagement Details to be updated for Branch, Team, and Audit File Index sections below,</p>");

                #region Branch Details
                sb.AppendLine("<h4>Branch and Subsidiary Detail Changes:</h4>");
                if (engagementBranchDetailDto != null && engagementBranchDetailDto.engagementBranchDetailDtos != null)
                {
                    sb.AppendLine("<table border='1' cellpadding='0' cellspacing='0' width='100%'>");
                    sb.AppendLine("<tr>");
                    sb.AppendLine("<th>S. No.</th>");
                    sb.AppendLine("<th>Type</th>");
                    sb.AppendLine("<th>Code</th>");
                    sb.AppendLine("<th>Name</th>");
                    sb.AppendLine("<th>Change (Added/Removed)</th>");
                    sb.AppendLine("</tr>");

                    foreach (var item in engagementBranchDetailDto.engagementBranchDetailDtos)
                    {
                        sb.AppendLine("<tr>");
                        sb.AppendLine($"<td>{index}</td>");
                        sb.AppendLine($"<td>{Convert.ToString(item.BranchType)}</td>");
                        sb.AppendLine($"<td>{Convert.ToString(item.BranchCode)}</td>");
                        sb.AppendLine($"<td>{Convert.ToString(item.BranchId)}</td>");
                        sb.AppendLine("<td>Added </td>");
                        sb.AppendLine("</tr>");
                        index++;
                    }
                    sb.AppendLine("</table>");
                }
                else
                {
                    sb.AppendLine("<p>NONE</p>");
                }
                #endregion Branch Details

                index = 1;

                #region Team Details
                sb.AppendLine("<h4>Engagement Team Changes:</h4>");
                if (engagementTeamsDetailDtos != null && engagementTeamsDetailDtos.engagementTeamsDetailDtos != null)
                {
                    sb.AppendLine("<table border='1' cellpadding='0' cellspacing='0' width='100%'>");
                    sb.AppendLine("<tr>");
                    sb.AppendLine("<th>S. No.</th>");
                    sb.AppendLine("<th>User Name</th>");
                    sb.AppendLine("<th>User Mail</th>");
                    sb.AppendLine("<th>Engagement Role</th>");
                    sb.AppendLine("<th>Change (Added/Removed)</th>");
                    sb.AppendLine("</tr>");

                    foreach (var item in engagementTeamsDetailDtos.engagementTeamsDetailDtos)
                    {
                        var engagementRole = engagementDesignation.FirstOrDefault(x => x.Id == item.EngagementDesignationId).RoleName;
                        var userStatus = item.Status == EngagementTeamUsersStatus.Active ? "Added" : "Removed";

                        sb.AppendLine("<tr>");
                        sb.AppendLine($"<td>{index}</td>");
                        sb.AppendLine($"<td>{userPrivileges.FirstOrDefault(y => y.UserId == item.UserMailId)?.UserName}</td>");
                        sb.AppendLine($"<td>{Convert.ToString(item.UserMailId)}</td>");
                        sb.AppendLine($"<td>{Convert.ToString(engagementRole)}</td>");
                        sb.AppendLine($"<td>{userStatus}</td>");
                        sb.AppendLine("</tr>");
                        index++;
                    }
                    sb.AppendLine("</table>");
                }
                else
                {
                    sb.AppendLine("<p>NONE</p>");
                }
                #endregion Team Details

                index = 1;

                #region AF Index Details
                sb.AppendLine("<h4>Audit File Index Details:</h4>");
                if (engagementAFSectionConfigDto != null && engagementAFSectionConfigDto.Any())
                {
                    sb.AppendLine("<table border='1' cellpadding='0' cellspacing='0' width='100%'>");
                    sb.AppendLine("<tr>");
                    sb.AppendLine("<th rowspan='2'>S. No.</th>");
                    sb.AppendLine("<th rowspan='2'>Section Code</th>");
                    sb.AppendLine("<th rowspan='2'>Section Name</th>");
                    sb.AppendLine("<th rowspan='2'>Change Type (Inscope/Out of Scope/Other)</th>");
                    sb.AppendLine("<th colspan='3'>Current Team Allocation [in case of Work Allocation Changes]</th>");
                    sb.AppendLine("</tr>");
                    sb.AppendLine("<tr>");
                    sb.AppendLine("<th>Preparers</th>");
                    sb.AppendLine("<th>Reviewers</th>");
                    sb.AppendLine("<th>EQCR</th>");
                    sb.AppendLine("</tr>");

                    foreach (var item in engagementAFSectionConfigDto)
                    {
                        var preparerList = item.SectionAllocationDtos?.engagementSectionAllocationList.Where(x => x.engagementRoleId == 1).Select(o => o.userName).ToList();
                        var reviewerList = item.SectionAllocationDtos?.engagementSectionAllocationList.Where(x => x.engagementRoleId == 2 || x.engagementRoleId == 3 || x.engagementRoleId == 4 || x.engagementRoleId == 5)
                            .Select(o => o.userName).ToList();
                        var eqcrList = item.SectionAllocationDtos?.engagementSectionAllocationList
                            .Where(x => x.engagementRoleId == 7 || x.engagementRoleId == 8).Select(o => o.userName).ToList();

                        string preparer = preparerList != null && preparerList.Any() ? string.Join(", ", preparerList) : "-";
                        string reviewer = reviewerList != null && reviewerList.Any() ? string.Join(", ", reviewerList) : "-";
                        string eqcr = eqcrList != null && eqcrList.Any() ? string.Join(", ", eqcrList) : "-";
                        string changeType = item.InscopeFlg == true ? "Inscope" : "Out Of Scope";

                        sb.AppendLine("<tr>");
                        sb.AppendLine($"<td>{index}</td>");
                        sb.AppendLine($"<td>{Convert.ToString(item.SectionCode)}</td>");
                        sb.AppendLine($"<td>{Convert.ToString(item.SectionName)}</td>");
                        sb.AppendLine($"<td>{changeType}</td>");
                        sb.AppendLine($"<td>{preparer}</td>");
                        sb.AppendLine($"<td>{reviewer}</td>");
                        sb.AppendLine($"<td>{eqcr}</td>");
                        sb.AppendLine("</tr>");
                        index++;
                    }
                    sb.AppendLine("</table>");
                }
                else
                {
                    sb.AppendLine("<p>NONE</p>");
                }

                #endregion AF Index Details

                sb.AppendLine("<p>You will be notified once the Engagement Update is completed.</p>");
                sb.AppendLine("<p>Regards,</p>");
                var userName = userPrivileges.FirstOrDefault(y => y.UserId == engagementDetailsDto.CreatedUserId)?.UserName;
                sb.AppendLine($"<p>{userName}</p>");

                sb.AppendLine("</body></html>");


                return Convert.ToString(sb);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }

        public APIResponseDTO<string> GetPackIdByEngDetailsId(int engDetailsId)
        {
            var apiresponse = new APIResponseDTO<string>();
            string response = "";
            try
            {
                var engagement = _adatDBContext.EngagementDetails.Where(p => p.Id == engDetailsId).FirstOrDefault();

                if (engagement != null)
                {
                    var BasePack = _adatDBContext.MasterAfBasePacks.Where(p => p.Id == engagement.AuditFileBasePackId).FirstOrDefault();

                    if (BasePack != null)
                        response = BasePack.BasePackCode;
                }

                apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.SuccessCode, null, null);
                apiresponse.Result = response;
            }

            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return apiresponse;
        }

        public APIResponseDTO<List<UserPrivilege>> GetApproversForEngagement(int firmDetailsId)
        {
            var response = new APIResponseDTO<List<UserPrivilege>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = _adatDBContext.UserPrivileges.Where(p => p.RequestId == firmDetailsId && p.PrivilegeId == AdminIdConstants.FirmAdminId || p.PrivilegeId == AdminIdConstants.ClientEngagementAdmin).ToList();
            }

            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        public List<EngagementDetail> GetEngagementDetailsByClientId(int clientId)
        {
            var response = new List<EngagementDetail>();
            try
            {
                response = _adatDBContext.EngagementDetails.Where(p => p.AuditFirmClientDetailsId == clientId).ToList();
                return response;

            }

            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        private void UpdateEngSection(EngagementAFSectionConfigDto engSecConfig, EngagementRiskConfiguration engagementRiskConfiguration)
        {
            try
            {
                var consumingSectionList = _adatDBContext.MasterAfConSectionExclusionConfigs.Where(p => p.SectionCode == engSecConfig.SectionCode && p.PackId == engSecConfig.PackId).ToList();
                var engSubSection = _adatDBContext.EngagementAfSectionDetailsConfigs.Where(x => x.Id == engSecConfig.Id).FirstOrDefault();

                if (engSecConfig.InscopeFlg == false)
                    engSubSection.InclusionFlg = false;
                else
                {
                    if (consumingSectionList != null && consumingSectionList.Count > 0)
                    {
                        foreach (var consumingSubSection in consumingSectionList)
                        {
                            if ((engSubSection.PackId == consumingSubSection.PackId && engSubSection.SectionCode == consumingSubSection.SectionCode) && ((engSubSection.SubSectionCode != null && engSubSection.SubSectionCode == consumingSubSection.SubSectionCode) || (engSubSection.DocumentCode != null && engSubSection.DocumentCode == consumingSubSection.DocCode)))
                            {
                                engSubSection.InclusionFlg = isIncluded(consumingSubSection.ExclusionRuleId, engSecConfig.EngagementDetailsId);
                                if (engSubSection.InclusionFlg == true && engagementRiskConfiguration != null && engSubSection.RiskStep != null && engSecConfig.SectionCategory == Constants.part1)
                                {
                                    engSubSection.InclusionFlg = CheckInclusionByRiskApplicability(engSubSection.RiskStep, engagementRiskConfiguration);
                                }
                                break;
                            }
                            else if (engagementRiskConfiguration != null && engSubSection.RiskStep != null && engSecConfig.SectionCategory == Constants.part1)
                            {
                                engSubSection.InclusionFlg = CheckInclusionByRiskApplicability(engSubSection.RiskStep, engagementRiskConfiguration);
                            }
                            else
                                engSubSection.InclusionFlg = true;
                        }
                    }
                    else if (engagementRiskConfiguration != null && engSubSection.RiskStep != null && engSecConfig.SectionCategory == Constants.part1)
                    {
                        engSubSection.InclusionFlg = CheckInclusionByRiskApplicability(engSubSection.RiskStep, engagementRiskConfiguration);
                    }
                    else
                        engSubSection.InclusionFlg = true;
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        private async Task<EngagementRiskConfiguration> CheckRiskConfigurationsToUpdate(EngagementAfSectionConfig engSecConfig)
        {
            try
            {
                EngagementRiskConfiguration engagementRiskConfigurations = new EngagementRiskConfiguration();
                var engagemnetDetails = _adatDBContext.EngagementDetails.Where(x => x.Id == engSecConfig.EngagementDetailsId).FirstOrDefault();

                if (engSecConfig.InscopeFlg == true)
                {
                    List<EngagementAfSectionConfig> engSubsections = new List<EngagementAfSectionConfig>
                    {
                        engSecConfig
                    };
                    var riskConfigList = await RiskConfigurationUpdates(engagemnetDetails, engSubsections);
                    engagementRiskConfigurations = riskConfigList.FirstOrDefault(); //RECHECK - In this scenario only onlt entry will be there
                }
                return engagementRiskConfigurations;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        private async Task<List<EngagementRiskConfiguration>> RiskConfigurationUpdates(EngagementDetail engagemnetDetails, List<EngagementAfSectionConfig> engSubsections)
        {
            try
            {
                List<EngagementRiskConfiguration> engagementRiskConfigurations = new List<EngagementRiskConfiguration>();

                if (engSubsections != null && engSubsections.Count > 0)
                {
                    foreach (var item in engSubsections)
                    {
                        if (item.SectionCategory == Constants.part1 && item.SectionType.ToLower() != Constants.Document.ToLower()
                            && (!item.ItCtrlsApplicableFlg.HasValue || !item.ItCtrlsApplicableFlg.Value))
                        {
                            if (item.ControlRelianceFlg.HasValue && item.ControlRelianceFlg.Value)
                            {
                                if (engagemnetDetails.EntityClassification == Constants.PIE || engagemnetDetails.EntityClassification == Constants.nonPIENormal)
                                    engagementRiskConfigurations.Add(AddUpdateRiskConfiguration(engCode: engagemnetDetails.EngagementCode,
                                        packId: engagemnetDetails.AuditFileBasePackId.Value, sectionNo: item.SectionCode,
                                        Uab: true, up: true, uc: true, apaST: true, Di: true, oet: true, st: true, apaOE: true,
                                        uitlUaeapplicability: false, uitlKfaapplicability: false, uitlRaitapplicability: false));

                                else if (engagemnetDetails.EntityClassification == Constants.nonPIESmall || engagemnetDetails.EntityClassification == Constants.NonPIESMedium)
                                    engagementRiskConfigurations.Add(AddUpdateRiskConfiguration(engCode: engagemnetDetails.EngagementCode,
                                        packId: engagemnetDetails.AuditFileBasePackId.Value, sectionNo: item.SectionCode,
                                        Uab: true, up: true, uc: true, apaST: true, Di: true, oet: true, st: true, apaOE: true,
                                        uitlUaeapplicability: false, uitlKfaapplicability: false, uitlRaitapplicability: false));

                            }
                            else if ((item.MaterialSignificanceFlg.HasValue && item.MaterialSignificanceFlg.Value) || (item.QualitativeSignificanceFlg.HasValue && item.QualitativeSignificanceFlg.Value))
                            {
                                if (engagemnetDetails.EntityClassification == Constants.PIE || engagemnetDetails.EntityClassification == Constants.nonPIENormal)
                                    engagementRiskConfigurations.Add(AddUpdateRiskConfiguration(engCode: engagemnetDetails.EngagementCode,
                                        packId: engagemnetDetails.AuditFileBasePackId.Value, sectionNo: item.SectionCode,
                                        Uab: true, up: true, uc: true, apaST: true, Di: true, oet: false, st: true, apaOE: false,
                                        uitlUaeapplicability: false, uitlKfaapplicability: false, uitlRaitapplicability: false));

                                else if (engagemnetDetails.EntityClassification == Constants.nonPIESmall || engagemnetDetails.EntityClassification == Constants.NonPIESMedium)
                                    engagementRiskConfigurations.Add(AddUpdateRiskConfiguration(engCode: engagemnetDetails.EngagementCode,
                                        packId: engagemnetDetails.AuditFileBasePackId.Value, sectionNo: item.SectionCode,
                                        Uab: true, up: true, uc: true, apaST: true, Di: true, oet: false, st: true, apaOE: false,
                                        uitlUaeapplicability: false, uitlKfaapplicability: false, uitlRaitapplicability: false));

                            }
                        }
                        else if (item.SectionCategory == Constants.part1 && item.ItCtrlsApplicableFlg.HasValue && item.ItCtrlsApplicableFlg.Value)
                        {
                            if (item.ControlRelianceFlg.HasValue && item.ControlRelianceFlg.Value)
                                engagementRiskConfigurations.Add(AddUpdateRiskConfiguration(engCode: engagemnetDetails.EngagementCode,
                                    packId: engagemnetDetails.AuditFileBasePackId.Value, sectionNo: item.SectionCode,
                                    Uab: true, up: true, uc: true, apaST: true, Di: true, oet: true, st: true, apaOE: true,
                                    uitlUaeapplicability: true, uitlKfaapplicability: true, uitlRaitapplicability: false));

                            else
                                engagementRiskConfigurations.Add(AddUpdateRiskConfiguration(engCode: engagemnetDetails.EngagementCode,
                                    packId: engagemnetDetails.AuditFileBasePackId.Value, sectionNo: item.SectionCode,
                                    Uab: false, up: false, uc: false, apaST: false, Di: false, oet: false, st: false, apaOE: false,
                                    uitlUaeapplicability: true, uitlKfaapplicability: true, uitlRaitapplicability: false));
                        }
                    }
                }
                return engagementRiskConfigurations;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }


        private async Task<bool> UpdateRiskConfigurationOnSubmit(EngagementDetail engDetail, List<EngagementAfSectionConfig> toBeIncluded, List<EngagementAfSectionConfig> toBeExcluded)
        {
            var existingRiskConfigList = _adatDBContext.EngagementRiskConfigurations.Where(x => x.EngagementCode == engDetail.EngagementCode).ToList();
            var existingRiskConfig = existingRiskConfigList.Select(x => x.SectionNo).ToList();
            var toAddSections = new List<EngagementAfSectionConfig>();
            var toRemoveRiskConfig = new List<EngagementRiskConfiguration>();

            foreach (var itemToInclude in toBeIncluded)
            {
                var inlusion = existingRiskConfigList.Where(x => x.SectionNo == itemToInclude.SectionCode).FirstOrDefault();
                toAddSections.Add(itemToInclude);
                //If its there are not is handled in AddUpdateRiskConfiguration
                //if(existingRiskConfig.Contains(itemToInclude.SectionCode))
                // {
                //     //To be handled
                // }
                // else
                // {
                //     //AddUpdateRiskConfiguration(engCode,)
                // }
            }
            foreach (var itemToExclude in toBeExcluded)
            {
                if (existingRiskConfig.Contains(itemToExclude.SectionCode))
                {
                    var exclusion = existingRiskConfigList.Where(x => x.SectionNo == itemToExclude.SectionCode).FirstOrDefault();
                    toRemoveRiskConfig.Add(exclusion);
                    //RECHECK -Check what to do with existing risk details
                    //To be handled
                }
                else
                {
                    //Need not do any action in Risk
                }
            }

            if (toRemoveRiskConfig.Any())
            {
                _adatDBContext.EngagementRiskConfigurations.RemoveRange(toRemoveRiskConfig); //To DO - Check what to do with existing risk details
                _adatDBContext.SaveChanges();
            }

            if (toAddSections.Any())
            {
                await RiskConfigurationUpdates(engDetail, toAddSections);
            }
            return true;
        }

        private EngagementRiskConfiguration AddUpdateRiskConfiguration(string engCode, int packId, string sectionNo, dynamic Uab, bool up, bool uc, bool apaST, bool Di, bool oet, bool st, bool apaOE, dynamic uitlUaeapplicability, dynamic uitlKfaapplicability, dynamic uitlRaitapplicability)

        {
            try
            {
                EngagementRiskConfiguration engagementRiskConfiguration = new EngagementRiskConfiguration();
                var existingEngagementRiskConfig = new EngagementRiskConfiguration();
                existingEngagementRiskConfig = _adatDBContext.EngagementRiskConfigurations.Where(x => x.EngagementCode == engCode && x.PackId == packId && x.SectionNo == sectionNo).FirstOrDefault();

                if (existingEngagementRiskConfig != null)
                {
                    engagementRiskConfiguration = existingEngagementRiskConfig;
                }
                engagementRiskConfiguration.Uabapplicability = Uab;
                engagementRiskConfiguration.Upapplicability = up;
                engagementRiskConfiguration.Ucapplicability = uc;
                engagementRiskConfiguration.Apastapplicability = apaST;
                engagementRiskConfiguration.Diapplicability = Di;
                engagementRiskConfiguration.Oetapplicability = oet;
                engagementRiskConfiguration.Stapplicability = st;
                engagementRiskConfiguration.Rapapplicability = true;
                engagementRiskConfiguration.Apaoeapplicability = apaOE;
                engagementRiskConfiguration.UitlUaeapplicability = uitlUaeapplicability;
                engagementRiskConfiguration.UitlKfaapplicability = uitlKfaapplicability;
                engagementRiskConfiguration.UitlRaitapplicability = uitlRaitapplicability;

                if (existingEngagementRiskConfig == null)
                {
                    engagementRiskConfiguration.EngagementCode = engCode;
                    engagementRiskConfiguration.PackId = packId;
                    engagementRiskConfiguration.SectionNo = sectionNo;
                    _adatDBContext.EngagementRiskConfigurations.Add(engagementRiskConfiguration);
                }
                else
                {
                    _adatDBContext.EngagementRiskConfigurations.Update(engagementRiskConfiguration);
                }
                _adatDBContext.SaveChanges();
                return engagementRiskConfiguration;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }

        public string TrackEngagementActivity()
        {
            try
            {
                var response = EngSpActivityInprogressState();
                return response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public string TrackSpEngagementActivity()
        {
            try
            {
                var response = EngSpActivityClosedState();
                return response == "List Updated" ? EngSpActivityInprogressState() : "";
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        public string ChangeInPresenceValue(EngAFSectionDto engAFSectionDto)
        {
            try
            {
                if (engAFSectionDto.engagementSections != null && engAFSectionDto.engagementSections.Count > 0)
                {
                    List<int> subSectionIds = engAFSectionDto.engagementSections.SelectMany(h => h.SubSections.Select(x => x.Id)).ToList();
                    var updateEngSUbSections = _adatDBContext.EngagementAfSectionDetailsConfigs.Where(x => subSectionIds.Contains(x.Id)).ToList();

                    foreach (var section in engAFSectionDto.engagementSections)
                    {
                        if (section.SubSections != null && section.SubSections.Count > 0)
                        {
                            foreach (var subsection in section.SubSections)
                            {
                                var updateEngSUbSection = updateEngSUbSections.Where(x => x.Id == subsection.Id).FirstOrDefault();
                                updateEngSUbSection.PresenceInSpflg = subsection.PresenceInSpflg;
                                _adatDBContext.EngagementAfSectionDetailsConfigs.Update(updateEngSUbSection);
                                _adatDBContext.SaveChanges();
                            }
                        }
                    }
                    return "Success";
                }
                else
                {
                    return "Failed";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        public void RunWebhookAPI()
        {
            try
            {
                EngagementSpActivitySiteInfo siteInfo = new EngagementSpActivitySiteInfo();
                var spActivityInfo = _adatDBContext.EngagementSpActivities.Where(x => x.Status == Constants.InProgress).FirstOrDefault();
                if (spActivityInfo != null)
                {
                    siteInfo = AutoMapping.Mapper.Map<EngagementSpActivitySiteInfo>(_adatDBContext.EngagementSpActivities.Where(x => x.Status == Constants.InProgress).FirstOrDefault());
                    sharePointHelper.CreatePowerShellSiteURL(JsonConvert.SerializeObject(siteInfo));
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        private string EngSpActivityClosedState()
        {
            try
            {
                var updateEngSpActivityRow = _adatDBContext.EngagementSpActivities.FirstOrDefault(x => x.Status.ToLower() == Constants.InProgress.ToLower());

                if (updateEngSpActivityRow != null)
                {
                    updateEngSpActivityRow.Status = Constants.Close;
                    _adatDBContext.EngagementSpActivities.Update(updateEngSpActivityRow);
                    _adatDBContext.SaveChanges();
                    var updateEngagementActivity = _adatDBContext.EngagementActivities.FirstOrDefault(x => x.Id == updateEngSpActivityRow.EngagementActivityId);

                    if (updateEngagementActivity != null)
                        updateEngagementActivity.Status = Constants.Close;

                    _adatDBContext.EngagementActivities.Update(updateEngagementActivity);
                    _adatDBContext.SaveChanges();

                    if (updateEngSpActivityRow.EngagementActivityType == Constants.Creation)
                    {
                        //Move data from engagement risk configutaion into risk account balance
                        var riskConfigList = _adatDBContext.EngagementRiskConfigurations.Where(x => x.EngagementCode == updateEngSpActivityRow.EngagementCode).ToList(); //Section No to be removed

                        if (riskConfigList != null && riskConfigList.Count > 0)
                        {
                            var engDetails = _adatDBContext.EngagementDetails.FirstOrDefault(x => x.EngagementCode == updateEngSpActivityRow.EngagementCode);
                            var engAfSectionConfigDetail = _adatDBContext.EngagementAfSectionConfigs.Where(k => k.EngagementDetailsId == engDetails.Id && k.PackId == engDetails.AuditFileBasePackId).ToList();
                            var accStd = _adatDBContext.MasterApplicableAccountingStandards.FirstOrDefault(x => x.Id == engDetails.ApplicableAccountingStandardsId.Value);
                            var audStd = _adatDBContext.MasterApplicableAuditingStandards.FirstOrDefault(x => x.Id == engDetails.ApplicableAuditingStandardsId);
                            var majInd = _adatDBContext.MasterBasePackRuleSets.FirstOrDefault(x => x.BasePackId == engDetails.AuditFileBasePackId && x.AccStdId == accStd.Id && x.AudStdId == audStd.Id)?.MajorIndustryId;
                            var majIndName = _adatDBContext.MasterMajorIndustries.FirstOrDefault(x => x.Id == majInd)?.Acronym;
                            var legStatus = _adatDBContext.MasterLegalStatuses.FirstOrDefault(x => x.Id == engDetails.LegalStatusId.Value);
                            var legCate = _adatDBContext.MasterLegalCompanyCategories.FirstOrDefault(x => x.Id == legStatus.LegalStatusCategory)?.FullForm;
                            List<EngagementUabUp> engagementUabUps = new List<EngagementUabUp>();
                            List<EngagementRisk> engagementRisks = new List<EngagementRisk>();
                            var questions = _adatDBContext.MasterQuestions.ToList();
                            var processes = _adatDBContext.MasterProcesses.ToList();
                            var masterMappingQuestions = _adatDBContext.MasterMappingQuestions.ToList();
                            var masterMappingRisks = _adatDBContext.MasterMappingRisks.ToList();
                            var masterRiskItems = _adatDBContext.MasterRisks.ToList();
                            var masterMappingControls = _adatDBContext.MasterMappingControls.ToList();
                            var masterMappingItemAssertions = _adatDBContext.MasterMappingItemAssertions.ToList();
                            var EngagementRiskStatusList = new List<EngagementRiskStatus>();

                            foreach (var riskConfigItem in riskConfigList)
                            {
                                List<EngagementRiskStatus> engagementRiskStatuses = new List<EngagementRiskStatus>();

                                var sectionDetail = engAfSectionConfigDetail.FirstOrDefault(x => x.SectionCode == riskConfigItem.SectionNo);

                                if (riskConfigItem.Uabapplicability.HasValue && riskConfigItem.Uabapplicability.Value)
                                {
                                    bool isRiskItemExists = validateEngRiskProcessStatus(riskConfigItem, Constants.UAB);

                                    if (!isRiskItemExists)
                                    {
                                        EngagementRiskStatus engagementRiskStatus = new EngagementRiskStatus();
                                        engagementRiskStatus = getEngagementRiskStatus(riskConfigItem, Constants.UAB);
                                        engagementRiskStatus.ItemName = sectionDetail.SectionName;
                                        engagementRiskStatuses.Add(engagementRiskStatus);
                                    }
                                }

                                if (riskConfigItem.Upapplicability.HasValue && riskConfigItem.Uabapplicability.Value)
                                {
                                    bool isRiskItemExists = validateEngRiskProcessStatus(riskConfigItem, Constants.UP);

                                    if (!isRiskItemExists)
                                    {
                                        EngagementRiskStatus engagementRiskStatus = new EngagementRiskStatus();
                                        engagementRiskStatus = getEngagementRiskStatus(riskConfigItem, Constants.UP);
                                        engagementRiskStatus.ItemName = sectionDetail.SectionName;
                                        engagementRiskStatuses.Add(engagementRiskStatus);
                                    }
                                }

                                if (riskConfigItem.Ucapplicability.HasValue && riskConfigItem.Uabapplicability.Value)
                                {
                                    bool isRiskItemExists = validateEngRiskProcessStatus(riskConfigItem, Constants.UC);

                                    if (!isRiskItemExists)
                                    {
                                        EngagementRiskStatus engagementRiskStatus = new EngagementRiskStatus();
                                        engagementRiskStatus = getEngagementRiskStatus(riskConfigItem, Constants.UC);
                                        engagementRiskStatus.ItemName = sectionDetail.SectionName;
                                        engagementRiskStatuses.Add(engagementRiskStatus);
                                    }
                                }

                                if (riskConfigItem.Apastapplicability.HasValue && riskConfigItem.Uabapplicability.Value)
                                {
                                    bool isRiskItemExists = validateEngRiskProcessStatus(riskConfigItem, Constants.APAST);

                                    if (!isRiskItemExists)
                                    {
                                        EngagementRiskStatus engagementRiskStatus = new EngagementRiskStatus();
                                        engagementRiskStatus = getEngagementRiskStatus(riskConfigItem, Constants.APAST);
                                        engagementRiskStatus.ItemName = sectionDetail.SectionName;
                                        engagementRiskStatuses.Add(engagementRiskStatus);
                                    }
                                }

                                if (riskConfigItem.Apaoeapplicability.HasValue && riskConfigItem.Uabapplicability.Value)
                                {
                                    bool isRiskItemExists = validateEngRiskProcessStatus(riskConfigItem, Constants.APAOE);

                                    if (!isRiskItemExists)
                                    {
                                        EngagementRiskStatus engagementRiskStatus = new EngagementRiskStatus();
                                        engagementRiskStatus = getEngagementRiskStatus(riskConfigItem, Constants.APAOE); ;
                                        engagementRiskStatus.ItemName = sectionDetail.SectionName;
                                        engagementRiskStatuses.Add(engagementRiskStatus);
                                    }
                                }

                                if (riskConfigItem.Diapplicability.HasValue && riskConfigItem.Uabapplicability.Value)
                                {
                                    bool isRiskItemExists = validateEngRiskProcessStatus(riskConfigItem, Constants.DI);

                                    if (!isRiskItemExists)
                                    {
                                        EngagementRiskStatus engagementRiskStatus = new EngagementRiskStatus();
                                        engagementRiskStatus = getEngagementRiskStatus(riskConfigItem, Constants.DI);
                                        engagementRiskStatus.ItemName = sectionDetail.SectionName;
                                        engagementRiskStatuses.Add(engagementRiskStatus);
                                    }
                                }

                                if (riskConfigItem.Oetapplicability.HasValue && riskConfigItem.Uabapplicability.Value)
                                {
                                    bool isRiskItemExists = validateEngRiskProcessStatus(riskConfigItem, Constants.OET);

                                    if (!isRiskItemExists)
                                    {
                                        EngagementRiskStatus engagementRiskStatus = new EngagementRiskStatus();
                                        engagementRiskStatus = getEngagementRiskStatus(riskConfigItem, Constants.OET);
                                        engagementRiskStatus.ItemName = sectionDetail.SectionName;
                                        engagementRiskStatuses.Add(engagementRiskStatus);
                                    }
                                }

                                if (riskConfigItem.Stapplicability.HasValue && riskConfigItem.Uabapplicability.Value)
                                {
                                    bool isRiskItemExists = validateEngRiskProcessStatus(riskConfigItem, Constants.STA);

                                    if (!isRiskItemExists)
                                    {
                                        EngagementRiskStatus engagementRiskStatus = new EngagementRiskStatus();
                                        engagementRiskStatus = getEngagementRiskStatus(riskConfigItem, Constants.STA);
                                        engagementRiskStatus.ItemName = sectionDetail.SectionName;
                                        engagementRiskStatuses.Add(engagementRiskStatus);
                                    }
                                }

                                if ((riskConfigItem.Apastapplicability.HasValue && riskConfigItem.Uabapplicability.Value) || (riskConfigItem.Apaoeapplicability.HasValue && riskConfigItem.Uabapplicability.Value))
                                {
                                    bool isRiskItemExists = validateEngRiskProcessStatus(riskConfigItem, Constants.APA);

                                    if (!isRiskItemExists)
                                    {
                                        EngagementRiskStatus engagementRiskStatus = new EngagementRiskStatus();
                                        engagementRiskStatus = getEngagementRiskStatus(riskConfigItem, Constants.APA);
                                        engagementRiskStatus.ItemName = sectionDetail.SectionName;
                                        engagementRiskStatuses.Add(engagementRiskStatus);
                                    }
                                }

                                if (riskConfigItem.UitlUaeapplicability.HasValue && riskConfigItem.Uabapplicability.Value)
                                {
                                    bool isRiskItemExists = validateEngRiskProcessStatus(riskConfigItem, Constants.UAU);

                                    if (!isRiskItemExists)
                                    {
                                        EngagementRiskStatus engagementRiskStatus = new EngagementRiskStatus();
                                        engagementRiskStatus = getEngagementRiskStatus(riskConfigItem, Constants.UAU);
                                        engagementRiskStatus.ItemName = sectionDetail.SectionName;
                                        engagementRiskStatuses.Add(engagementRiskStatus);
                                    }
                                }

                                if (riskConfigItem.UitlKfaapplicability.HasValue && riskConfigItem.Uabapplicability.Value)
                                {
                                    bool isRiskItemExists = validateEngRiskProcessStatus(riskConfigItem, Constants.IKFA);

                                    if (!isRiskItemExists)
                                    {
                                        EngagementRiskStatus engagementRiskStatus = new EngagementRiskStatus();
                                        engagementRiskStatus = getEngagementRiskStatus(riskConfigItem, Constants.IKFA);
                                        engagementRiskStatus.ItemName = sectionDetail.SectionName;
                                        engagementRiskStatuses.Add(engagementRiskStatus);
                                    }
                                }

                                if (riskConfigItem.UitlRaitapplicability.HasValue && riskConfigItem.Uabapplicability.Value)
                                {
                                    bool isRiskItemExists = validateEngRiskProcessStatus(riskConfigItem, Constants.RAIT);

                                    if (!isRiskItemExists)
                                    {
                                        EngagementRiskStatus engagementRiskStatus = new EngagementRiskStatus();
                                        engagementRiskStatus = getEngagementRiskStatus(riskConfigItem, Helper.Constants.RAIT);
                                        engagementRiskStatus.ItemName = sectionDetail.SectionName;
                                        engagementRiskStatuses.Add(engagementRiskStatus);
                                    }
                                }
                                EngagementRiskStatusList.AddRange(engagementRiskStatuses);
                                var masterQuestions = masterMappingQuestions.Where(x => x.ItemId == riskConfigItem.SectionNo && x.QuestionType == Constants.QuestionTypeOriginating && x.QuestionCategory.ToLower() == Constants.AB.ToLower() && x.AccStd.ToLower() == accStd.Value.ToLower() && x.AudStd.ToLower() == audStd.Acronym.ToLower() && x.MajIndCode.ToLower() == majIndName.ToLower() && x.LegalCategory.ToLower() == legCate.ToLower() && riskConfigItem.Uabapplicability.HasValue && riskConfigItem.Uabapplicability.Value).ToList();

                                if (masterQuestions != null && masterQuestions.Count > 0)
                                {
                                    foreach (var FsQuestion in masterQuestions)
                                    {
                                        EngagementUabUp engFsUab = new EngagementUabUp();
                                        engFsUab.ItemId = riskConfigItem.SectionNo;
                                        engFsUab.ItemName = sectionDetail.SectionName;
                                        engFsUab.ItemCategory = Constants.Section;
                                        engFsUab.EngCode = riskConfigItem.EngagementCode;
                                        engFsUab.ProcessId = FsQuestion.ProcessId;
                                        engFsUab.ProcessName = processes.FirstOrDefault(x => x.ProcessId == FsQuestion.ProcessId)?.ProcessName;
                                        engFsUab.QuestionId = FsQuestion.QuestionId;
                                        engFsUab.QuestionName = questions.FirstOrDefault(x => x.QuestionId == FsQuestion.QuestionId)?.Question;
                                        engFsUab.Status = Constants.NotStarted;
                                        engFsUab.Orgin = Constants.ADAT;
                                        engFsUab.QuestionCategory = FsQuestion.QuestionCategory;
                                        engagementUabUps.Add(engFsUab);
                                    }
                                }
                                else
                                {
                                    var engagementRiskStatus = EngagementRiskStatusList.FirstOrDefault(x => x.ItemId == riskConfigItem.SectionNo && x.RiskProcess.ToLower() == Constants.UAB.ToLower() && x.EngCode == riskConfigItem.EngagementCode);
                                    if (engagementRiskStatus != null)
                                    {
                                        engagementRiskStatus.Status = Constants.NotApplicable;
                                        engagementRiskStatus.IsCompletedOnce = true;
                                    }

                                }

                                //Move UP all the question type
                                var masterQuestionsProcess = masterMappingQuestions.Where(x => x.ItemId == riskConfigItem.SectionNo && x.QuestionCategory.ToLower() == Constants.Process.ToLower() && x.AccStd.ToLower() == accStd.Value.ToLower() && x.AudStd.ToLower() == audStd.Acronym.ToLower() && x.MajIndCode.ToLower() == majIndName.ToLower() && x.LegalCategory.ToLower() == legCate.ToLower() && riskConfigItem.Upapplicability.HasValue && riskConfigItem.Uabapplicability.Value).ToList();

                                if (masterQuestionsProcess != null && masterQuestionsProcess.Count > 0)
                                {
                                    foreach (var FsQuestionProcess in masterQuestionsProcess)
                                    {
                                        EngagementUabUp engFsUab = new EngagementUabUp();
                                        engFsUab.ItemId = riskConfigItem.SectionNo;
                                        engFsUab.ItemCategory = Constants.Section;
                                        engFsUab.ItemName = sectionDetail.SectionName;
                                        engFsUab.EngCode = riskConfigItem.EngagementCode;
                                        engFsUab.ProcessId = FsQuestionProcess.ProcessId;
                                        engFsUab.ProcessName = processes.FirstOrDefault(x => x.ProcessId == FsQuestionProcess.ProcessId)?.ProcessName;
                                        engFsUab.QuestionId = FsQuestionProcess.QuestionId;
                                        engFsUab.QuestionName = questions.FirstOrDefault(x => x.QuestionId == FsQuestionProcess.QuestionId)?.Question;
                                        engFsUab.Status = Constants.NotStarted;
                                        engFsUab.Orgin = Constants.ADAT;
                                        engFsUab.QuestionCategory = FsQuestionProcess.QuestionCategory;
                                        engagementUabUps.Add(engFsUab);
                                    }
                                }

                                //Move Risk
                                var maappingRisksBySection = masterMappingRisks.Where(x => x.ItemId == riskConfigItem.SectionNo && x.AccStd.ToLower() == accStd.Value.ToLower() && x.AudStd.ToLower() == audStd.Acronym.ToLower() && x.MajIndCode.ToLower() == majIndName.ToLower() && x.LegalCategory.ToLower() == legCate.ToLower()).ToList();

                                if (maappingRisksBySection != null && maappingRisksBySection.Count > 0)
                                {
                                    foreach (var mappingRisk in maappingRisksBySection)
                                    {
                                        EngagementRisk engagementRisk = new EngagementRisk();
                                        engagementRisk.ItemId = riskConfigItem.SectionNo;
                                        engagementRisk.ItemCategory = Constants.Section;
                                        engagementRisk.EngCode = riskConfigItem.EngagementCode;
                                        engagementRisk.ItemName = sectionDetail.SectionName;
                                        engagementRisk.ProcessId = mappingRisk.ProcessId;
                                        engagementRisk.QuestionId = mappingRisk.QuestionId;
                                        engagementRisk.RiskId = mappingRisk.RiskId;
                                        engagementRisk.RiskDescription = masterRiskItems.FirstOrDefault(x => x.RiskId == mappingRisk.RiskId)?.RiskDescription;
                                        engagementRisk.RiskCategory = mappingRisk.RiskCategory;
                                        engagementRisk.RiskType = mappingRisk.RiskType;
                                        engagementRisk.Orgin = Constants.ADAT;
                                        engagementRisks.Add(engagementRisk);
                                    }
                                }

                                // Move Item Assertions
                                var mappingItemAssertions = masterMappingItemAssertions.Where(k => k.ItemId == riskConfigItem.SectionNo).ToList();

                                if (mappingItemAssertions != null && mappingItemAssertions.Count > 0)
                                {
                                    List<EngagementItemAssertionMapping> EngItemAssertionMappings = new List<EngagementItemAssertionMapping>();

                                    foreach (var assertion in mappingItemAssertions)
                                    {
                                        EngagementItemAssertionMapping engItemAssertionMapping = new EngagementItemAssertionMapping();
                                        engItemAssertionMapping = new EngagementItemAssertionMapping
                                        {
                                            EngCode = riskConfigItem.EngagementCode,
                                            ItemId = assertion.ItemId,
                                            ItemName = assertion.ItemName,
                                            ItemCategory = Constants.Section,
                                            AssertionId = assertion.AssertionId
                                        };
                                        EngItemAssertionMappings.Add(engItemAssertionMapping);
                                    }

                                    _adatDBContext.EngagementItemAssertionMappings.AddRange(EngItemAssertionMappings);
                                    _adatDBContext.SaveChanges();
                                }

                            }
                            _adatDBContext.EngagementRiskStatuses.AddRange(EngagementRiskStatusList);
                            _adatDBContext.EngagementUabUps.AddRange(engagementUabUps);
                            _adatDBContext.EngagementRisks.AddRange(engagementRisks);
                            _adatDBContext.SaveChanges();
                        }
                    }

                    return EngagementConstants.ListUpdateSuccess;
                }
                else
                    return EngagementConstants.ListUpdateFailure;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }



        }

        private EngagementRiskStatus getEngagementRiskStatus(EngagementRiskConfiguration RiskConfigItem, string RiskProcess)
        {
            EngagementRiskStatus engagementRiskStatus = new EngagementRiskStatus();
            engagementRiskStatus.EngCode = RiskConfigItem.EngagementCode;
            engagementRiskStatus.ItemId = RiskConfigItem.SectionNo;
            engagementRiskStatus.ItemCategory = Constants.Section;
            engagementRiskStatus.RiskProcess = RiskProcess;
            engagementRiskStatus.Status = CheckApplicablityStatus(RiskConfigItem, RiskProcess);
            return engagementRiskStatus;
        }

        private int CheckApplicablityStatus(EngagementRiskConfiguration riskConfigItem, string riskProcess)
        {
            switch (riskProcess)
            {
                case Constants.UAB:
                    return riskConfigItem.Uabapplicability.HasValue && riskConfigItem.Uabapplicability.Value ? Constants.NotStarted : Constants.NotApplicable;
                case Constants.UP:
                    return riskConfigItem.Upapplicability.HasValue && riskConfigItem.Upapplicability.Value ? Constants.NotStarted : Constants.NotApplicable;
                case Constants.UC:
                    return riskConfigItem.Ucapplicability.HasValue && riskConfigItem.Ucapplicability.Value ? Constants.NotStarted : Constants.NotApplicable;
                case Constants.DI:
                    return riskConfigItem.Diapplicability.HasValue && riskConfigItem.Diapplicability.Value ? Constants.NotStarted : Constants.NotApplicable;
                case Constants.APAST:
                    return riskConfigItem.Apastapplicability.HasValue && riskConfigItem.Apastapplicability.Value ? Constants.NotStarted : Constants.NotApplicable;
                case Constants.APAOE:
                    return riskConfigItem.Apaoeapplicability.HasValue && riskConfigItem.Apaoeapplicability.Value ? Constants.NotStarted : Constants.NotApplicable;
                case Constants.APA:
                    return riskConfigItem.Apastapplicability.HasValue && riskConfigItem.Apastapplicability.Value || riskConfigItem.Apaoeapplicability.HasValue && riskConfigItem.Apaoeapplicability.Value ? Constants.NotStarted : Constants.NotApplicable;
                case Constants.OET:
                    return riskConfigItem.Oetapplicability.HasValue && riskConfigItem.Oetapplicability.Value ? Constants.NotStarted : Constants.NotApplicable;
                case Constants.STA:
                    return riskConfigItem.Stapplicability.HasValue && riskConfigItem.Stapplicability.Value ? Constants.NotStarted : Constants.NotApplicable;
                default:
                    return Constants.NotApplicable;
            }
        }

        private bool validateEngRiskProcessStatus(EngagementRiskConfiguration RiskConfigItem, string riskStep)
        {
            var existingEngRisk = _adatDBContext.EngagementRiskStatuses.Where(x => x.EngCode == RiskConfigItem.EngagementCode && x.ItemId == RiskConfigItem.SectionNo && x.RiskProcess.ToLower() == riskStep.ToLower()).FirstOrDefault(); //Removing section cehck as it is for both section and ITPR.
            if (existingEngRisk != null)
                return true;
            else
                return false;
        }

        private string EngSpActivityInprogressState()
        {
            try
            {
                var existingRecords = _adatDBContext.EngagementSpActivities.Where(x => x.Status == Constants.InProgress).ToList();
                if (existingRecords != null && existingRecords.Count == 0)
                {
                    var engActivityDetailsDto = AutoMapping.Mapper.Map<List<EngagementActivityDto>>(_adatDBContext.EngagementActivities.Where(c => c.Status == Constants.New).ToList());
                    if (engActivityDetailsDto != null && engActivityDetailsDto.Count > 0)
                    {
                        var dateWiseEngActivities = engActivityDetailsDto.OrderBy(X => X.CreatedTimeStamp).Take(10);
                        EngagementActivityDto? priorityWiseEngAct;

                        if (dateWiseEngActivities.FirstOrDefault(x => x.EngagementActivityType == Constants.Creation) != null)
                            priorityWiseEngAct = dateWiseEngActivities.FirstOrDefault(x => x.EngagementActivityType == Constants.Creation);

                        else if (dateWiseEngActivities.FirstOrDefault(x => x.EngagementActivityType == Constants.Updation) != null)
                            priorityWiseEngAct = dateWiseEngActivities.FirstOrDefault(x => x.EngagementActivityType == Constants.Updation);

                        else if (dateWiseEngActivities.FirstOrDefault(x => x.EngagementActivityType == Constants.Archival) != null)
                            priorityWiseEngAct = dateWiseEngActivities.FirstOrDefault(x => x.EngagementActivityType == Constants.Archival);

                        else if (dateWiseEngActivities.FirstOrDefault(x => x.EngagementActivityType == Constants.Retrival) != null)
                            priorityWiseEngAct = dateWiseEngActivities.FirstOrDefault(x => x.EngagementActivityType == Constants.Retrival);

                        else
                            priorityWiseEngAct = dateWiseEngActivities.FirstOrDefault(x => x.EngagementActivityType == Constants.Deletion);

                        var updateEngActivityTbl = AutoMapping.Mapper.Map<EngagementActivity>(priorityWiseEngAct);
                        updateEngActivityTbl.Status = Constants.InProgress;
                        _adatDBContext.EngagementActivities.Update(updateEngActivityTbl);
                        _adatDBContext.SaveChanges();
                        var insertEngSpActivityTbl = AutoMapping.Mapper.Map<EngagementSPActivityDto>(priorityWiseEngAct);
                        insertEngSpActivityTbl.Status = Constants.InProgress;
                        _adatDBContext.EngagementSpActivities.Add(AutoMapping.Mapper.Map<EngagementSpActivity>(insertEngSpActivityTbl));
                        _adatDBContext.SaveChanges();
                    }

                    return EngActivity.EngActivitySave;
                }
                else
                    return EngActivity.EngActivityExist;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public APIResponseDTO<EngagementAfDocumentAllocationDto> CreateUpdateEngAfDocumentAllocation(EngagementAfDocumentAllocationDto engagementAfDocumentAllocationDto)
        {
            var Apiresponse = new APIResponseDTO<EngagementAfDocumentAllocationDto>();
            EngagementAfDocumentAllocationDto response = new EngagementAfDocumentAllocationDto();

            if (engagementAfDocumentAllocationDto.afDocAllocationLists != null && engagementAfDocumentAllocationDto.afDocAllocationLists.Any())
            {
                var existingEngagementDetails = _adatDBContext.EngagementDetails.Where(p => p.Id == engagementAfDocumentAllocationDto.afDocAllocationLists.FirstOrDefault().EngagementDetailsId).FirstOrDefault();
                var UpdateToAfDocAllocations = engagementAfDocumentAllocationDto.afDocAllocationLists.Where(x => x.Id != 0).ToList();
                var AddToAfDocAllocations = engagementAfDocumentAllocationDto.afDocAllocationLists.Where(x => x.Id == 0).ToList();
                _adatDBContext.EngagementAfDocumentAllocations.AddRange(AutoMapping.Mapper.Map<List<EngagementAfDocumentAllocation>>(AddToAfDocAllocations));
                _adatDBContext.EngagementAfDocumentAllocations.UpdateRange(AutoMapping.Mapper.Map<List<EngagementAfDocumentAllocation>>(UpdateToAfDocAllocations));
                _adatDBContext.SaveChanges();

                if (existingEngagementDetails.ApprovalLevel != 2 && engagementAfDocumentAllocationDto.IdToRemove != null && engagementAfDocumentAllocationDto.IdToRemove.Any())
                {
                    var updateEngSUbSections = _adatDBContext.EngagementAfDocumentAllocations.Where(x => engagementAfDocumentAllocationDto.IdToRemove.Contains(x.Id)).ToList();
                    _adatDBContext.EngagementAfDocumentAllocations.RemoveRange(updateEngSUbSections);
                    _adatDBContext.SaveChanges();
                }
            }

            Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
            Apiresponse.Result = response;
            return Apiresponse;
        }

        public APIResponseDTO<EngagementDocAllocationWithTeamDto> GetEngagementDocumentAllocation(int EngAfSectionDetailConfigId, int EngagementDetailsId)
        {

            var Apiresponse = new APIResponseDTO<EngagementDocAllocationWithTeamDto>();

            try
            {
                EngagementDocAllocationWithTeamDto response = new EngagementDocAllocationWithTeamDto();
                var EngagementAfDocumentAllocations = _adatDBContext.EngagementAfDocumentAllocations.Where(x => x.EngAfSectionDetailConfigId == EngAfSectionDetailConfigId).ToList();
                if (EngagementAfDocumentAllocations != null && EngagementAfDocumentAllocations.Count > 0)
                {
                    response.engagementAfDocumentAllocations = AutoMapping.Mapper.Map<List<EngagementAfDocAllocationList>>(EngagementAfDocumentAllocations);
                }

                var engagementTeamDetail = _adatDBContext.EngagementTeamDetails.Where(p => p.EngagementDetailsId == EngagementDetailsId).ToList();
                if (engagementTeamDetail != null && engagementTeamDetail.Count > 0)
                {
                    var teamDtos = AutoMapping.Mapper.Map<List<EngagementTeamDetailDto>>(engagementTeamDetail);
                    List<string> UserMailIds = teamDtos.Select(h => h.UserMailId).ToList();
                    var userDetails = _adatDBContext.UserPrivileges.Where(p => UserMailIds.Contains(p.UserId));
                    foreach (var item in teamDtos)
                    {

                        item.UserName = userDetails.FirstOrDefault()?.UserName;
                        item.PhoneNumber = userDetails.FirstOrDefault()?.PhoneNo;
                    }
                    response.engagementTeamsDetailDtos = teamDtos;
                }

                Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                Apiresponse.Result = response;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, ex.Message);

            }
            return Apiresponse;
        }
        public string CreateEmailNotification(EmailNotificationDto emailNotificationDto)
        {
            if (emailNotificationDto.MailTo != null && emailNotificationDto.MailSubject != null && emailNotificationDto.MailSubject != null)
            {
                _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(emailNotificationDto));
                _adatDBContext.SaveChanges();
                return "Email Notification Created";
            }
            else
            {
                return "Email Notification Creation failed";
            }
        }

        public string CreateEngagementErrorLogs(List<EngagementErrorLogDto> engagementErrorLogDtos)
        {
            if (engagementErrorLogDtos != null && engagementErrorLogDtos.Count > 0)
            {
                _adatDBContext.EngagementErrorLogs.AddRange(AutoMapping.Mapper.Map<List<EngagementErrorLog>>(engagementErrorLogDtos));
                _adatDBContext.SaveChanges();
                return "Engagement error logs created";
            }
            else
            {
                return "Engagement error logs creation failed";
            }

        }

        public List<string> GetAllMyEngagements(int clientDetailsID, string userEmailId)
        {
            List<string> EngCodeList = new List<string>();
            try
            {
                var engList = _adatDBContext.EngagementDetails.Where(p => p.AuditFirmClientDetailsId == clientDetailsID).ToList();
                if (engList != null && engList.Count > 0)
                {
                    foreach (var items in engList)
                    {
                        var engSecAllocation = _adatDBContext.EngagementAfSectionAllocations.Where(p => p.EngagementDetailsId == items.Id && p.UserId == userEmailId).FirstOrDefault();
                        if (engSecAllocation != null)
                        {
                            EngCodeList.Add(items.EngagementCode);
                        }

                    }
                }
                return EngCodeList;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public APIResponseDTO<List<GetEngResponseDto>> GetAllEngagementsByUserIdAndAuditFirmCode(string AuditFirmCode, string? UserId)
        {
            var response = new APIResponseDTO<List<GetEngResponseDto>>();
            List<GetEngResponseDto> EngCodeList = new List<GetEngResponseDto>();
            try
            {

                var auditFirmDetail = _adatDBContext.AuditFirmDetails.Where(x => x.FirmCode == AuditFirmCode).FirstOrDefault();
                var auditFirmClients = _adatDBContext.AuditFirmClientDetails.ToList();
                List<int> AuditFirmClientIds = _adatDBContext.AuditFirmClientDetails.Where(k => k.FirmDetailsId == auditFirmDetail.Id).Select(k => k.Id).ToList();


                if (AuditFirmClientIds != null && AuditFirmClientIds.Count > 0)
                {
                    var engDetails = _adatDBContext.EngagementDetails.Where(x => AuditFirmClientIds.Contains((int)x.AuditFirmClientDetailsId) && x.ApprovalLevel == Approval_Status.Last_Approval_Status &&
                                      x.EngagementApprovalStatusId == Constants.Approved).ToList();
                    if (engDetails != null && engDetails.Count > 0)
                    {
                        var EngIds = engDetails.Select(c => c.Id).ToList();
                        var engTeamsByUserId = _adatDBContext.EngagementTeamDetails.Where(p => EngIds.Contains((int)p.EngagementDetailsId) && p.UserId == UserId);
                        var EngTeamDetails = _adatDBContext.EngagementTeamDetails.Where(x => EngIds.Contains((int)x.EngagementDetailsId)).ToList();
                        var MasterEngTypes = _adatDBContext.MasterEngagementTypes.ToList();
                        var UserPrivileges = _adatDBContext.UserPrivileges.ToList();

                        foreach (var clients in AuditFirmClientIds)
                        {
                            var engList = engDetails.Where(x => x.AuditFirmClientDetailsId == clients).ToList();
                            if (engList != null && engList.Count > 0)
                            {
                                if (UserId != string.Empty && UserId != null)
                                {
                                    foreach (var items in engList)
                                    {
                                        if (engTeamsByUserId.Any(p => p.EngagementDetailsId == items.Id))
                                        {
                                            GetEngResponseDto resp = FetchEngagementDetails(auditFirmClients, items, clients, MasterEngTypes, EngTeamDetails, UserPrivileges);
                                            EngCodeList.Add(resp);
                                        }
                                    }
                                }
                                else
                                {
                                    foreach (var items in engList)
                                    {
                                        GetEngResponseDto resp = FetchEngagementDetails(auditFirmClients, items, clients, MasterEngTypes, EngTeamDetails, UserPrivileges);
                                        EngCodeList.Add(resp);
                                    }
                                }
                            }
                            else
                            {
                                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, null);
                            }
                        }
                    }

                }
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = EngCodeList;

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return response;
        }

        private GetEngResponseDto FetchEngagementDetails(List<AuditFirmClientDetail> auditFirmClients, EngagementDetail Engagement, int client, List<MasterEngagementType> MasterEngTypes, List<EngagementTeamDetail> EngTeamDetails, List<UserPrivilege> UserPrivileges)
        {

            GetEngResponseDto resp = new GetEngResponseDto();
            var AFClinet = auditFirmClients.Where(x => x.Id == client).FirstOrDefault();
            resp.engCode = Engagement.EngagementCode;
            resp.clientCode = AFClinet.ClientCode.ToString();
            resp.clientId = AFClinet.Id;
            resp.onBoardedOn = Engagement.CreatedTimeStamp;
            resp.clientName = AFClinet.ClientOrganizationName;
            resp.auditReportDate = Engagement.AuditReportDate;
            resp.engType = MasterEngTypes.FirstOrDefault(c => c.Id == Engagement.EngagementTypeId)?.EngType;
            resp.periodEnd = Engagement.PeriodEnd;
            resp.engagementDetailId = Engagement.Id;
            resp.engagementPartnerResponse = new List<EngagementPartnerResponseDto>();
            resp.engagementPartnerResponse = EngTeamDetails.Where(c => c.EngagementCode == Engagement.EngagementCode && c.EngagementDesignationId == Constants.EngagementPartner).Select(v => new EngagementPartnerResponseDto
            {
                Email = v.UserId,
                Name = UserPrivileges.FirstOrDefault(c => c.UserId == v.UserId)?.UserName
            }).ToList();
            return resp;

        }

        public List<AFClientDetailsDto> GetClientDetailsByFirmIdAndOnbType(int FirmId, int OnbType)
        {
            var Response = new List<AFClientDetailsDto>();
            try
            {
                var AFClients = _adatDBContext.AuditFirmClientDetails.Where(x => x.FirmDetailsId == FirmId).ToList();
                var EngTypes = _adatDBContext.MasterEngagementTypes.ToList();
                List<EngagementDetail> Engagements = new List<EngagementDetail>();
                List<EngagementDetailByOnbType> EngagementsByOnbType = new List<EngagementDetailByOnbType>();
                if (OnbType == EngagementOnbTypes.Remediation)
                {
                    Engagements = _adatDBContext.EngagementDetails.Where(x => x.EngagementApprovalStatusId == Constants.Approved && x.ApprovalLevel > 1 && x.PeriodEnd >= DateTime.Now.AddYears(-2) && AFClients.Select(c => c.Id).ToList().Contains((int)x.AuditFirmClientDetailsId) && (x.EngagementTypeId == Constants.SA || x.EngagementTypeId == Constants.LR || x.EngagementTypeId == Constants.QA || x.EngagementTypeId == Constants.SPA)).ToList(); // previous 2 years && eng type should be SA,LR,QA,SPA
                }
                else if (OnbType == EngagementOnbTypes.Restatement)
                {
                    Engagements = _adatDBContext.EngagementDetails.Where(x => x.EngagementApprovalStatusId == Constants.Approved && x.ApprovalLevel >= 1 && x.PeriodEnd >= DateTime.Now.AddYears(-2) && AFClients.Select(c => c.Id).ToList().Contains((int)x.AuditFirmClientDetailsId) && (x.EngagementTypeId == Constants.SA || x.EngagementTypeId == Constants.SPA)).ToList(); // previous 2 years && eng type should be SA,LR,QA,SPA

                }
                else if (OnbType == EngagementOnbTypes.Rollforward)
                {
                    Engagements = _adatDBContext.EngagementDetails.Where(x => x.EngagementApprovalStatusId == Constants.Approved && x.ApprovalLevel >= 1 && x.PeriodEnd >= DateTime.Now.AddYears(-2) && AFClients.Select(c => c.Id).ToList().Contains((int)x.AuditFirmClientDetailsId)).ToList(); // previous 2 years && eng type should be SA,LR,QA,SPA
                }
                else
                    return Response;
                EngagementsByOnbType = Engagements.Select(n => new EngagementDetailByOnbType
                {
                    Id = n.Id,
                    AuditFirmClientDetailsId = n.AuditFirmClientDetailsId,
                    PeriodEnd = n.PeriodEnd,
                    LegalStatusId = n.LegalStatusId,
                    EngagementTypeId = n.EngagementTypeId,
                    EngType = EngTypes.FirstOrDefault(x => x.Id == n.EngagementTypeId)?.EngType,
                    EngagementRiskClassificationId = n.EngagementRiskClassificationId,
                    EngagementCode = n.EngagementCode,
                    ApplicableAccountingStandardsId = n.ApplicableAccountingStandardsId,
                    ApplicableAuditingStandardsId = n.ApplicableAuditingStandardsId,
                    AuditReportDate = n.AuditReportDate,
                    JointAuditFlg = n.JointAuditFlg,
                    ParentEngagementId = n.ParentEngagementId
                }).ToList();
                var EngagementsMapById = EngagementsByOnbType.GroupBy(z => z.AuditFirmClientDetailsId);

                if (EngagementsMapById != null)
                {
                    foreach (var group in EngagementsMapById)
                    {
                        AFClientDetailsDto AFClient = new AFClientDetailsDto();
                        AFClient.ClientId = (int)group.Key;
                        AFClient.ClientName = AFClients.FirstOrDefault(x => x.Id == (int)group.Key).ClientOrganizationName;
                        AFClient.ClientVersion = (int)AFClients.FirstOrDefault(x => x.Id == (int)group.Key).ClientVersionNo;
                        AFClient.ClientCode = (int)AFClients.FirstOrDefault(x => x.Id == (int)group.Key).ClientCode;
                        AFClient.ClientCode = (int)AFClients.FirstOrDefault(x => x.Id == (int)group.Key).ClientCode;
                        AFClient.engementsDetailsDtos = new List<EngagementsDetailsDto>();
                        AFClient.engementsDetailsDtos = AutoMapping.Mapper.Map<List<EngagementsDetailsDto>>(group);
                        Response.Add(AFClient);
                    }
                }


                return Response;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public APIResponseDTO<EngagementSectionsWithTeamDetailsDto> GetEngAfSectionDeatilsByEngDetailId(int id, string status)
        {
            var response = new APIResponseDTO<EngagementSectionsWithTeamDetailsDto>();
            try
            {
                EngagementSectionsWithTeamDetailsDto EngSecWitTeamDetailDto = new EngagementSectionsWithTeamDetailsDto();
                var engDetail = _adatDBContext.EngagementDetails.Where(x => x.Id == id).FirstOrDefault();
                var EngAfDocumentAllocations = _adatDBContext.EngagementAfDocumentAllocations.Where(x => x.EngagementDetailsId == id).ToList();
                var engAfAllocationList = _adatDBContext.EngagementAfSectionAllocations.Where(x => x.EngagementDetailsId == id).ToList();

                if (status.ToLower() == Constants.Creation.ToLower())
                {
                    var engAfSections = _adatDBContext.EngagementAfSectionConfigs.Where(x => x.EngagementDetailsId == id && x.InscopeFlg == true).ToList();

                    if (engAfSections != null && engAfSections.Count > 0)
                    {

                        var engAfSectionConfigDetails = _adatDBContext.EngagementAfSectionDetailsConfigs.Where(x => x.EngagementDetailsId == id).ToList();
                        EngSecWitTeamDetailDto.engagementAfSectionDetailsDtos = new List<EngagementAfSectionDetailsDto>();
                        EngSecWitTeamDetailDto.engagementAfSectionDetailsDtos = AutoMapping.Mapper.Map<List<EngagementAfSectionDetailsDto>>(engAfSections);

                        foreach (var item in EngSecWitTeamDetailDto.engagementAfSectionDetailsDtos)
                        {
                            item.EngDetailCreatedUserId = engDetail.CreatedUserId;
                            var afSectionAllocList = engAfAllocationList.Where(x => x.EngAfsectionConfigId == item.Id).ToList();

                            if (afSectionAllocList != null && afSectionAllocList.Count > 0)
                            {
                                item.SectionAllocationDtos = new List<EngagementAfSectionAllocationDto>();
                                item.SectionAllocationDtos.AddRange(AutoMapping.Mapper.Map<List<EngagementAfSectionAllocationDto>>(afSectionAllocList));
                            }
                            var afSectionDetailConfig = engAfSectionConfigDetails.Where(x => x.EngAfsectionConfigId == item.Id && x.InclusionFlg == true).ToList();
                            if (afSectionDetailConfig != null && afSectionDetailConfig.Count > 0)
                            {
                                item.subsectionDetails = new List<EngAfSubSectionsDto>();
                                item.subsectionDetails.AddRange(AutoMapping.Mapper.Map<List<EngAfSubSectionsDto>>(afSectionDetailConfig));

                                foreach (var subsection in item.subsectionDetails)
                                    subsection.afDocAllocationLists = AutoMapping.Mapper.Map<List<EngagementAfDocAllocationList>>(EngAfDocumentAllocations.Where(x => x.EngAfSectionDetailConfigId == subsection.Id).ToList());

                            }

                        }

                    }
                    var engagementTeamDetail = _adatDBContext.EngagementTeamDetails.Where(c => c.EngagementDetailsId == id).ToList();
                    if (engagementTeamDetail != null && engagementTeamDetail.Count > 0)
                    {
                        EngSecWitTeamDetailDto.engagementTeamsDetailDto = new EngagementTeamsDetails();
                        EngSecWitTeamDetailDto.engagementTeamsDetailDto.engagementTeamsDetailDtos = new List<EngagementTeamDetailDto>();
                        EngSecWitTeamDetailDto.engagementTeamsDetailDto.engagementTeamsDetailDtos.AddRange(AutoMapping.Mapper.Map<List<EngagementTeamDetailDto>>(engagementTeamDetail));
                    }
                    response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                    response.Result = EngSecWitTeamDetailDto;
                    return response;
                }
                else if (status.ToLower() == Constants.Updation.ToLower())
                {
                    var enagamentUpdationDetails = _adatDBContext.EngagementActivities.Where(x => x.EngagementId == id && x.EngagementActivityType.ToLower() == Constants.Updation.ToLower()
                    && (x.Status.ToLower() == Constants.New.ToLower() || x.Status.ToLower() == Constants.InProgress.ToLower())).FirstOrDefault();

                    if (enagamentUpdationDetails != null)
                    {
                        EngagementActivityUpdateDetails engagementActivityUpdateDetail = JsonConvert.DeserializeObject<EngagementActivityUpdateDetails>(enagamentUpdationDetails.UpdationDetails);
                        if (engagementActivityUpdateDetail.engAFSecConfigDtos != null && engagementActivityUpdateDetail.engAFSecConfigDtos.Count > 0)
                        {
                            EngSecWitTeamDetailDto.engagementAfSectionDetailsDtos = new List<EngagementAfSectionDetailsDto>();
                            foreach (var item in engagementActivityUpdateDetail.engAFSecConfigDtos)
                            {
                                EngagementAfSectionDetailsDto engagementAfSectionDetailsDto = new EngagementAfSectionDetailsDto();
                                engagementAfSectionDetailsDto.EngDetailCreatedUserId = engDetail.CreatedUserId;

                                if (item.SectionAllocationDtos.engagementSectionAllocationList != null && item.SectionAllocationDtos.engagementSectionAllocationList.Count > 0)
                                {
                                    engagementAfSectionDetailsDto.SectionAllocationDtos = new List<EngagementAfSectionAllocationDto>();
                                    engagementAfSectionDetailsDto.SectionAllocationDtos.AddRange(item.SectionAllocationDtos.engagementSectionAllocationList);
                                }
                                if (item.SectionAllocationDtos.IdsToRemove != null && item.SectionAllocationDtos.IdsToRemove.Any())
                                {
                                    engagementAfSectionDetailsDto.RemovedSectionAllocationDtos = new List<EngagementAfSectionAllocationDto>();
                                    foreach (var allocation in item.SectionAllocationDtos.IdsToRemove)
                                        engagementAfSectionDetailsDto.RemovedSectionAllocationDtos.Add(AutoMapping.Mapper.Map<EngagementAfSectionAllocationDto>(engAfAllocationList.Where(x => x.Id == allocation).FirstOrDefault()));
                                }
                                var engAfSectionConfigDetails = _adatDBContext.EngagementAfSectionDetailsConfigs.Where(x => x.EngagementDetailsId == id).ToList();

                                var afSectionDetailConfig = engAfSectionConfigDetails.Where(x => x.EngAfsectionConfigId == item.Id).ToList();
                                if (afSectionDetailConfig != null && afSectionDetailConfig.Count > 0)
                                {
                                    item.subsectionDetails = new List<EngAfSubSectionsDto>();
                                    item.subsectionDetails.AddRange(AutoMapping.Mapper.Map<List<EngAfSubSectionsDto>>(afSectionDetailConfig));

                                    foreach (var subsection in item.subsectionDetails)
                                        subsection.afDocAllocationLists = AutoMapping.Mapper.Map<List<EngagementAfDocAllocationList>>(EngAfDocumentAllocations.Where(x => x.EngAfSectionDetailConfigId == subsection.Id).ToList());

                                }
                                engagementAfSectionDetailsDto.SectionCode = item.SectionCode;
                                engagementAfSectionDetailsDto.SectionName = item.SectionName;
                                engagementAfSectionDetailsDto.InscopeFlg = item.InscopeFlg;
                                engagementAfSectionDetailsDto.UserRights = item.UserRights;
                                engagementAfSectionDetailsDto.subsectionDetails = item.subsectionDetails;
                                // Add the engagementAfSectionDetailsDto to the engagementAfSectionDetailsDtos list
                                EngSecWitTeamDetailDto.engagementAfSectionDetailsDtos.Add(engagementAfSectionDetailsDto);
                            }

                        }
                        if (engagementActivityUpdateDetail.engTeamsDtos.engagementTeamsDetailDtos != null && engagementActivityUpdateDetail.engTeamsDtos.engagementTeamsDetailDtos.Count > 0)
                        {
                            EngSecWitTeamDetailDto.engagementTeamsDetailDto = new EngagementTeamsDetails();
                            EngSecWitTeamDetailDto.engagementTeamsDetailDto.engagementTeamsDetailDtos = new List<EngagementTeamDetailDto>();
                            EngSecWitTeamDetailDto.engagementTeamsDetailDto.engagementTeamsDetailDtos.AddRange(engagementActivityUpdateDetail.engTeamsDtos.engagementTeamsDetailDtos);

                        }
                        if (engagementActivityUpdateDetail.engTeamsDtos.IdToRemove != null && engagementActivityUpdateDetail.engTeamsDtos.IdToRemove.Count > 0)
                        {

                            EngSecWitTeamDetailDto.engagementTeamsDetailDto.removedEngagementTeamsDetailDtos = new List<EngagementTeamDetailDto>();

                            foreach (var TeamsId in engagementActivityUpdateDetail.engTeamsDtos.IdToRemove)
                                EngSecWitTeamDetailDto.engagementTeamsDetailDto.removedEngagementTeamsDetailDtos.Add(AutoMapping.Mapper.Map<EngagementTeamDetailDto>(_adatDBContext.EngagementTeamDetails.Where(c => c.Id == TeamsId).FirstOrDefault()));
                        }
                    }
                    response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                    response.Result = EngSecWitTeamDetailDto;
                    return response;
                }
                else
                {
                    response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                    response.Result = EngSecWitTeamDetailDto;
                    return response;
                }
            }

            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, null);
                return response;
            }
        }
        private void ChangeAllocationUsersStatus(List<EngagementTeamDetail> updateEngagementTeamUsersStatus, int EngId)
        {
            var engagementAfSectionAlloc = _adatDBContext.EngagementAfSectionAllocations.Where(x => x.EngagementDetailsId == EngId).ToList();
            var engagementAfDocAlloc = _adatDBContext.EngagementAfDocumentAllocations.Where(x => x.EngagementDetailsId == EngId).ToList();
            var updateToEngAfSectionAllocations = new List<EngagementAfSectionAllocation>();
            var updateToEngAfDocAllocations = new List<EngagementAfDocumentAllocation>();

            foreach (var user in updateEngagementTeamUsersStatus)
            {
                var allocations = engagementAfSectionAlloc.Where(x => x.UserId == user.UserId).ToList();
                allocations.ForEach(c => c.Status = user.Status);
                updateToEngAfSectionAllocations.AddRange(allocations);

                var docAllocations = engagementAfDocAlloc.Where(c => c.UserId == user.UserId).ToList();
                docAllocations.ForEach(c => c.Status = user.Status);
                updateToEngAfDocAllocations.AddRange(docAllocations);
            }

            if (updateToEngAfSectionAllocations.Any()) _adatDBContext.EngagementAfSectionAllocations.UpdateRange(updateToEngAfSectionAllocations);

            if (updateToEngAfDocAllocations.Any()) _adatDBContext.EngagementAfDocumentAllocations.UpdateRange(updateToEngAfDocAllocations);
            _adatDBContext.SaveChanges();
        }

        private void ChangeAFDocAllocationUsersStatus(List<EngagementAfSectionAllocation> updateEngagementDocUsersStatus, int EngId, string SectionCode)
        {
            var engagementAfDocAlloc = _adatDBContext.EngagementAfDocumentAllocations.Where(x => x.EngagementDetailsId == EngId && x.SectionCode == SectionCode).ToList();
            var updateToEngAfDocAllocations = new List<EngagementAfDocumentAllocation>();

            foreach (var user in updateEngagementDocUsersStatus)
            {
                var docAllocations = engagementAfDocAlloc.Where(c => c.UserId == user.UserId).ToList();
                docAllocations.ForEach(c => c.Status = user.Status);
                updateToEngAfDocAllocations.AddRange(docAllocations);
            }

            if (updateToEngAfDocAllocations.Any()) _adatDBContext.EngagementAfDocumentAllocations.UpdateRange(updateToEngAfDocAllocations);
            _adatDBContext.SaveChanges();
        }

        public APIResponseDTO<RiskTBStatusResponseDto> RiskTBSetupStatus(string Engcode, string BranchCode)
        {
            var response = new APIResponseDTO<RiskTBStatusResponseDto>();
            try
            {
                var riskTBSetupStatus = new RiskTBStatusResponseDto();
                riskTBSetupStatus.isTBSetp = _adatDBContext.EngagementBranchDetails.FirstOrDefault(x => x.EngagementCode == Engcode && x.BranchCode.ToLower() == BranchCode.ToLower())?.IsTbsetUp == Constants.TBCompleted ? true : false;
                riskTBSetupStatus.isRiskStart = _adatDBContext.EngagementRiskStatuses.Where(c => c.EngCode == Engcode).Any(x => x.Status == Constants.NotStarted);
                riskTBSetupStatus.isUCComplete = _adatDBContext.EngagementRiskStatuses.Where(c => c.EngCode == Engcode && c.RiskProcess.ToLower() == Constants.UC.ToLower()).Any(x => x.IsCompletedOnce == true);
                response.Result = riskTBSetupStatus;
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                return response;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, null);
                return response;
            }
        }

        public APIResponseDTO<List<EngagementDetailsAuditFirmCodeDto>> GetEngagementsByAuditFirmCode(string AuditFirmCode)
        {
            var ApiResponse = new APIResponseDTO<List<EngagementDetailsAuditFirmCodeDto>>();
            List<EngagementDetailsAuditFirmCodeDto> Response = new List<EngagementDetailsAuditFirmCodeDto>();
            try
            {
                var auditFirmDetail = _adatDBContext.AuditFirmDetails.Where(x => x.FirmCode == AuditFirmCode).FirstOrDefault();
                var auditFirmClientList = _adatDBContext.AuditFirmClientDetails.Where(k => k.FirmDetailsId == auditFirmDetail.Id).ToList();
                List<int> auditFirmClientIds = _adatDBContext.AuditFirmClientDetails.Where(k => k.FirmDetailsId == auditFirmDetail.Id).Select(k => k.Id).ToList();

                if (auditFirmClientIds != null && auditFirmClientIds.Count > 0)
                {
                    foreach (var clients in auditFirmClientIds)
                    {
                        var engList = _adatDBContext.EngagementDetails.Where(x => x.AuditFirmClientDetailsId == clients).ToList();
                        if (engList != null && engList.Count > 0)
                        {
                            foreach (var items in engList)
                            {
                                //    EngagementDetailsDto resp = new EngagementDetailsDto();
                                //    resp.EngagementCode = items.EngagementCode;

                                //    var engagementdto = AutoMapping.Mapper.Map<EngagementDetailsDto>(items);
                                //    resp.EndDate = items.PeriodEnd;
                                //    resp.OnboardedOn = items.CreatedTimeStamp;
                                //    resp.StartDate = items.LastApprovalTimeStamp;
                                //    var EngagementPartner = _adatDBContext.EngagementTeamDetails.Where(x => x.EngagementDesignationId == 1 && x.EngagementCode == items.EngagementCode).Select(x => x.UserId).ToList();

                                //    resp.EngagementPartner = EngagementPartner;

                                //    resp.Status = _adatDBContext.MasterApprovalStatuses.Where(x => x.Id == items.EngagementApprovalStatusId).Select(x => x.StatusName).FirstOrDefault();

                                //    Response.Add(engagementdto);
                                //}

                                EngagementDetailsAuditFirmCodeDto resp = AutoMapping.Mapper.Map<EngagementDetailsAuditFirmCodeDto>(items);

                                resp.EndDate = items.PeriodEnd;
                                resp.OnboardedOn = items.CreatedTimeStamp;
                                resp.StartDate = items.LastApprovalTimeStamp;

                                var EngagementPartner = _adatDBContext.EngagementTeamDetails
                                    .Where(x => x.EngagementDesignationId == 2 && x.EngagementCode == items.EngagementCode)
                                    .Select(x => x.UserId)
                                    .ToList();

                                var EngagementPartnernames = _adatDBContext.UserPrivileges
                                    .Where(x => EngagementPartner.Contains(x.UserId))
                                    .Select(x => x.UserName)
                                    .ToList();

                                resp.EngagementPartner = EngagementPartnernames;

                                resp.Status = _adatDBContext.MasterApprovalStatuses
                                    .Where(x => x.Id == items.EngagementApprovalStatusId)
                                    .Select(x => x.StatusName)
                                    .FirstOrDefault();

                                Response.Add(resp);
                            }
                        }
                    }
                    ApiResponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(ApiResponse, Constants.SuccessCode, null, null);
                    ApiResponse.Result = Response;
                }
                else
                {
                    ApiResponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(ApiResponse, Constants.BadRequestCode, null, null);

                }

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                ApiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(ApiResponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return ApiResponse;
        }

        public void HandleInscopeChanges(EngagementDetail engagementDetail, List<EngagementAfSectionConfig> sections)
        {
            try
            {
                //var existingEngAfSections = _adatDBContext.EngagementAfSectionConfigs.Where(c => c.EngagementDetailsId == engagementDetail.Id).ToList();
                //var inscopeChangedSections = new List<EngagementAfSectionConfig>();
                var includeSections = new List<EngagementAfSectionConfig>();
                var excludeSections = new List<EngagementAfSectionConfig>();
                var RiskConfigItems = _adatDBContext.EngagementRiskConfigurations.Where(x => x.EngagementCode == engagementDetail.EngagementCode);

                //foreach (var sec in sections)
                //    if (existingEngAfSections.FirstOrDefault(c => c.Id == sec.Id && c.InscopeFlg != sec.InscopeFlg) != null)
                //        inscopeChangedSections.Add(sec);

                includeSections = sections.Where(c => c.InscopeFlg == true).ToList();
                excludeSections = sections.Where(c => c.InscopeFlg == false).ToList();

                if (excludeSections != null && excludeSections.Any())
                    foreach (var excludeSec in excludeSections)
                        DeleteRiskDetails(engagementDetail.EngagementCode, excludeSec.SectionCode);

                if (includeSections != null && includeSections.Any())
                    foreach (var includeSec in includeSections)
                    {
                        var isRiskConfigured = RiskConfigItems.Where(x => x.SectionNo == includeSec.SectionCode).ToList().Count();
                        if (isRiskConfigured == 0)
                            AddRiskDetails(engagementDetail.EngagementCode, includeSec.SectionCode);
                    }
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        private void AddRiskDetails(string? engagementCode, string? sectionCode)
        {
            try
            {
                var RiskConfigItem = _adatDBContext.EngagementRiskConfigurations.FirstOrDefault(x => x.EngagementCode == engagementCode && x.SectionNo == sectionCode);
                if (RiskConfigItem != null)
                {
                    var engDetails = _adatDBContext.EngagementDetails.Where(x => x.EngagementCode == engagementCode).FirstOrDefault();
                    var engAfSectionConfigDetail = _adatDBContext.EngagementAfSectionConfigs.Where(k => k.EngagementDetailsId == engDetails.Id && k.PackId == engDetails.AuditFileBasePackId).ToList();
                    var AccStd = _adatDBContext.MasterApplicableAccountingStandards.Where(x => x.Id == engDetails.ApplicableAccountingStandardsId.Value).FirstOrDefault();
                    var AudStd = _adatDBContext.MasterApplicableAuditingStandards.Where(x => x.Id == engDetails.ApplicableAuditingStandardsId).FirstOrDefault();
                    var MajInd = _adatDBContext.MasterBasePackRuleSets.Where(x => x.BasePackId == engDetails.AuditFileBasePackId && x.AccStdId == AccStd.Id && x.AudStdId == AudStd.Id).Select(x => x.MajorIndustryId).FirstOrDefault();
                    var MajIndName = _adatDBContext.MasterMajorIndustries.Where(x => x.Id == MajInd).Select(x => x.Acronym).FirstOrDefault();
                    var legStatus = _adatDBContext.MasterLegalStatuses.Where(x => x.Id == engDetails.LegalStatusId.Value).FirstOrDefault();
                    var legCate = _adatDBContext.MasterLegalCompanyCategories.Where(x => x.Id == legStatus.LegalStatusCategory).Select(x => x.FullForm).FirstOrDefault();
                    List<EngagementUabUp> engagementUabUps = new List<EngagementUabUp>();
                    List<EngagementRisk> engagementRisks = new List<EngagementRisk>();
                    var Questions = _adatDBContext.MasterQuestions.ToList();
                    var Processes = _adatDBContext.MasterProcesses.ToList();
                    var MasterMappingQuestions = _adatDBContext.MasterMappingQuestions.ToList();
                    var MasterMappingRisks = _adatDBContext.MasterMappingRisks.ToList();
                    var MasterRiskItems = _adatDBContext.MasterRisks.ToList();
                    var MasterMappingControls = _adatDBContext.MasterMappingControls.ToList();
                    var MasterMappingItemAssertions = _adatDBContext.MasterMappingItemAssertions.ToList();

                    List<EngagementRiskStatus> engagementRiskStatuses = new List<EngagementRiskStatus>();
                    var sectionDetail = engAfSectionConfigDetail.Where(x => x.SectionCode == RiskConfigItem.SectionNo).FirstOrDefault();

                    if (RiskConfigItem.Uabapplicability.HasValue && RiskConfigItem.Uabapplicability.Value)
                    {
                        bool isRiskItemExists = validateEngRiskProcessStatus(RiskConfigItem, Constants.UAB);

                        if (!isRiskItemExists)
                        {
                            EngagementRiskStatus engagementRiskStatus = new EngagementRiskStatus();
                            engagementRiskStatus = getEngagementRiskStatus(RiskConfigItem, Constants.UAB);
                            engagementRiskStatus.ItemName = sectionDetail.SectionName;
                            engagementRiskStatuses.Add(engagementRiskStatus);
                        }
                    }

                    if (RiskConfigItem.Upapplicability.HasValue && RiskConfigItem.Upapplicability.Value)
                    {
                        bool isRiskItemExists = validateEngRiskProcessStatus(RiskConfigItem, Constants.UP);

                        if (!isRiskItemExists)
                        {
                            EngagementRiskStatus engagementRiskStatus = new EngagementRiskStatus();
                            engagementRiskStatus = getEngagementRiskStatus(RiskConfigItem, Constants.UP);
                            engagementRiskStatus.ItemName = sectionDetail.SectionName;
                            engagementRiskStatuses.Add(engagementRiskStatus);
                        }
                    }
                    if (RiskConfigItem.Ucapplicability.HasValue && RiskConfigItem.Ucapplicability.Value)
                    {
                        bool isRiskItemExists = validateEngRiskProcessStatus(RiskConfigItem, Constants.UC);

                        if (!isRiskItemExists)
                        {
                            EngagementRiskStatus engagementRiskStatus = new EngagementRiskStatus();
                            engagementRiskStatus = getEngagementRiskStatus(RiskConfigItem, Constants.UC);
                            engagementRiskStatus.ItemName = sectionDetail.SectionName;
                            engagementRiskStatuses.Add(engagementRiskStatus);
                        }
                    }

                    _adatDBContext.EngagementRiskStatuses.AddRange(engagementRiskStatuses);
                    _adatDBContext.SaveChanges();

                    var masterQuestions = MasterMappingQuestions.Where(x => x.ItemId == RiskConfigItem.SectionNo && x.QuestionType == Constants.QuestionTypeOriginating && x.QuestionCategory.ToLower() == Constants.AB.ToLower() && x.AccStd.ToLower() == AccStd.Value.ToLower() && x.AudStd.ToLower() == AudStd.Acronym.ToLower() && x.MajIndCode.ToLower() == MajIndName.ToLower() && x.LegalCategory.ToLower() == legCate.ToLower() && RiskConfigItem.Uabapplicability.HasValue && RiskConfigItem.Uabapplicability.Value).ToList();

                    if (masterQuestions != null && masterQuestions.Count > 0)
                    {
                        foreach (var FsQuestion in masterQuestions)
                        {
                            EngagementUabUp engFsUab = new EngagementUabUp();
                            engFsUab.ItemId = RiskConfigItem.SectionNo;
                            engFsUab.ItemName = sectionDetail.SectionName;
                            engFsUab.ItemCategory = Constants.Section;
                            engFsUab.EngCode = RiskConfigItem.EngagementCode;
                            engFsUab.ProcessId = FsQuestion.ProcessId;
                            engFsUab.ProcessName = Processes.Where(x => x.ProcessId == FsQuestion.ProcessId).FirstOrDefault()?.ProcessName;
                            engFsUab.QuestionId = FsQuestion.QuestionId;
                            engFsUab.QuestionName = Questions.Where(x => x.QuestionId == FsQuestion.QuestionId).FirstOrDefault()?.Question;
                            engFsUab.Status = Constants.NotStarted;
                            engFsUab.Orgin = Constants.ADAT;
                            engFsUab.QuestionCategory = FsQuestion.QuestionCategory;
                            engagementUabUps.Add(engFsUab);
                        }
                    }

                    //Move UP all the question type
                    var masterQuestionsProcess = MasterMappingQuestions.Where(x => x.ItemId == RiskConfigItem.SectionNo && x.QuestionCategory.ToLower() == Constants.Process.ToLower() && x.AccStd.ToLower() == AccStd.Value.ToLower() && x.AudStd.ToLower() == AudStd.Acronym.ToLower() && x.MajIndCode.ToLower() == MajIndName.ToLower() && x.LegalCategory.ToLower() == legCate.ToLower() && RiskConfigItem.Upapplicability.HasValue && RiskConfigItem.Uabapplicability.Value).ToList();

                    if (masterQuestionsProcess != null && masterQuestionsProcess.Count > 0)
                    {
                        foreach (var FsQuestionProcess in masterQuestionsProcess)
                        {
                            EngagementUabUp engFsUab = new EngagementUabUp();
                            engFsUab.ItemId = RiskConfigItem.SectionNo;
                            engFsUab.ItemCategory = Constants.Section;
                            engFsUab.ItemName = sectionDetail.SectionName;
                            engFsUab.EngCode = RiskConfigItem.EngagementCode;
                            engFsUab.ProcessId = FsQuestionProcess.ProcessId;
                            engFsUab.ProcessName = Processes.Where(x => x.ProcessId == FsQuestionProcess.ProcessId).FirstOrDefault()?.ProcessName;
                            engFsUab.QuestionId = FsQuestionProcess.QuestionId;
                            engFsUab.QuestionName = Questions.Where(x => x.QuestionId == FsQuestionProcess.QuestionId).FirstOrDefault()?.Question;
                            engFsUab.Status = Constants.NotStarted;
                            engFsUab.Orgin = Constants.ADAT;
                            engFsUab.QuestionCategory = FsQuestionProcess.QuestionCategory;
                            engagementUabUps.Add(engFsUab);
                        }
                    }

                    //Move Risk
                    var maappingRisksBySection = MasterMappingRisks.Where(x => x.ItemId == RiskConfigItem.SectionNo && x.AccStd.ToLower() == AccStd.Value.ToLower() && x.AudStd.ToLower() == AudStd.Acronym.ToLower() && x.MajIndCode.ToLower() == MajIndName.ToLower() && x.LegalCategory.ToLower() == legCate.ToLower()).ToList();

                    if (maappingRisksBySection != null && maappingRisksBySection.Count > 0)
                    {
                        foreach (var mappingRisk in maappingRisksBySection)
                        {
                            EngagementRisk engagementRisk = new EngagementRisk();
                            engagementRisk.ItemId = RiskConfigItem.SectionNo;
                            engagementRisk.ItemCategory = Constants.Section;
                            engagementRisk.EngCode = RiskConfigItem.EngagementCode;
                            engagementRisk.ItemName = sectionDetail.SectionName;
                            engagementRisk.ProcessId = mappingRisk.ProcessId;
                            engagementRisk.QuestionId = mappingRisk.QuestionId;
                            engagementRisk.RiskId = mappingRisk.RiskId;
                            engagementRisk.RiskDescription = MasterRiskItems.Where(x => x.RiskId == mappingRisk.RiskId).FirstOrDefault()?.RiskDescription;
                            engagementRisk.RiskCategory = mappingRisk.RiskCategory;
                            engagementRisk.RiskType = mappingRisk.RiskType;
                            engagementRisks.Add(engagementRisk);
                        }
                    }

                    // Move Item Assertions
                    var mappingItemAssertions = MasterMappingItemAssertions.Where(k => k.ItemId == RiskConfigItem.SectionNo).ToList();

                    if (mappingItemAssertions != null && mappingItemAssertions.Count > 0)
                    {
                        List<EngagementItemAssertionMapping> EngItemAssertionMappings = new List<EngagementItemAssertionMapping>();
                        foreach (var assertion in mappingItemAssertions)
                        {
                            EngagementItemAssertionMapping engItemAssertionMapping = new EngagementItemAssertionMapping();
                            engItemAssertionMapping = new EngagementItemAssertionMapping
                            {
                                EngCode = RiskConfigItem.EngagementCode,
                                ItemId = assertion.ItemId,
                                ItemName = assertion.ItemName,
                                ItemCategory = Constants.Section,
                                AssertionId = assertion.AssertionId
                            };
                            EngItemAssertionMappings.Add(engItemAssertionMapping);
                        }

                        _adatDBContext.EngagementItemAssertionMappings.AddRange(EngItemAssertionMappings);
                        _adatDBContext.SaveChanges();
                    }
                    _adatDBContext.EngagementUabUps.AddRange(engagementUabUps);
                    _adatDBContext.SaveChanges();
                    _adatDBContext.EngagementRisks.AddRange(engagementRisks);
                    _adatDBContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        private void DeleteRiskDetails(string engagementCode, string? sectionCode)
        {
            try
            {
                var engagementUabUpToRemove = _adatDBContext.EngagementUabUps.Where(x => x.EngCode == engagementCode && x.ItemId == sectionCode).ToList();
                var engagementRiskToRemove = _adatDBContext.EngagementRisks.Where(x => x.EngCode == engagementCode && x.ItemId == sectionCode).ToList();
                var engagementRiskDetailsToRemove = _adatDBContext.EngagementRiskDetails.Where(c => c.EngCode == engagementCode && c.ItemId == sectionCode).ToList();
                var engagementControlToRemove = _adatDBContext.EngagementControls.Where(c => c.EngCode == engagementCode && c.ItemId == sectionCode).ToList();
                var engagementControlDetailsToRemove = _adatDBContext.EngagementControlDetails.Where(x => x.EngCode == engagementCode && x.ItemId == sectionCode).ToList();
                var engagementIUCDetailToRemove = _adatDBContext.EngagementIucDetails.Where(c => c.EngCode == engagementCode && c.ItemId == sectionCode).ToList();
                var engagementAssertionMappingToRemove = _adatDBContext.EngagementAssertionMappings.Where(c => c.EngCode == engagementCode && c.ItemId == sectionCode).ToList();
                var engagementItemAssertionMappingToRemove = _adatDBContext.EngagementItemAssertionMappings.Where(c => c.EngCode == engagementCode && c.ItemId == sectionCode).ToList();
                var engagementReviewCommentToRemove = _adatDBContext.EngagementReviewCommentRequests.Where(c => c.EngCode == engagementCode && c.ItemId == sectionCode && c.RiskStepCategory.ToLower() == Constants.AB.ToLower() && c.RiskStepCategory.ToLower() == Constants.Process.ToLower() && c.RiskStepCategory.ToLower() == Constants.Risk.ToLower() && c.RiskStepCategory.ToLower() == Constants.ControlField.ToLower() && c.RiskStepCategory.ToLower() == Constants.IUCField.ToLower()).ToList();
                var engagementReviewResponse = _adatDBContext.EngagementReviewCommentResponses.Where(c => c.EngCode == engagementCode).ToList();
                var engagementWorkpaperAttachementToRemove = _adatDBContext.EngagementWorkPaperAttachments.Where(c => c.EngCode == engagementCode && c.ItemId == sectionCode).ToList();
                var engRiskStatus = _adatDBContext.EngagementRiskStatuses.Where(c => c.EngCode == engagementCode && c.ItemId == sectionCode && c.RiskProcess.ToLower() == Constants.UAB.ToLower() && c.RiskProcess.ToLower() == Constants.UP.ToLower() && c.RiskProcess.ToLower() == Constants.UC.ToLower()).ToList();
                var engagementReviewResponseToRemove = new List<EngagementReviewCommentResponse>();

                foreach (var reviewComment in engagementReviewCommentToRemove)
                {
                    var reviewResponse = engagementReviewResponse.FirstOrDefault(c => c.ReviewReqId == reviewComment.Id);

                    if (reviewResponse != null)
                        engagementReviewResponseToRemove.Add(reviewResponse);
                }

                if (engagementUabUpToRemove != null && engagementUabUpToRemove.Any())
                    _adatDBContext.EngagementUabUps.RemoveRange(engagementUabUpToRemove);

                if (engagementRiskToRemove != null && engagementRiskToRemove.Any())
                    _adatDBContext.EngagementRisks.RemoveRange(engagementRiskToRemove);

                if (engagementRiskDetailsToRemove != null && engagementRiskDetailsToRemove.Any())
                    _adatDBContext.EngagementRiskDetails.RemoveRange(engagementRiskDetailsToRemove);

                if (engagementControlToRemove != null && engagementControlToRemove.Any())
                    _adatDBContext.EngagementControls.RemoveRange(engagementControlToRemove);

                if (engagementControlDetailsToRemove != null && engagementControlDetailsToRemove.Any())
                    _adatDBContext.EngagementControlDetails.RemoveRange(engagementControlDetailsToRemove);

                if (engagementIUCDetailToRemove != null && engagementIUCDetailToRemove.Any())
                    _adatDBContext.EngagementIucDetails.RemoveRange(engagementIUCDetailToRemove);

                if (engagementAssertionMappingToRemove != null && engagementAssertionMappingToRemove.Any())
                    _adatDBContext.EngagementAssertionMappings.RemoveRange(engagementAssertionMappingToRemove);

                if (engagementItemAssertionMappingToRemove != null && engagementItemAssertionMappingToRemove.Any())
                    _adatDBContext.EngagementItemAssertionMappings.RemoveRange(engagementItemAssertionMappingToRemove);

                if (engagementReviewCommentToRemove != null && engagementReviewCommentToRemove.Any())
                    _adatDBContext.EngagementReviewCommentRequests.RemoveRange(engagementReviewCommentToRemove);

                if (engagementReviewResponseToRemove != null && engagementReviewResponseToRemove.Any())
                    _adatDBContext.EngagementReviewCommentResponses.RemoveRange(engagementReviewResponseToRemove);

                if (engagementWorkpaperAttachementToRemove != null && engagementWorkpaperAttachementToRemove.Any())
                    _adatDBContext.EngagementWorkPaperAttachments.RemoveRange(engagementWorkpaperAttachementToRemove);

                if (engRiskStatus != null && engRiskStatus.Any())
                    _adatDBContext.EngagementRiskStatuses.RemoveRange(engRiskStatus);
                _adatDBContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #region AF Index - Get
        public APIResponseDTO<List<GetPhaseDetailsByEngCodeDto>> GetPhasesByEngCode(string EngCode)
        {
            var response = new APIResponseDTO<List<GetPhaseDetailsByEngCodeDto>>();
            try
            {
                var EngAfSectionDetails = _adatDBContext.EngagementAfSectionDetailsConfigs.Where(x => x.EngagementCode == EngCode && x.PhaseCode != null && x.PhaseName != null).ToList();
                var EngAfSectionDetailsGrpByPhaseCode = EngAfSectionDetails.GroupBy(x => x.PhaseCode);

                if (EngAfSectionDetailsGrpByPhaseCode != null)
                {
                    List<GetPhaseDetailsByEngCodeDto> getPhasesByEngCode = new List<GetPhaseDetailsByEngCodeDto>();

                    foreach (var item in EngAfSectionDetailsGrpByPhaseCode)
                    {
                        getPhasesByEngCode.Add(new GetPhaseDetailsByEngCodeDto { PhaseCode = item.Key, PhaseName = item.First()?.PhaseName, });
                    }
                    response.Result = getPhasesByEngCode;
                }
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                return response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, null);
                return response;
            }
        }
        public APIResponseDTO<List<GetSectionsByEngPhaseCodeDto>> GetAllSectionsByEngCodeAndPhaseCode(GetAllSubSectionBySectionCodePhaseCodeDto request)
        {
            var Response = new APIResponseDTO<List<GetSectionsByEngPhaseCodeDto>>();
            try
            {
                EngagementDetail? engDetail = _adatDBContext.EngagementDetails.Include(o => o.AuditFirmClientDetails).FirstOrDefault(o => o.EngagementCode == request.EngagementCode);
                List<GetSectionsByEngPhaseCodeDto> sectionListResult = new List<GetSectionsByEngPhaseCodeDto>();

                if (engDetail != null)
                {
                    var sectionList = _adatDBContext.EngagementAfSectionConfigs.Where(o => o.EngagementDetailsId == engDetail.Id && o.InscopeFlg == true).ToList();
                    var userRoleAllocationList = _adatDBContext.EngagementAfSectionAllocations.Where(x => x.EngagementCode == engDetail.EngagementCode).ToList();
                    var engagementTeamDetails = _adatDBContext.EngagementTeamDetails.Where(x => x.EngagementCode == engDetail.EngagementCode).ToList();
                    var userList = _adatDBContext.UserPrivileges.Where(o => o.RequestId == engDetail.AuditFirmClientDetails.FirmDetailsId).ToList();
                    var signOffList = _adatDBContext.EngagementAfSignOffDetails.Where(x => x.EngagementCode == engDetail.EngagementCode).ToList();
                    var subSectionList = _adatDBContext.EngagementAfSectionDetailsConfigs.Where(x => x.EngagementCode == engDetail.EngagementCode && x.PhaseCode == request.PhaseCode && x.InclusionFlg == true).ToList();

                    var sectionCodesBasedOnPhaseCode = subSectionList.Select(x => x.SectionCode).Distinct().ToList();
                    var filteredSectionListBasedOnPhaseCode = sectionList.Where(x => sectionCodesBasedOnPhaseCode.Contains(x.SectionCode)).ToList();

                    foreach (EngagementAfSectionConfig section in filteredSectionListBasedOnPhaseCode)
                    {
                        GetSectionsByEngPhaseCodeDto sectionDetails = new GetSectionsByEngPhaseCodeDto();
                        sectionDetails.SectionCode = section?.SectionCode;
                        sectionDetails.SectionName = section?.SectionName;
                        sectionDetails.SubSectionDetails = getSubsectionWithDocumentSignOffDetails(section, engDetail, userRoleAllocationList, userList, signOffList, subSectionList);
                        sectionDetails.TotalComments = sectionDetails.SubSectionDetails.Select(x => x.TotalComments).Sum();
                        sectionDetails.OpenedComments = sectionDetails.SubSectionDetails.Select(x => x.OpenedComments).Sum();
                        sectionDetails.IsAccessible = userRoleAllocationList.Any(o => o.UserId == request.CurrentUserEmail && o.EngAfsectionConfigId == section.Id && o.Status.HasValue && o.Status.Value == 1) || engagementTeamDetails.Any(o => o.UserId == request.CurrentUserEmail && ((o.EngagementDesignationId.HasValue && o.EngagementDesignationId.Value == Constants.EngagementManager) || (o.EngagementDesignationId.HasValue && o.EngagementDesignationId.Value == Constants.EngagementPartner)));
                        sectionListResult.Add(sectionDetails);
                    }
                    Response.Result = sectionListResult;
                    Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.SuccessCode, null, null);
                }
                return Response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.InternalServerErrorCode, null, null);
                return Response;
            }
        }

        private List<GetSubSectionDetailsBySectionCodeDto> getSubsectionWithDocumentSignOffDetails(EngagementAfSectionConfig section, EngagementDetail engDetail,
            List<EngagementAfSectionAllocation> userRoleAllocationList, List<UserPrivilege> userList,
            List<EngagementAfSignOffDetail> signOffList, List<EngagementAfSectionDetailsConfig> subsectionList)
        {
            List<GetSubSectionDetailsBySectionCodeDto> subSectionListResult = new List<GetSubSectionDetailsBySectionCodeDto>();

            //Need to include subsections even if no documents available so removed check on Document Code
            var filtertedSubSectionLists = subsectionList.Where(x => x.SectionCode == section.SectionCode && x.InclusionFlg == true).ToList(); //_adatDBContext.EngagementAfSectionDetailsConfigs.Where(x => x.SectionCode == section.SectionCode && x.EngagementCode == engDetail.EngagementCode && x.PhaseCode == phaseCode).ToList();

            foreach (var subsection in filtertedSubSectionLists)
            {
                var SubSectionDetails = new GetSubSectionDetailsBySectionCodeDto();
                SubSectionDetails.SubSectionCode = subsection.SubSectionCode;
                SubSectionDetails.SubSectionName = subsection.SubSectionName;
                SubSectionDetails.DocumentCode = subsection.DocumentCode;
                SubSectionDetails.DocumentName = subsection.DocumentName;
                SubSectionDetails.PresenceInSpflg = subsection.PresenceInSpflg;

                SubSectionDetails.TotalComments = 0;
                SubSectionDetails.OpenedComments = 0;

                if (!string.IsNullOrWhiteSpace(subsection.DocumentCode) && subsection.DocumentCode.ToLower() != Constants.Null.ToLower())
                {
                    var latestSignOffVersionOfTheDocument = signOffList.Where(x => x.DocumentNumber == subsection.DocumentCode).OrderByDescending(o => o.SignedOffTimeStamp).FirstOrDefault();

                    if (latestSignOffVersionOfTheDocument != null)
                    {
                        var documentSignOffs = signOffList.Where(x => x.DocumentNumber == subsection.DocumentCode).OrderByDescending(o => o.SignedOffTimeStamp).ToList();

                        SubSectionDetails.PreparerSignOffs = getSignOffDetailsByUserRoles(userRoleAllocationList, userList, documentSignOffs, new List<int> { Constants.Preparer }, section.Id);
                        SubSectionDetails.ReviewerSignOffs = getSignOffDetailsByUserRoles(userRoleAllocationList, userList, documentSignOffs, new List<int> { Constants.PrimaryReviewer, Constants.Reviewer1, Constants.Reviewer2, Constants.Reviewer3, Constants.Reviewer4 }, section.Id);
                        SubSectionDetails.EQCRSignOffs = getSignOffDetailsByUserRoles(userRoleAllocationList, userList, documentSignOffs, new List<int> { Constants.EQCR_Reviewer1, Constants.EQCR_Reviewer2 }, section.Id);

                        SubSectionDetails.TotalComments = latestSignOffVersionOfTheDocument.TotalReviewComments.HasValue ? latestSignOffVersionOfTheDocument.TotalReviewComments.Value : 0;
                        SubSectionDetails.OpenedComments = SubSectionDetails.TotalComments - (latestSignOffVersionOfTheDocument.TotalReviewCommentsClosed.HasValue ? latestSignOffVersionOfTheDocument.TotalReviewCommentsClosed.Value : 0);
                    }

                    SubSectionDetails.Preparers = getUsernamesForEngagementRoles(userRoleAllocationList, userList, new List<int> { Constants.Preparer }, section.Id);
                    SubSectionDetails.Reviewers = getUsernamesForEngagementRoles(userRoleAllocationList, userList, new List<int> { Constants.PrimaryReviewer, Constants.Reviewer1, Constants.Reviewer2, Constants.Reviewer3, Constants.Reviewer4 }, section.Id);
                    SubSectionDetails.EQCRReviewers = getUsernamesForEngagementRoles(userRoleAllocationList, userList, new List<int> { Constants.EQCR_Reviewer1, Constants.EQCR_Reviewer2 }, section.Id);
                }

                subSectionListResult.Add(SubSectionDetails);
            }

            return subSectionListResult;
        }

        private List<SignOffDetails> getSignOffDetailsByUserRoles(List<EngagementAfSectionAllocation> userRoleAllocationList, List<UserPrivilege> userList,
            List<EngagementAfSignOffDetail> documentSignOffs, List<int> rolesToCheck, int sectionConfigId)
        {
            List<SignOffDetails> result = new List<SignOffDetails>();

            foreach (EngagementAfSignOffDetail signOff in documentSignOffs)
            {
                var signedOffUsersRolesInSection = userRoleAllocationList.Where(o => o.EngAfsectionConfigId == sectionConfigId && o.UserId == signOff.SignedUserMailId &&
                o.EngagementRoleId.HasValue && rolesToCheck.Contains(o.EngagementRoleId.Value)).ToList();


                var userMetadata = userList.FirstOrDefault(o => o.UserId == signOff.SignedUserMailId);

                //If the SignOffUser doesn't have specified role at the moment no need to return them because we can't identify the role if it doesn't exist.
                if (signedOffUsersRolesInSection.Any() && userMetadata != null)
                {
                    result.Add(new SignOffDetails
                    {
                        UserInitial = userMetadata.UserInitials,
                        UserName = userMetadata.UserName,
                        SignOffTimeStamp =(_dateTimeConverterRepository.ConvertUtcToLocal(signOff.SignedOffTimeStamp, TimeZoneConstants.INDIA_STANDARD_TIME)).Result,
                        IsAccessible = (signedOffUsersRolesInSection.Any(o => o.Status.HasValue && o.Status.Value == 1))
                    });
                }
            }

            return result;
        }

        private List<SignOffUserNames> getUsernamesForEngagementRoles(List<EngagementAfSectionAllocation> userRoleAllocationList, List<UserPrivilege> userList, List<int> rolesToCheck, int sectionConfigId)
        {
            var usersListInSection = userRoleAllocationList.Where(o => o.EngAfsectionConfigId == sectionConfigId &&
                o.EngagementRoleId.HasValue && rolesToCheck.Contains(o.EngagementRoleId.Value)).ToList();

            List<SignOffUserNames> userNames = new List<SignOffUserNames>();

            foreach (EngagementAfSectionAllocation userRole in usersListInSection)
            {
                if (!userNames.Any(o => o.UserId == userRole.UserId))
                {
                    var userMetadata = userList.FirstOrDefault(o => o.UserId == userRole.UserId);

                    if (userMetadata != null)
                    {
                        userNames.Add(new SignOffUserNames()
                        {
                            UserName = userMetadata.UserName,
                            UserId = userRole.UserId,
                            IsAccessible = usersListInSection.Where(o => o.UserId == userRole.UserId).Any(o => o.Status.HasValue && o.Status.Value == 1)
                        });
                    }
                }
            }

            return userNames;
        }
        #endregion

        // Get SiteId and DriveId

        public async Task<APIResponseDTO<SiteandDriveDto>> GetSiteAndDriveIdAsync(string url)
        {
            var response = new APIResponseDTO<SiteandDriveDto>();

            try
            {
                var (auditFirmCode, clientCode, engagementCode) = ExtractCodesFromUrl(url);
                var accessToken = await _graphHelper.GetAccessTokenAsync();
                var sitepath = $"https://graph.microsoft.com/v1.0/sites/{_appSettings.TenantHostName}/sites/{auditFirmCode}/{clientCode}";

                var siteId = await _graphHelper.GetSiteIdAsync(sitepath, accessToken);
                var driveId = await _graphHelper.GetDriveIdAsync(siteId, engagementCode, accessToken);

                if (string.IsNullOrEmpty(siteId) || string.IsNullOrEmpty(driveId))
                {
                    response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, null);
                    response.Result = new SiteandDriveDto
                    {
                        siteId = siteId,
                        driveId = driveId
                    };
                    return response;
                }
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = new SiteandDriveDto
                {
                    siteId = siteId,
                    driveId = driveId
                };

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, null);

            }

            return response;
        }

        private (string AuditFirmCode, string ClientCode, string EngagementCode) ExtractCodesFromUrl(string url)
        {
            try
            {
                var parts = url.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 5)
                    throw new IndexOutOfRangeException("The URL does not contain enough parts to extract the codes.");

                var auditFirmCode = parts[parts.Length - 3];
                var clientCode = parts[parts.Length - 2];
                var engagementCode = parts[parts.Length - 1];

                return (auditFirmCode, clientCode, engagementCode);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error extracting codes from URL: {ex.Message}");
                throw;
            }
        }
        public APIResponseDTO<bool> IsUpdatedEngStatus(string engCode, int engId)
        {
            var apiResponse = new APIResponseDTO<bool>();
            try
            {
                var result = false;
                var engDetails = this._adatDBContext.EngagementDetails.FirstOrDefault(x => x.EngagementCode == engCode && x.Id == engId);
                if (engDetails != null)
                {
                    if (engDetails.EngagementStatusId == Constants.Pending)
                    {
                        engDetails.EngagementStatusId = Approval_Status.SentBack;
                        result = true;
                    }
                    _adatDBContext.EngagementDetails.Update(engDetails);
                    _adatDBContext.SaveChanges();
                    apiResponse.Result = result;
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return apiResponse;
        }
        public APIResponseDTO<string> EngagementStatusUpdate(EngagementStatusUpdateReqeustDto engagementStatusUpdate)
        {
            var apiResponse = new APIResponseDTO<string>();
            try
            {
                if (engagementStatusUpdate != null && engagementStatusUpdate.EngagementDetailId > 0 && engagementStatusUpdate.EngagementDetailStatusId > 0)
                {
                    var engDetail = _adatDBContext.EngagementDetails.FirstOrDefault(x => x.Id == engagementStatusUpdate.EngagementDetailId);
                    if (engDetail != null)
                    {
                        engDetail.EngagementStatusId = engagementStatusUpdate.EngagementDetailStatusId;
                        _adatDBContext.EngagementDetails.Update(engDetail);
                        _adatDBContext.SaveChanges();
                        apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.SuccessCode, null, null);
                    }
                }
                else
                    apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.BadRequestCode, null, null);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return apiResponse;
        }


    }
}




