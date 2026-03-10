using ADATAuditProcessApp.Mapper;
using ADATAuditProcessApp.Repository.Definitions;
using ADATAuditProcessApp.Helpers;
using ADATAuditProcessApp.Helper;
using Newtonsoft.Json;
using SampleProjectAPI.Models;
using Microsoft.Extensions.Options;
using ADATAuditProcessApp.Helper.Interface;
using ADAT.Domain.DBModels;
using ADAT.Application.APIModels;
using ADAT.Application.Helper;
using Microsoft.EntityFrameworkCore;
using static ADAT.Application.Helper.ToastMessagesConstants;
using System.Diagnostics;
using PnP.Framework.Modernization.Extensions;

namespace ADATAuditProcessApp.Repository
{
    public class AuditClientOnBoardingRepository : IAuditClientOnBoardingRepository
    {
        private readonly ADATDBContext _adatDBContext;
        private readonly APIErrorHelper _aPIErrorHelper;
        private readonly AppSettings _appSettings;
        private ICommonRepository _commonRepository;
        private readonly ICommonService _commonService;
        private IUserOnBoardRepository _userOnBoardRepository;
        public SharePointHelper sharePointHelper;



        public AuditClientOnBoardingRepository(ADATDBContext adatDBContext, APIErrorHelper aPIErrorHelper, IOptions<AppSettings> appSettings, ICommonRepository commonRepository, IUserOnBoardRepository userOnBoardRepository, ICommonService commonService)

        {
            _aPIErrorHelper = aPIErrorHelper;
            _appSettings = appSettings.Value;
            sharePointHelper = new SharePointHelper(_aPIErrorHelper, _appSettings);
            _adatDBContext = adatDBContext ??
                throw new ArgumentNullException(nameof(adatDBContext));
            _commonRepository = commonRepository;
            _userOnBoardRepository = userOnBoardRepository;

            _commonService = commonService;

        }

        public APIResponseDTO<string> CreateAuditFirmClientDetail(AuditFirmClientDetailsWithEmailDto auditFirmClientDetailDto)
        {
            var response = new APIResponseDTO<string>();
            try
            {
                if (auditFirmClientDetailDto != null && auditFirmClientDetailDto.AuditFirmClientDetailDto != null)
                {
                    var auditFirmRequestId = _adatDBContext.AuditFirmClientDetails.Where(p => p.FirmDetailsId == auditFirmClientDetailDto.AuditFirmClientDetailDto.FirmDetailsId).ToList().OrderBy(p => p.FirmDetailsId).LastOrDefault();

                    if (auditFirmRequestId == null)
                        auditFirmClientDetailDto.AuditFirmClientDetailDto.AuditClientRequestId = Constants.ClientreqId;
                    else
                    {
                        if (auditFirmClientDetailDto.AuditFirmClientDetailDto.Id == 0)
                        {
                            string auditFirmRequestUniqueId = Convert.ToString(Convert.ToInt32(auditFirmRequestId.AuditClientRequestId.Substring(2)) + 1);
                            auditFirmClientDetailDto.AuditFirmClientDetailDto.AuditClientRequestId = auditFirmRequestId.AuditClientRequestId.Substring(0, 2) + auditFirmRequestUniqueId;
                        }
                        else
                            auditFirmClientDetailDto.AuditFirmClientDetailDto.AuditClientRequestId = _adatDBContext.AuditFirmClientDetails.Where(x => x.Id == auditFirmClientDetailDto.AuditFirmClientDetailDto.Id).Select(x => x.AuditClientRequestId).FirstOrDefault();

                    }
                }

                int auditFirmClientDetailId = 0;

                

                var auditFirmClientDetail = AutoMapping.Mapper.Map<AuditFirmClientDetail>(auditFirmClientDetailDto.AuditFirmClientDetailDto);

                if (auditFirmClientDetailDto.AuditFirmClientDetailDto.Id == 0)
                {
                    auditFirmClientDetail.AfclientUpdateUrlId = Guid.NewGuid().ToString();
                    _adatDBContext.AuditFirmClientDetails.Add(auditFirmClientDetail);
                    _adatDBContext.SaveChanges();
                }
                else
                {
                    
                    _adatDBContext.AuditFirmClientDetails.Update(AutoMapping.Mapper.Map<AuditFirmClientDetail>(auditFirmClientDetailDto.AuditFirmClientDetailDto)).Property(p => p.Id).IsModified = false;
                    if (auditFirmClientDetailDto.AuditFirmClientDetailDto.ApprovalStatusId == Constants.Pending)
                    {
                        AuditFirmClientDetailsApproval newApproval = new AuditFirmClientDetailsApproval();
                        newApproval.StatusId = auditFirmClientDetailDto.AuditFirmClientDetailDto.ApprovalStatusId;
                        newApproval.Versions = 1;
                        newApproval.AuditFirmClientDetailsId = auditFirmClientDetailDto.AuditFirmClientDetailDto.Id;
                        newApproval.ApprovalUserId = auditFirmClientDetailDto.AuditFirmClientDetailDto.LastApprovalUserId;
                        _adatDBContext.AuditFirmClientDetailsApprovals.Add(newApproval);
                        _adatDBContext.SaveChanges();

                    }
                }
                var existingAuditFirmClientDetail = _adatDBContext.AuditFirmClientDetails.Find(auditFirmClientDetailDto.AuditFirmClientDetailDto.Id);

                if (existingAuditFirmClientDetail != null)
                {
                    _adatDBContext.Entry(existingAuditFirmClientDetail).State = EntityState.Detached;

                    if (auditFirmClientDetailDto.AuditFirmClientDetailDto.ApprovalStatusId == Approval_Status.Draft && auditFirmClientDetail.AfclientUpdateUrlId == null)
                    {
                        auditFirmClientDetail.AfclientUpdateUrlId = Guid.NewGuid().ToString();
                        _adatDBContext.AuditFirmClientDetails.Update(auditFirmClientDetail);
                        _adatDBContext.SaveChanges();
                    }

                    else
                        _adatDBContext.Entry(existingAuditFirmClientDetail).Reload();
                }


                int auditFirmCLientDetailsId = auditFirmClientDetail.Id;
                if (auditFirmClientDetailDto.AuditFirmClientDetailDto.ClientDetailsSecondaryIndustries != null)
                {
                    RemoveSecondaryIndustries(auditFirmClientDetailDto.AuditFirmClientDetailDto.Id);
                    var auditfirm = _adatDBContext.AuditFirmClientDetails.FirstOrDefault(x => x.Id == auditFirmClientDetailDto.AuditFirmClientDetailDto.Id)?.Id;
                    foreach (var clientDetailsSecondary in auditFirmClientDetailDto.AuditFirmClientDetailDto.ClientDetailsSecondaryIndustries)
                    {
                        //new guid if it has to be generated on every update else has to pass the value
                        clientDetailsSecondary.AuditFirmClientDetailsId = auditFirmCLientDetailsId;
                        clientDetailsSecondary.ClientCode = auditFirmClientDetailDto.AuditFirmClientDetailDto.ClientCode;
                        clientDetailsSecondary.ClientVersionNo = auditFirmClientDetailDto.AuditFirmClientDetailDto.ClientVersionNo;
                        _adatDBContext.AuditFirmClientDetailsSecondaryIndustries
                      .Add(AutoMapping.Mapper.Map<AuditFirmClientDetailsSecondaryIndustry>(clientDetailsSecondary));
                        _adatDBContext.SaveChanges();

                    }
                    //_adatDBContext.AuditFirmClientDetailsSecondaryIndustries.AddRange(AutoMapping.Mapper.Map<List<AuditFirmClientDetailsSecondaryIndustry>>(auditFirmClientDetailDto.AuditFirmClientDetailDto.ClientDetailsSecondaryIndustries));
                }
                
                if (auditFirmClientDetailDto.EmailNotificationDto != null && !string.IsNullOrEmpty(auditFirmClientDetailDto.EmailNotificationDto.MailTo))
                {
                    // Prepare email body with dynamic content
                    var emailNotification = AutoMapping.Mapper.Map<EmailNotification>(auditFirmClientDetailDto.EmailNotificationDto);
                    emailNotification.MailBody = emailNotification.MailBody
                        .Replace(EngagementPlaceHolders.Email_RequestId, auditFirmClientDetailDto.AuditFirmClientDetailDto.AuditClientRequestId?.ToString());    
                    _adatDBContext.EmailNotifications.Add(emailNotification);
                    _adatDBContext.SaveChanges();
                }


                if (auditFirmClientDetailDto.AuditFirmClientDetailDto.ApprovalStatusId == Constants.Pending)
                {
                    //Pending means submitted
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.ACO_CreateAndUpdate_Suc, null);
                    response.ResponseMessage = response.ResponseMessage.Replace(EngagementPlaceHolders.AuditClientRequestId, auditFirmClientDetailDto.AuditFirmClientDetailDto.AuditClientRequestId.ToString());  
                }
                else
                {
                    //Draft
                    var status = _adatDBContext.MasterApprovalStatuses.FirstOrDefault(x => x.Id == auditFirmClientDetail.ApprovalStatusId)?.StatusName;
                    var auditclientreq = auditFirmClientDetail.AuditClientRequestId.ToString();
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, ToastMessagesConstants.CreateOrUpdateAuditFirmClientDetail.ACO_CreateAndUpdate_status_Suc, null);
                    response.ResponseMessage = response.ResponseMessage.Replace(EngagementPlaceHolders.Auditclientreq, auditclientreq.ToString()).Replace(EngagementPlaceHolders.Status, status);
                }

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        public APIResponseDTO<string> CreateAuditFirmClientDetailsApproval(AuditFirmClientDetailsApprovalWithEmailDto auditFirmClientDetailsApprovalDto)
        {
            var response = new APIResponseDTO<string>();
            try
            {

                AuditFirmClientDetailsApproval auditFirmClientDetailsApproval = AutoMapping.Mapper.Map<AuditFirmClientDetailsApproval>(auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval);
                var exisitingAuditFirmClientDetailsApproval = _adatDBContext.AuditFirmClientDetailsApprovals.Where(p => p.AuditFirmClientDetailsId == auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.AuditFirmClientDetailsId).OrderBy(p => p.Versions).ToList().LastOrDefault();
                if (exisitingAuditFirmClientDetailsApproval != null && exisitingAuditFirmClientDetailsApproval.Versions > 0)
                    auditFirmClientDetailsApproval.Versions = exisitingAuditFirmClientDetailsApproval.Versions + 1;
                else
                    auditFirmClientDetailsApproval.Versions = 1;

                _adatDBContext.AuditFirmClientDetailsApprovals.Add(auditFirmClientDetailsApproval);
                _adatDBContext.Entry(auditFirmClientDetailsApproval).Reload();
                _adatDBContext.SaveChanges();

                var AuditFirmClientDetails = _adatDBContext.AuditFirmClientDetails.ToList().Where(p => p.Id == auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.AuditFirmClientDetailsId).ToList().FirstOrDefault();
                bool allowSubsiteCreation = false;
                if (exisitingAuditFirmClientDetailsApproval != null)
                    auditFirmClientDetailsApproval.AuditFirmClientDetailsWorklistId = exisitingAuditFirmClientDetailsApproval.AuditFirmClientDetailsWorklistId;
                if (exisitingAuditFirmClientDetailsApproval?.AuditFirmClientDetailsWorklistId != null && exisitingAuditFirmClientDetailsApproval.AuditFirmClientDetailsWorklistId > 0)
                {
                    var auditfirmClientdetialsWorklist = _adatDBContext.AuditFirmClientDetailsWorklists.Where(x => x.Id == exisitingAuditFirmClientDetailsApproval.AuditFirmClientDetailsWorklistId).OrderBy(x => x.Id).LastOrDefault();
                    if (auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level == 2 && auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.StatusId == Constants.Approved && auditfirmClientdetialsWorklist.ClientRiskClassification == 1)
                    {

                        auditfirmClientdetialsWorklist.CurrentLevel = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level.ToString();
                        auditfirmClientdetialsWorklist.ApproverList = $"{auditfirmClientdetialsWorklist.ApprovalPartnerId},{auditfirmClientdetialsWorklist.ConcurringPartnerId}";
                        auditfirmClientdetialsWorklist.ApprovalStatusId = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.StatusId.Value;
                        auditfirmClientdetialsWorklist.ClientRiskClassification = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.RiskClassification;
                        auditfirmClientdetialsWorklist.ClientStatusId = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.ClientStatusId.Value;

                        AuditFirmClientDetails.CurrentLevel = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level.ToString();
                        AuditFirmClientDetails.ApproverList = $"{AuditFirmClientDetails.ApprovalPartnerId},{AuditFirmClientDetails.ConcurringPartnerId}";
                        AuditFirmClientDetails.ApprovalStatusId = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.StatusId.Value;
                        AuditFirmClientDetails.ClientRiskClassification = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.RiskClassification;
                        AuditFirmClientDetails.ClientVersionNo += 1;
                        AuditFirmClientDetails.ClientStatusId = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.ClientStatusId.Value;
                        _adatDBContext.AuditFirmClientDetails.Update(AuditFirmClientDetails).Property(p => p.Id).IsModified = false;
                        _adatDBContext.Entry(AuditFirmClientDetails).Reload();
                        _adatDBContext.SaveChanges();

                    }
                    else
                    {
                        if (auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.StatusId == Constants.Approved) //Approved
                        {
                            if (auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level == 3)
                            {
                                auditfirmClientdetialsWorklist.CurrentLevel = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level.ToString();
                                auditfirmClientdetialsWorklist.ApprovalStatusId = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.StatusId.Value;
                                auditfirmClientdetialsWorklist.ClientRiskClassification = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.RiskClassification;
                                auditfirmClientdetialsWorklist.ClientStatusId = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.ClientStatusId.Value;
                                AuditFirmClientDetails.CurrentLevel = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level.ToString();
                                AuditFirmClientDetails.ApprovalStatusId = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.StatusId.Value;
                                AuditFirmClientDetails.ClientRiskClassification = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.RiskClassification;
                                AuditFirmClientDetails.ClientStatusId = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.ClientStatusId.Value;
                                AuditFirmClientDetails.ClientVersionNo += 1;
                                _adatDBContext.AuditFirmClientDetails.Update(AuditFirmClientDetails).Property(p => p.Id).IsModified = false;
                                _adatDBContext.Entry(AuditFirmClientDetails).Reload();
                                _adatDBContext.SaveChanges();
                            }
                            else
                            {
                                auditfirmClientdetialsWorklist.CurrentLevel = (auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level + 1).ToString();
                                auditfirmClientdetialsWorklist.ApprovalStatusId = 1; //Pending
                                if (auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level + 1 == 2)
                                    auditfirmClientdetialsWorklist.LastApprovalUserId = auditfirmClientdetialsWorklist.ConcurringPartnerId;
                                else if (auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level + 1 == 3)
                                    auditfirmClientdetialsWorklist.LastApprovalUserId = auditfirmClientdetialsWorklist.QualityOrRiskLeaderId;
                            }
                            if (auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level == 1)
                                auditfirmClientdetialsWorklist.ApproverList = auditfirmClientdetialsWorklist.ApprovalPartnerId;
                            else if (auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level == 2)
                                auditfirmClientdetialsWorklist.ApproverList = $"{auditfirmClientdetialsWorklist.ApprovalPartnerId},{auditfirmClientdetialsWorklist.ConcurringPartnerId}";
                            else
                                auditfirmClientdetialsWorklist.ApproverList = $"{auditfirmClientdetialsWorklist.ApprovalPartnerId},{auditfirmClientdetialsWorklist.ConcurringPartnerId},{auditfirmClientdetialsWorklist.QualityOrRiskLeaderId}";
                        }
                        else
                        {
                            auditfirmClientdetialsWorklist.CurrentLevel = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level.ToString();
                            auditfirmClientdetialsWorklist.ApprovalStatusId = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.StatusId.Value;
                        }
                    }
                    _adatDBContext.AuditFirmClientDetailsWorklists.Update(auditfirmClientdetialsWorklist).Property(p => p.Id).IsModified = false;
                    _adatDBContext.SaveChanges();
                }
                else
                {
                    AuditFirmClientDetails.LastApprovalUserId = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.ApprovalUserId;
                    if (AuditFirmClientDetails != null)
                    {
                        if (auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level == 2 && auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.StatusId == Constants.Approved && AuditFirmClientDetails.ClientRiskClassification == 1)
                        {
                            AuditFirmClientDetails.CurrentLevel = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level.ToString();
                            AuditFirmClientDetails.ApproverList = $"{AuditFirmClientDetails.ApprovalPartnerId},{AuditFirmClientDetails.ConcurringPartnerId}";
                            AuditFirmClientDetails.ApprovalStatusId = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.StatusId.Value;
                            allowSubsiteCreation = true;
                        }
                        else
                        {
                            //string currentStatus = _commonRepository.GetMasterApprovalStatusByStatusId(auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.StatusId.HasValue ? auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.StatusId.Value : 0).ToLower();
                            if (auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.StatusId == Constants.Approved) //Approved
                            {
                                if (auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level == 3)
                                {
                                    AuditFirmClientDetails.CurrentLevel = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level.ToString();
                                    AuditFirmClientDetails.ApprovalStatusId = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.StatusId.Value;
                                    allowSubsiteCreation = true;
                                }
                                else
                                {
                                    allowSubsiteCreation = false;
                                    AuditFirmClientDetails.CurrentLevel = (auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level + 1).ToString();
                                    AuditFirmClientDetails.ApprovalStatusId = 1; //Pending
                                    if (auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level + 1 == 2)
                                        AuditFirmClientDetails.LastApprovalUserId = AuditFirmClientDetails.ConcurringPartnerId;
                                    else if (auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level + 1 == 3)
                                        AuditFirmClientDetails.LastApprovalUserId = AuditFirmClientDetails.QualityOrRiskLeaderId;

                                }

                                if (auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level == 1)
                                    AuditFirmClientDetails.ApproverList = AuditFirmClientDetails.ApprovalPartnerId;
                                else if (auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level == 2)
                                    AuditFirmClientDetails.ApproverList = $"{AuditFirmClientDetails.ApprovalPartnerId},{AuditFirmClientDetails.ConcurringPartnerId}";
                                else
                                    AuditFirmClientDetails.ApproverList = $"{AuditFirmClientDetails.ApprovalPartnerId},{AuditFirmClientDetails.ConcurringPartnerId},{AuditFirmClientDetails.QualityOrRiskLeaderId}";

                            }
                            else
                            {
                                AuditFirmClientDetails.CurrentLevel = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.Level.ToString();
                                AuditFirmClientDetails.ApprovalStatusId = auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.StatusId.Value;
                                allowSubsiteCreation = false;
                            }
                        }
                        _adatDBContext.AuditFirmClientDetails.Update(AuditFirmClientDetails);
                        //_adatDBContext.Entry(AuditFirmClientDetails).Reload();
                        _adatDBContext.SaveChanges();
                    }
                    AuditFirmClientDetailsWorklist newWorklist = AutoMapping.Mapper.Map<AuditFirmClientDetailsWorklist>(AuditFirmClientDetails);
                    newWorklist.Id = 0;
                    newWorklist.AuditFirmClientId = AuditFirmClientDetails.Id;
                    _adatDBContext.AuditFirmClientDetailsWorklists.Add(newWorklist);
                    _adatDBContext.SaveChanges();
                }

                if (auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.StatusId == Constants.Approved && allowSubsiteCreation)
                {
                    var auditFirmClientDetails = _adatDBContext.AuditFirmClientDetails.Where(p => p.Id == AuditFirmClientDetails.Id).FirstOrDefault();
                    AuditFirmClientSiteCreationReq siteInfo = new AuditFirmClientSiteCreationReq();
                    siteInfo.ClientName = auditFirmClientDetails.ClientOrganizationName;
                    siteInfo.ClientCode = auditFirmClientDetails.AuditClientRequestId.ToString();

                    //To be changed
                    var auditFirmDetailsByClientId = _adatDBContext.AuditFirmDetails.Where(p => p.Id == auditFirmClientDetails.FirmDetailsId).FirstOrDefault();
                    //var auditFirmRequestByRegNum = _adatDBContext.AuditFirmRequests.Where(p => p.FirmRegistrationNumber == auditFirmDetailsByClientId.FirmRegistrationNumber).FirstOrDefault();
                    siteInfo.SiteUrl = $"{_appSettings.SPBaseUrl}/sites/{auditFirmDetailsByClientId.FirmCode}"; //auditFirmRequestByRegNum.AuditFirmRequestId
                    //var resp = sharePointHelper.CreateAuditFirmSiteURL(JsonConvert.SerializeObject(siteInfo), "Client");
                    //if (!resp.ToLower().StartsWith("success"))
                    //{
                    //    response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, null);
                    //}
                    //else
                    //{
                    //    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.ACO_Cretae_App_Suc, null);
                    //}
                    //response.Result = resp;
                    //return response;

                    RealtimeRequest realtimeRequest = new RealtimeRequest();
                    realtimeRequest.RequestId = AuditFirmClientDetails.Id;
                    realtimeRequest.CreatedTime = DateTime.UtcNow;
                    realtimeRequest.ModifiedTime = DateTime.UtcNow;
                    realtimeRequest.Status = StatusConstants.NewState;
                    realtimeRequest.RequestType = RealTimeRequetsTypeConstants.AFCO;
                    _adatDBContext.RealtimeRequests.Add(realtimeRequest);
                    _adatDBContext.SaveChanges();

                }

                // return MessageConstant.CreateAuditFirmClientApprovalSuccess;
                if (auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.StatusId == Approval_Status.Approved)
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, ToastMessagesConstants.CreateAuditFirmClientDetailsApproval.ACO_Cretae_App_Suc, null);
                else if (auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.StatusId == Approval_Status.SentBack)
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, ToastMessagesConstants.CreateOrUpdateAuditFirmClientDetail.ACO_Cretae_App_SentBack_Suc, null);
                else if (auditFirmClientDetailsApprovalDto.AuditFirmClientDetailsWithApproval.StatusId == Approval_Status.Cancelled)
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, ToastMessagesConstants.CreateOrUpdateAuditFirmClientDetail.ACO_Cretae_App_Cancel_Suc, null);

                _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(auditFirmClientDetailsApprovalDto.EmailNotificationDto));
                _adatDBContext.SaveChanges();

            }
            catch (Exception ex)
            {
                //_aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                //throw;
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);

            }
            return response;
        }

        public string CreateAuditFirmClientDetailsSecondaryIndustries(AuditFirmClientDetailsSecondaryIndustriesDto auditFirmClientDetailsSecondaryDto)
        {
            try
            {
                _adatDBContext.AuditFirmClientDetailsSecondaryIndustries.Add(AutoMapping.Mapper.Map<AuditFirmClientDetailsSecondaryIndustry>(auditFirmClientDetailsSecondaryDto));
                _adatDBContext.SaveChanges();
                return MessageConstant.CreateAuditFirmClientDetailsSecondaryIndustriesSuccess;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        public string CreateMasterAuditFirmClientStatus(MasterAuditFirmClientStatus masterAuditFirmClientStatus)
        {
            try
            {
                _adatDBContext.MasterAuditFirmClientStatuses.Add(masterAuditFirmClientStatus);
                _adatDBContext.SaveChanges();
                return MessageConstant.CreateMasterAuditFirmClientStatusSuccess;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }
        public APIResponseDTO<string> UpdateAuditFirmClientDetails(AuditFirmClientDetailsWithApproval auditFirmClientDetailsWithApproval)
        {
            var response = new APIResponseDTO<string>();
            try
            {

                if (auditFirmClientDetailsWithApproval.AuditFirmClientDetailDto != null && auditFirmClientDetailsWithApproval.AuditFirmClientDetailDto.Id != 0)
                {
                    var exitingAuditFirmClientDetails = _adatDBContext.AuditFirmClientDetails.Where(p => p.Id == auditFirmClientDetailsWithApproval.AuditFirmClientDetailDto.Id).FirstOrDefault();
                    if (auditFirmClientDetailsWithApproval.AuditFirmClientDetailDto.ApprovalStatusId == Constants.Pending)
                    {
                        if (exitingAuditFirmClientDetails.ApprovalStatusId == Constants.Pending)
                        {
                            response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, Constants.ACO_Update_Pend_Fail, null);
                            return response;
                            // return "Audit Firm Client details already in pending status";
                        }
                    }


                }
                var auditFirmCLientDetails = AutoMapping.Mapper.Map<AuditFirmClientDetail>(auditFirmClientDetailsWithApproval.AuditFirmClientDetailDto);
                _adatDBContext.AuditFirmClientDetails.Update(auditFirmCLientDetails).Property(p => p.Id).IsModified = false;
                _adatDBContext.AuditFirmClientDetailsApprovals.Update(AutoMapping.Mapper.Map<AuditFirmClientDetailsApproval>(auditFirmClientDetailsWithApproval.AuditFirmClientDetailsApprovalDto));
                _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(auditFirmClientDetailsWithApproval.EmailNotificationDto));
                _adatDBContext.SaveChanges();

                int auditFirmClientDetailsId = auditFirmCLientDetails.Id;
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.ACO_Update_Suc, null);

                // return MessageConstant.UpdateAuditFirmClientDetailsSuccess;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);

                // _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);

            }
            return response;
        }
        public string UpdateMasterAuditFirmClientStatus(MasterAuditFirmClientStatus masterAuditFirmClientStatus)
        {

            try
            {
                if (masterAuditFirmClientStatus != null)
                {
                    _adatDBContext.MasterAuditFirmClientStatuses.Update(masterAuditFirmClientStatus);
                    _adatDBContext.SaveChanges();
                    return MessageConstant.UpdateMasterAuditFirmClientStatusSuccess;
                }
                else
                {
                    return MessageConstant.UpdateMasterAuditFirmClientStatusFailure;
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }
        public List<AuditFirmClientDetailDto> GetAllAuditFirmClientDetail()
        {
            try
            {
                return AutoMapping.Mapper.Map<List<AuditFirmClientDetailDto>>(_adatDBContext.AuditFirmClientDetails.ToList());

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        public List<AuditFirmClientDetailsSecondaryIndustriesDto> GetAllAuditFirmClientDetailsSecondaryIndustries()
        {
            try
            {
                return AutoMapping.Mapper.Map<List<AuditFirmClientDetailsSecondaryIndustriesDto>>(_adatDBContext.AuditFirmClientDetailsSecondaryIndustries.ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public APIResponseDTO<List<MasterAuditFirmClientStatus>> GetAllAuditFirmClientStatus()
        {
            var response = new APIResponseDTO<List<MasterAuditFirmClientStatus>>();
            try
            {
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = _adatDBContext.MasterAuditFirmClientStatuses.ToList();
                // return _adatDBContext.MasterAuditFirmClientStatuses.ToList();
            }
            catch (Exception ex)
            {
                //_aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                //throw;

                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);

            }
            return response;
        }

        public List<AuditFirmClientDetailsSecondaryIndustriesDto> GetAllAuditFirmClientDetailsSecondaryIndustriesByAuditFirmClientDetailsId(int AuditFirmClientDetailsId)
        {
            try
            {
                return AutoMapping.Mapper.Map<List<AuditFirmClientDetailsSecondaryIndustriesDto>>(_adatDBContext.AuditFirmClientDetailsSecondaryIndustries.ToList().Where(p => p.AuditFirmClientDetailsId == AuditFirmClientDetailsId).ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public List<AuditFirmClientDetailsSecondaryIndustriesDto> GetAllAuditFirmClientDetailsSecondaryIndustriesBySecIndustryId(int SecIndustryId)
        {
            try
            {
                return AutoMapping.Mapper.Map<List<AuditFirmClientDetailsSecondaryIndustriesDto>>(_adatDBContext.AuditFirmClientDetailsSecondaryIndustries.ToList().Where(p => p.SecIndustryId == SecIndustryId).ToList());
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public APIResponseDTO<AuditFirmClientDetailsWithApprovalList> GetAuditFirmClientDetailByUrlId(string UrlId)
        {
            var response = new APIResponseDTO<AuditFirmClientDetailsWithApprovalList>();
            try
            {
                AuditFirmClientDetailsWithApprovalList auditFirmClientDetailsWithApprovalList = new AuditFirmClientDetailsWithApprovalList();
                if (!string.IsNullOrEmpty(UrlId))
                {

                    auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto = AutoMapping.Mapper.Map<AuditFirmClientDetailDto>(_adatDBContext.AuditFirmClientDetails.Where(p => p.AfclientUpdateUrlId == UrlId).ToList().FirstOrDefault());
                    if (auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto != null)
                    {
                        auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ClientDetailsSecondaryIndustries = new List<AuditFirmClientDetailsSecondaryIndustriesDto>();
                        auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ClientDetailsSecondaryIndustries.AddRange(AutoMapping.Mapper.Map<List<AuditFirmClientDetailsSecondaryIndustriesDto>>(_adatDBContext.AuditFirmClientDetailsSecondaryIndustries.ToList().Where(s => s.AuditFirmClientDetailsId == auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.Id).ToList()));
                    }
                    var AuditFirmClientDetailsApprovalDto = AutoMapping.Mapper.Map<List<AuditFirmClientDetailsApprovalDto>>(_adatDBContext.AuditFirmClientDetailsApprovals.ToList().Where(p => p.AuditFirmClientDetailsId == auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.Id).OrderBy(prop => prop.Versions).ToList());
                    if (AuditFirmClientDetailsApprovalDto != null && AuditFirmClientDetailsApprovalDto.Count() > 0)
                    {
                        auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsApprovalDtos = new List<AuditFirmClientDetailsApprovalDto>();
                        //if (AuditFirmClientDetailsApprovalDto.Count() == 1)
                        //    auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsApprovalDtos.Add(AuditFirmClientDetailsApprovalDto[0]);
                        //else
                        auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsApprovalDtos.AddRange(AuditFirmClientDetailsApprovalDto);
                    }
                }
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = auditFirmClientDetailsWithApprovalList;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);

                //_aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);

            }
            return response;
        }


        //public APIResponseDTO<AuditFirmClientDetailsWithApprovalList> GetAuditFirmClientDetailByClientCode(int ClientCode)
        //{
        //    var response = new APIResponseDTO<AuditFirmClientDetailsWithApprovalList>();
        //    try
        //    {
        //        AuditFirmClientDetailsWithApprovalList auditFirmClientDetailsWithApprovalList = new AuditFirmClientDetailsWithApprovalList();
        //        if (ClientCode > 100000) //!string.IsNullOrEmpty(ClientCode))
        //        {
        //            var clientworklist = _adatDBContext.AuditFirmClientDetailsWorklists.Where(x => x.ClientCode == ClientCode).OrderBy(x => x.ClientVersionNo).LastOrDefault();

        //            if (clientworklist != null)
        //            {
        //                auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto = AutoMapping.Mapper.Map<AuditFirmClientDetailDto>(_adatDBContext.AuditFirmClientDetailsWorklists.Where(p => p.ClientCode == ClientCode).ToList().FirstOrDefault());
        //                auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ApprovalPartner = _userOnBoardRepository.GetUserDetailsByUserMailId(auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ApprovalPartnerId, auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.FirmDetailsId);
        //                auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ConcurringPartner = _userOnBoardRepository.GetUserDetailsByUserMailId(auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ConcurringPartnerId, auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.FirmDetailsId);
        //                auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.QualityOrRiskLeader = _userOnBoardRepository.GetUserDetailsByUserMailId(auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.QualityOrRiskLeaderId, auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.FirmDetailsId);
        //                if (auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ApprovalStatusId == Constants.Approvalstatus_Approved)
        //                {
        //                    auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.isApprover = true;
        //                }
        //            }
        //            else
        //            {
        //                auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto = AutoMapping.Mapper.Map<AuditFirmClientDetailDto>(_adatDBContext.AuditFirmClientDetails.Where(p => p.ClientCode == ClientCode).ToList().FirstOrDefault());
        //                auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ApprovalPartner = _userOnBoardRepository.GetUserDetailsByUserMailId(auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ApprovalPartnerId, auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.FirmDetailsId);
        //                auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ConcurringPartner = _userOnBoardRepository.GetUserDetailsByUserMailId(auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ConcurringPartnerId, auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.FirmDetailsId);
        //                auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.QualityOrRiskLeader = _userOnBoardRepository.GetUserDetailsByUserMailId(auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.QualityOrRiskLeaderId, auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.FirmDetailsId);
        //                if (auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ApprovalStatusId == Constants.Approvalstatus_Approved)
        //                {
        //                    auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.isApprover = true;
        //                }
        //            }
        //            if (auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto != null)
        //            {
        //                auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ClientDetailsSecondaryIndustries = new List<AuditFirmClientDetailsSecondaryIndustriesDto>();
        //                auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ClientDetailsSecondaryIndustries.AddRange(AutoMapping.Mapper.Map<List<AuditFirmClientDetailsSecondaryIndustriesDto>>(_adatDBContext.AuditFirmClientDetailsSecondaryIndustries.ToList().Where(s => s.AuditFirmClientDetailsId == auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.Id).ToList()));
        //                if (auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ClientDetailsSecondaryIndustries != null && auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ClientDetailsSecondaryIndustries.Count > 0)
        //                {
        //                    foreach (var item in auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ClientDetailsSecondaryIndustries)
        //                    {
        //                        item.SecName = _adatDBContext.MasterIndustries.Where(x => x.Id == item.SecIndustryId).FirstOrDefault()?.Name;
        //                    }
        //                }

        //            }
        //            var AuditFirmClientDetailsApprovalDto = AutoMapping.Mapper.Map<List<AuditFirmClientDetailsApprovalDto>>(_adatDBContext.AuditFirmClientDetailsApprovals.ToList().Where(p => p.AuditFirmClientDetailsId == auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.Id).OrderBy(prop => prop.Versions).ToList());
        //            if (AuditFirmClientDetailsApprovalDto != null && AuditFirmClientDetailsApprovalDto.Count() > 0)
        //            {
        //                auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsApprovalDtos = new List<AuditFirmClientDetailsApprovalDto>();
        //                //if (AuditFirmClientDetailsApprovalDto.Count() == 1)
        //                //    auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsApprovalDtos.Add(AuditFirmClientDetailsApprovalDto[0]);
        //                //else
        //                auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsApprovalDtos.AddRange(AuditFirmClientDetailsApprovalDto);
        //            }
        //        }
        //        response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
        //        response.Result = auditFirmClientDetailsWithApprovalList;
        //        //return auditFirmClientDetailsWithApprovalList;
        //    }
        //    catch (Exception ex)
        //    {
        //        //_aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
        //        //throw;

        //        _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
        //        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);

        //    }
        //    return response;
        //}


        public APIResponseDTO<AuditFirmClientDetailsWithWorkFlowApprovalList> GetAuditFirmClientDetailByClientCode(int ClientCode)
        {
            var response = new APIResponseDTO<AuditFirmClientDetailsWithWorkFlowApprovalList>();
            try
            {
                AuditFirmClientDetailsWithWorkFlowApprovalList auditFirmClientDetailsWithApprovalList = new AuditFirmClientDetailsWithWorkFlowApprovalList();
                if (ClientCode > 100000) //!string.IsNullOrEmpty(ClientCode))
                {
                    var clientworklist = _adatDBContext.AuditFirmClientDetailsWorklists.Where(x => x.ClientCode == ClientCode).OrderBy(x => x.ClientVersionNo).LastOrDefault();

                    if (clientworklist != null)
                    {
                        //Get the worklist entry - This will hav last updates made in UI
                        auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsWorklistDto = AutoMapping.Mapper.Map<AuditFirmClientDetailDto>(_adatDBContext.AuditFirmClientDetailsWorklists.Where(p => p.ClientCode == ClientCode).ToList().OrderBy(x => x.Id).LastOrDefault());
                        auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsWorklistDto.ApprovalPartner = _userOnBoardRepository.GetUserDetailsByUserMailId(auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsWorklistDto.ApprovalPartnerId, auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsWorklistDto.FirmDetailsId);
                        auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsWorklistDto.ConcurringPartner = _userOnBoardRepository.GetUserDetailsByUserMailId(auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsWorklistDto.ConcurringPartnerId, auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsWorklistDto.FirmDetailsId);
                        auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsWorklistDto.QualityOrRiskLeader = _userOnBoardRepository.GetUserDetailsByUserMailId(auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsWorklistDto.QualityOrRiskLeaderId, auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsWorklistDto.FirmDetailsId);
                        if (auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsWorklistDto.ApprovalStatusId == Approval_Status.Approved)
                            auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsWorklistDto.isApprover = true;

                    }

                    //Get the client details entry - When not approved,this will hav last data before approval.After approval clientdetails and worklist will have same data
                    auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto = AutoMapping.Mapper.Map<AuditFirmClientDetailDto>(_adatDBContext.AuditFirmClientDetails.Where(p => p.ClientCode == ClientCode).ToList().FirstOrDefault());
                    auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ApprovalPartner = _userOnBoardRepository.GetUserDetailsByUserMailId(auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ApprovalPartnerId, auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.FirmDetailsId);
                    auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ConcurringPartner = _userOnBoardRepository.GetUserDetailsByUserMailId(auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ConcurringPartnerId, auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.FirmDetailsId);
                    auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.QualityOrRiskLeader = _userOnBoardRepository.GetUserDetailsByUserMailId(auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.QualityOrRiskLeaderId, auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.FirmDetailsId);
                    if (auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ApprovalStatusId == Approval_Status.Approved)
                        auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.isApprover = true;


                    if (auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto != null)
                    {
                        auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ClientDetailsSecondaryIndustries = new List<AuditFirmClientDetailsSecondaryIndustriesDto>();
                        auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ClientDetailsSecondaryIndustries.AddRange(AutoMapping.Mapper.Map<List<AuditFirmClientDetailsSecondaryIndustriesDto>>(_adatDBContext.AuditFirmClientDetailsSecondaryIndustries.ToList().Where(s => s.AuditFirmClientDetailsId == auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.Id).ToList()));
                        if (auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ClientDetailsSecondaryIndustries != null && auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ClientDetailsSecondaryIndustries.Count > 0)
                            foreach (var item in auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.ClientDetailsSecondaryIndustries)
                                item.SecName = _adatDBContext.MasterIndustries.Where(x => x.Id == item.SecIndustryId).FirstOrDefault()?.Name;

                    }

                    if (auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsWorklistDto != null)
                    {
                        auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsWorklistDto.ClientDetailsSecondaryIndustries = new List<AuditFirmClientDetailsSecondaryIndustriesDto>();
                        auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsWorklistDto.ClientDetailsSecondaryIndustries.AddRange(AutoMapping.Mapper.Map<List<AuditFirmClientDetailsSecondaryIndustriesDto>>(_adatDBContext.AuditFirmClientDetailsSecondaryIndustries.ToList().Where(s => s.AuditFirmClientDetailsId == auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsWorklistDto.Id).ToList()));
                        if (auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsWorklistDto.ClientDetailsSecondaryIndustries != null && auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsWorklistDto.ClientDetailsSecondaryIndustries.Count > 0)
                            foreach (var item in auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsWorklistDto.ClientDetailsSecondaryIndustries)
                                item.SecName = _adatDBContext.MasterIndustries.FirstOrDefault(x => x.Id == item.SecIndustryId)?.Name;

                    }
                    var AuditFirmClientDetailsApprovalDto = AutoMapping.Mapper.Map<List<AuditFirmClientDetailsApprovalDto>>(_adatDBContext.AuditFirmClientDetailsApprovals.ToList().Where(p => p.AuditFirmClientDetailsId == auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailDto.Id).OrderBy(prop => prop.Id).ToList());
                    if (AuditFirmClientDetailsApprovalDto != null && AuditFirmClientDetailsApprovalDto.Count() > 0)
                    {
                        auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsApprovalDtos = new List<AuditFirmClientDetailsApprovalDto>();
                        //if (AuditFirmClientDetailsApprovalDto.Count() == 1)
                        //    auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsApprovalDtos.Add(AuditFirmClientDetailsApprovalDto[0]);
                        //else
                        auditFirmClientDetailsWithApprovalList.AuditFirmClientDetailsApprovalDtos.AddRange(AuditFirmClientDetailsApprovalDto);
                    }
                }
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = auditFirmClientDetailsWithApprovalList;
                //return auditFirmClientDetailsWithApprovalList;
            }
            catch (Exception ex)
            {
                //_aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                //throw;
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);

            }
            return response;
        }
        public List<AuditFirmClientDetailDto> GetAuditFirmClientDetailByFirmRegistrationNumber(string FirmRegistrationNumber)
        {
            try
            {
                List<AuditFirmClientDetailDto> auditFirmClientDetailDtos = new List<AuditFirmClientDetailDto>();
                if (!string.IsNullOrEmpty(FirmRegistrationNumber))
                {
                    auditFirmClientDetailDtos = AutoMapping.Mapper.Map<List<AuditFirmClientDetailDto>>(_adatDBContext.AuditFirmClientDetails.ToList().Where(p => !string.IsNullOrEmpty(p.FirmRegistrationNumber) && p.FirmRegistrationNumber.ToLower() == FirmRegistrationNumber.ToLower())).ToList();
                    if (auditFirmClientDetailDtos.Count() > 0)
                    {
                        auditFirmClientDetailDtos.ForEach(p =>
                        {
                            p.ClientDetailsSecondaryIndustries = new List<AuditFirmClientDetailsSecondaryIndustriesDto>();
                            p.ClientDetailsSecondaryIndustries.AddRange(AutoMapping.Mapper.Map<List<AuditFirmClientDetailsSecondaryIndustriesDto>>(_adatDBContext.AuditFirmClientDetailsSecondaryIndustries.ToList().Where(s => s.AuditFirmClientDetailsId == p.Id).ToList()));
                        });

                    }
                }
                return auditFirmClientDetailDtos;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<AuditFirmClientDetailDto> GetAuditFirmClientDetailByApprovalStatusId(int ApprovalStatusId)
        {
            try
            {
                List<AuditFirmClientDetailDto> auditFirmClientDetailDtos = new List<AuditFirmClientDetailDto>();
                if (ApprovalStatusId != null && ApprovalStatusId != 0)
                {
                    auditFirmClientDetailDtos = AutoMapping.Mapper.Map<List<AuditFirmClientDetailDto>>(_adatDBContext.AuditFirmClientDetails.ToList().Where(p => p.ApprovalStatusId == ApprovalStatusId)).ToList();
                    if (auditFirmClientDetailDtos.Count() > 0)
                    {
                        auditFirmClientDetailDtos.ForEach(p =>
                        {
                            p.ClientDetailsSecondaryIndustries = new List<AuditFirmClientDetailsSecondaryIndustriesDto>();
                            p.ClientDetailsSecondaryIndustries.AddRange(AutoMapping.Mapper.Map<List<AuditFirmClientDetailsSecondaryIndustriesDto>>(_adatDBContext.AuditFirmClientDetailsSecondaryIndustries.ToList().Where(s => s.AuditFirmClientDetailsId == p.Id).ToList()));
                        });

                    }
                }
                return auditFirmClientDetailDtos;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<AuditFirmClientDetailDto> GetAuditFirmClientDetailByClientStatusId(int ClientStatusId)
        {
            try
            {
                List<AuditFirmClientDetailDto> auditFirmClientDetailDtos = new List<AuditFirmClientDetailDto>();
                if (ClientStatusId != null && ClientStatusId != 0)
                {

                    auditFirmClientDetailDtos = AutoMapping.Mapper.Map<List<AuditFirmClientDetailDto>>(_adatDBContext.AuditFirmClientDetails.ToList().Where(p => p.ClientStatusId == ClientStatusId)).ToList();
                    if (auditFirmClientDetailDtos.Count() > 0)
                    {
                        auditFirmClientDetailDtos.ForEach(p =>
                        {
                            p.ClientDetailsSecondaryIndustries = new List<AuditFirmClientDetailsSecondaryIndustriesDto>();
                            p.ClientDetailsSecondaryIndustries.AddRange(AutoMapping.Mapper.Map<List<AuditFirmClientDetailsSecondaryIndustriesDto>>(_adatDBContext.AuditFirmClientDetailsSecondaryIndustries.ToList().Where(s => s.AuditFirmClientDetailsId == p.Id).ToList()));
                        });

                    }
                }
                return auditFirmClientDetailDtos;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public APIResponseDTO<List<AuditFirmClientDetailDto>> GetClientDetailsByAuditFirmDetailsId(int AuditFirmDetailsId)
        {
            var response = new APIResponseDTO<List<AuditFirmClientDetailDto>>();
            try
            {
                List<AuditFirmClientDetailDto> auditFirmClientDetailDtos = new List<AuditFirmClientDetailDto>();
                if (AuditFirmDetailsId != 0)
                {
                    var auditclientdetails = _adatDBContext.AuditFirmClientDetails.Where(p => p.FirmDetailsId != null && p.FirmDetailsId == AuditFirmDetailsId && p.ApprovalStatusId == Constants.Approved).ToList();
                    if (auditclientdetails != null)
                        auditFirmClientDetailDtos = AutoMapping.Mapper.Map<List<AuditFirmClientDetailDto>>(auditclientdetails);

                    if (auditFirmClientDetailDtos != null && auditFirmClientDetailDtos.Count() > 0)
                    {
                        var masterIndustry = _adatDBContext.MasterIndustries.Select(x => new { Name = x.Name, Id = x.Id }).ToList(); 
                        var userPrivilages = _adatDBContext.UserPrivileges.Where(x => x.RequestId == auditFirmClientDetailDtos.FirstOrDefault().FirmDetailsId).Select(x => new { UserId = x.UserId, UserName = x.UserName }).ToList();
                       
                        auditFirmClientDetailDtos.ForEach(p =>
                        {
                            p.PrimaryIndustryName =  masterIndustry.FirstOrDefault(x => x.Id == p.PrimaryIndustryOfClientId)?.Name;
                            p.ClientDetailsSecondaryIndustries = 
                            new List<AuditFirmClientDetailsSecondaryIndustriesDto>();
                            p.ClientDetailsSecondaryIndustries.AddRange(AutoMapping.Mapper.Map<List<AuditFirmClientDetailsSecondaryIndustriesDto>>(_adatDBContext.AuditFirmClientDetailsSecondaryIndustries.ToList().Where(s => s.AuditFirmClientDetailsId == p.Id).ToList()));
                            if (p.ClientDetailsSecondaryIndustries != null && p.ClientDetailsSecondaryIndustries.Count > 0)
                                foreach (var item in p.ClientDetailsSecondaryIndustries)
                                    item.SecName = masterIndustry.Where(x => x.Id == item.SecIndustryId).FirstOrDefault()?.Name;

                            p.QualityOrRiskLeader = userPrivilages
                               .Where(u => u.UserId == p.QualityOrRiskLeaderId)
                               .Select(u => new UserPrivilegesDto
                               {
                                   UserName = u.UserName
                               }).FirstOrDefault();

                            p.ApprovalPartner = userPrivilages
                               .Where(u => u.UserId == p.ApprovalPartnerId)
                               .Select(u => new UserPrivilegesDto
                               {
                                   UserName = u.UserName
                               }).FirstOrDefault();


                            p.ConcurringPartner = userPrivilages
                                .Where(u => u.UserId == p.ConcurringPartnerId)
                                .Select(u => new UserPrivilegesDto
                                {
                                    UserName = u.UserName
                                })
                                .FirstOrDefault();
                        });
                    }
                }
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = auditFirmClientDetailDtos;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);

                // _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);

            }
            return response;
        }

      
        public APIResponseDTO<int> GenerateClientCodeForAFClient()
        {
            var Apiresponse = new APIResponseDTO<int>();
            try
            {
                var auditFirmClientDetail = _adatDBContext.AuditFirmClientDetails.OrderBy(p => p.ClientCode).LastOrDefault();
                int response = 0;
                if (auditFirmClientDetail != null)
                {
                    Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                    Apiresponse.Result = (auditFirmClientDetail.ClientCode + 1).Value;
                    //response = (int)(auditFirmClientDetail.ClientCode + 1);
                }
                else
                {
                    Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                    Apiresponse.Result = 100001;
                    // response = 100001;
                }

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, ex.Message);
                //_aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);

            }
            return Apiresponse;
        }

        public APIResponseDTO<bool> ValidateClientAcronym(string ClientAcronym, int FirmDetailsId, int Id)
        {
            var response = new APIResponseDTO<bool>();
            
            try
            {
                var acronymList = _adatDBContext.AuditFirmClientDetails
                    .Where(p => p.FirmDetailsId == FirmDetailsId && p.Id != Id)
                    .Select(p => p.ClientAcronym)
                    .ToList();

                if (acronymList != null && acronymList.Count > 0)
                {
                    if (acronymList.Contains(ClientAcronym))
                    {
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                        response.Result = true;
                    }
                    else
                    {
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                        response.Result = false;
                    }
                }
                else
                {
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                    response.Result = false;
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }

            return response;
        }


        //public string CreateOrUpdateAuditClientOnBoardingRequest(AuditClientOnboardingDto auditClientOnboarding)
        //{
        //    try
        //    {
        //        if (auditClientOnboarding != null)
        //        {
        //            AuditClientOnboarding auditClient = _adatdevDbContext.AuditClientOnboardings.Where(o => o.FirmRegisterNo == auditClientOnboarding.FirmRegisterNo).FirstOrDefault();

        //            if (auditClient == null)
        //            {
        //                var auditClientOnBoardingLocal = AutoMapping.Mapper.Map<AuditClientOnboarding>(_adatdevDbContext.AuditClientOnboardings);
        //                _adatdevDbContext.AuditClientOnboardings.Add(auditClientOnBoardingLocal);
        //            }
        //            else
        //            {
        //                var auditClientOnBoardingLocal = AutoMapping.Mapper.Map<AuditClientOnboarding>(_adatdevDbContext.AuditClientOnboardings);
        //                _adatdevDbContext.AuditClientOnboardings.Update(auditClientOnBoardingLocal);
        //            }
        //            _adatdevDbContext.SaveChanges();
        //            return "AuditClientOnBoarding Created Successfully.";
        //        }
        //        else
        //        {
        //            return "AuditClientOnBoarding Creation Failed";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}

        //public List<AuditClientOnboarding> GetAuditClientOnBoardingRequest()
        //{
        //    try
        //    {
        //        return (_adatdevDbContext.AuditClientOnboardings.ToList());

        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        //public AuditClientOnboarding GetAuditClientOnBoardingRequestById(int Id)
        //{
        //    try
        //    {
        //        return _adatdevDbContext.AuditClientOnboardings.Where(p => p.Id == Id).ToList().FirstOrDefault();

        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        //public void DeleteAuditClientOnBoardingRequest(int Id)
        //{
        //    try
        //    {
        //        var auditClientOnboarding = _adatdevDbContext.AuditClientOnboardings.Where(p => p.Id == Id).ToList().FirstOrDefault();
        //        _adatdevDbContext.AuditClientOnboardings.Remove(auditClientOnboarding);
        //        _adatdevDbContext.SaveChanges(true);
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        //public string CreateAuditClientOnBoardingRequestApprovals(AuditClientOnboardingApprovalDto auditClientOnboardingApprovalDto)
        //{
        //    try
        //    {
        //        if (auditClientOnboardingApprovalDto != null)
        //        {
        //            var auditClientOnboardingApprovalDtoLocal = AutoMapping.Mapper.Map<AuditClientOnboardingApproval>(auditClientOnboardingApprovalDto);
        //            _adatdevDbContext.AuditClientOnboardingApprovals.Add(auditClientOnboardingApprovalDtoLocal);
        //            _adatdevDbContext.SaveChanges();
        //            return "AuditClientOnBoardingApproval Created Successfully.";
        //        }
        //        else
        //            return "Info is not sufficient to create AuditClientOnBoardingApproval.";
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}




        public APIResponseDTO<AuditFirmClientDetailsByEngagementDetailsIdDto> GetAuditFirmClientDetailsByEngagementDetailsId(int EngagementDetailId)
        {
            var response = new APIResponseDTO<AuditFirmClientDetailsByEngagementDetailsIdDto>();
            var auditFirmClientDetailsByEngagementDetailsIdDto = new AuditFirmClientDetailsByEngagementDetailsIdDto();

            try
            {

                var clientIdbyengDetails = _adatDBContext.EngagementDetails.FirstOrDefault(x => x.Id == EngagementDetailId)?.AuditFirmClientDetailsId;
                var clientDetails = _adatDBContext.AuditFirmClientDetails.FirstOrDefault(x => x.Id == clientIdbyengDetails);
                var listedTypeId = _adatDBContext.MasterListedTypes.FirstOrDefault(x => x.Id == clientDetails.ListedTypeId)?.Type;
                var companyTypeId = _adatDBContext.MasterCompanyTypes.FirstOrDefault(x => x.Id == clientDetails.CompanyTypeId)?.Type;
                var secondaryId = _adatDBContext.AuditFirmClientDetailsSecondaryIndustries.FirstOrDefault(x => x.Id == clientIdbyengDetails)?.SecIndustryId;
                var primaryId = _adatDBContext.MasterIndustries.FirstOrDefault(x => x.Id == clientDetails.PrimaryIndustryOfClientId)?.Name;
                var seconId = _adatDBContext.MasterIndustries.FirstOrDefault(x => x.Id == secondaryId)?.Name;
                var appointmentStatus = _adatDBContext.MasterClientAppointmentStatuses.FirstOrDefault(x => x.Id == clientDetails.ClientAppoinmentStatus)?.Name;
                var status = _adatDBContext.MasterApprovalStatuses.FirstOrDefault(x => x.Id == clientDetails.ApprovalStatusId)?.StatusName;
                var clientStatusId = _adatDBContext.MasterAuditFirmClientStatuses.FirstOrDefault(x => x.Id == clientDetails.ClientStatusId)?.StatusName;
                var riskClass = _adatDBContext.MasterRiskClassifications.FirstOrDefault(x => x.Id == clientDetails.ClientRiskClassification)?.Risk;
                var approvalId = _adatDBContext.UserPrivileges.FirstOrDefault(x => x.UserId == clientDetails.ApprovalPartnerId)?.UserName;
                var concurrentId = _adatDBContext.UserPrivileges.FirstOrDefault(x => x.UserId == clientDetails.ConcurringPartnerId)?.UserName;
                var qualityid = _adatDBContext.UserPrivileges.FirstOrDefault(x => x.UserId == clientDetails.QualityOrRiskLeaderId)?.UserName;
                var parentengagamentId = _adatDBContext.EngagementDetails.FirstOrDefault(x => x.Id == EngagementDetailId)?.ParentEngagementId;
                auditFirmClientDetailsByEngagementDetailsIdDto = AutoMapping.Mapper.Map<AuditFirmClientDetailsByEngagementDetailsIdDto>(clientDetails);
                auditFirmClientDetailsByEngagementDetailsIdDto.ListedTypeId = listedTypeId;
                auditFirmClientDetailsByEngagementDetailsIdDto.CompanyTypeId = companyTypeId;
                auditFirmClientDetailsByEngagementDetailsIdDto.SecondaryIndustryOfClientId = seconId;
                auditFirmClientDetailsByEngagementDetailsIdDto.PrimaryIndustryOfClientId = primaryId;
                auditFirmClientDetailsByEngagementDetailsIdDto.ClientAppoinmentStatus = appointmentStatus;
                auditFirmClientDetailsByEngagementDetailsIdDto.ClientRiskClassification = riskClass;
                auditFirmClientDetailsByEngagementDetailsIdDto.ApprovalStatusId = status;
                auditFirmClientDetailsByEngagementDetailsIdDto.ClientStatusId = clientStatusId;
                auditFirmClientDetailsByEngagementDetailsIdDto.ApprovalPartnerId = approvalId;
                auditFirmClientDetailsByEngagementDetailsIdDto.ConcurringPartnerId = concurrentId;
                auditFirmClientDetailsByEngagementDetailsIdDto.QualityOrRiskLeaderId = qualityid;
                auditFirmClientDetailsByEngagementDetailsIdDto.ParentEngagemnetId = parentengagamentId;
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = auditFirmClientDetailsByEngagementDetailsIdDto;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
        public APIResponseDTO<string> UpdateclientDetailsAfterApproval(AuditFirmClientDetailsWithApproval auditFirmClientDetails)
        {
            var response = new APIResponseDTO<string>();
            try
            {
                var clientId = auditFirmClientDetails.AuditFirmClientDetailsApprovalDto.AuditFirmClientDetailsId;
                var clientdetails = _adatDBContext.AuditFirmClientDetails.FirstOrDefault(x => x.Id == clientId);
                if (clientdetails != null)
                {
                    var worklist = _adatDBContext.AuditFirmClientDetailsWorklists.Where(x => (x.ApprovalStatusId == Constants.Pending && auditFirmClientDetails.AuditFirmClientDetailDto.ApprovalStatusId == Constants.Pending) && x.ClientVersionNo == clientdetails.ClientVersionNo && x.AuditFirmClientId == clientId).OrderBy(x => x.ClientVersionNo).LastOrDefault();

                    if (worklist != null)
                    {
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, Constants.ACO_Update_Pend_Fail, null);
                        return response;
                    }
                    if (clientdetails.ClientStatusId == auditFirmClientDetails.AuditFirmClientDetailDto.ClientStatusId
   && clientdetails.ClientRiskClassification == auditFirmClientDetails.AuditFirmClientDetailDto.ClientRiskClassification
   && clientdetails.CoveredByNfra == auditFirmClientDetails.AuditFirmClientDetailDto.CoveredByNFRA
   && clientdetails.CompanyTypeId == auditFirmClientDetails.AuditFirmClientDetailDto.CompanyTypeId)
                    {
                        var auditClient = AutoMapping.Mapper.Map<AuditFirmClientDetail>(auditFirmClientDetails.AuditFirmClientDetailDto);
                        auditFirmClientDetails.AuditFirmClientDetailDto.ClientVersionNo += clientdetails.ClientVersionNo.Value;
                        _adatDBContext.AuditFirmClientDetails.Update(auditClient);
                        _adatDBContext.SaveChanges();
                        var auditClientWorklist = AutoMapping.Mapper.Map<AuditFirmClientDetailsWorklist>(auditFirmClientDetails.AuditFirmClientDetailDto);
                        auditClientWorklist.ApprovalStatusId = Approval_Status.Approved;
                        auditClientWorklist.Id = 0;
                        _adatDBContext.AuditFirmClientDetailsWorklists.Add(auditClientWorklist);
                        _adatDBContext.SaveChanges();
                    }
                    else
                    {
                        if (clientdetails.ClientStatusId != auditFirmClientDetails.AuditFirmClientDetailDto.ClientStatusId
                           || clientdetails.ClientRiskClassification != auditFirmClientDetails.AuditFirmClientDetailDto.ClientRiskClassification
                           || clientdetails.CoveredByNfra == auditFirmClientDetails.AuditFirmClientDetailDto.CoveredByNFRA
                           || clientdetails.CompanyTypeId == auditFirmClientDetails.AuditFirmClientDetailDto.CompanyTypeId)
                        {
                            var auditClient = AutoMapping.Mapper.Map<AuditFirmClientDetailsWorklist>(auditFirmClientDetails.AuditFirmClientDetailDto);
                            auditClient.ApprovalStatusId = Approval_Status.Pending;
                            auditClient.Id = 0;
                            _adatDBContext.AuditFirmClientDetailsWorklists.Add(auditClient);
                            _adatDBContext.SaveChanges();
                            var existingAuditFirmClientDetailsApproval = _adatDBContext.AuditFirmClientDetailsApprovals
                                .Where(p => p.AuditFirmClientDetailsId == auditFirmClientDetails.AuditFirmClientDetailsApprovalDto.Id)
                                .OrderBy(p => p.Versions)
                                .LastOrDefault();
                            if (existingAuditFirmClientDetailsApproval != null)
                            {
                                existingAuditFirmClientDetailsApproval = AutoMapping.Mapper.Map<AuditFirmClientDetailsApproval>(auditFirmClientDetails.AuditFirmClientDetailsApprovalDto);
                                existingAuditFirmClientDetailsApproval.AuditFirmClientDetailsWorklistId = auditClient.Id;
                                existingAuditFirmClientDetailsApproval.ClientRiskClassification = auditFirmClientDetails.AuditFirmClientDetailsApprovalDto.RiskClassification;
                                existingAuditFirmClientDetailsApproval.ClientStatusId = auditFirmClientDetails.AuditFirmClientDetailsApprovalDto.ClientStatusId;
                                existingAuditFirmClientDetailsApproval.Versions += 1;

                                _adatDBContext.AuditFirmClientDetailsApprovals.Update(existingAuditFirmClientDetailsApproval);
                                _adatDBContext.SaveChanges();
                            }
                            else
                            {
                                AuditFirmClientDetailsApproval auditFirmClientDetailsApproval = AutoMapping.Mapper.Map<AuditFirmClientDetailsApproval>(auditFirmClientDetails.AuditFirmClientDetailsApprovalDto);
                                auditFirmClientDetailsApproval.AuditFirmClientDetailsWorklistId = auditClient.Id;
                                auditFirmClientDetailsApproval.ClientRiskClassification = auditFirmClientDetails.AuditFirmClientDetailsApprovalDto.RiskClassification;
                                auditFirmClientDetailsApproval.ClientStatusId = auditFirmClientDetails.AuditFirmClientDetailsApprovalDto.ClientStatusId;
                                auditFirmClientDetailsApproval.Versions = 1;

                                _adatDBContext.AuditFirmClientDetailsApprovals.Add(auditFirmClientDetailsApproval);
                                _adatDBContext.SaveChanges();
                            }

                            if (auditFirmClientDetails.AuditFirmClientDetailsApprovalDto.Level == 2
                                || auditFirmClientDetails.AuditFirmClientDetailsApprovalDto.Level == 3)
                            {
                                auditClient.ApprovalStatusId = Approval_Status.Pending;
                                var Updatedentry = _adatDBContext.AuditFirmClientDetailsWorklists.Update(auditClient);
                                Updatedentry.Property(p => p.Id).IsModified = false;
                            }
                            _adatDBContext.SaveChanges();

                            //var firmid = _adatDBContext.UserPrivileges.Where(x => x.RequestId == auditFirmClientDetails.AuditFirmClientDetailDto.FirmDetailsId && x.PrivilegeId == 2).Select(x=>x.UserId).ToList();

                            //string semicolonSeparatedEmails = string.Join(";", firmid);

                            //auditFirmClientDetails.EmailNotificationDto.MailTo = semicolonSeparatedEmails;

                            //_adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(auditFirmClientDetails.EmailNotificationDto));
                            //_adatDBContext.SaveChanges();

                        }
                    }
                    if (auditFirmClientDetails.AuditFirmClientDetailDto.ClientDetailsSecondaryIndustries != null)
                    {
                        RemoveSecondaryIndustries(auditFirmClientDetails.AuditFirmClientDetailDto.Id);
                        foreach (var clientDetailsSecondary in auditFirmClientDetails.AuditFirmClientDetailDto.ClientDetailsSecondaryIndustries)
                        {
                            clientDetailsSecondary.AuditFirmClientDetailsId = auditFirmClientDetails.AuditFirmClientDetailDto.Id;
                            clientDetailsSecondary.ClientCode = auditFirmClientDetails.AuditFirmClientDetailDto.ClientCode;
                            clientDetailsSecondary.ClientVersionNo = auditFirmClientDetails.AuditFirmClientDetailDto.ClientVersionNo;

                            _adatDBContext.AuditFirmClientDetailsSecondaryIndustries
                                    .Add(AutoMapping.Mapper.Map<AuditFirmClientDetailsSecondaryIndustry>(clientDetailsSecondary));
                            _adatDBContext.SaveChanges();

                        }


                    }
                }
                if (auditFirmClientDetails.EmailNotificationDto != null)
                {
                    _adatDBContext.EmailNotifications.Add(AutoMapping.Mapper.Map<EmailNotification>(auditFirmClientDetails.EmailNotificationDto));
                    _adatDBContext.SaveChanges();
                }
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.ACO_Update_Suc, null);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }

            return response;
        }
        private void RemoveSecondaryIndustries(int auditFirmClientDetailsId)
        {
            var existingIndustries = _adatDBContext.AuditFirmClientDetailsSecondaryIndustries
                .Where(x => x.AuditFirmClientDetailsId == auditFirmClientDetailsId)
                .ToList();

            if (existingIndustries.Any())
                try
                {
                    _adatDBContext.AuditFirmClientDetailsSecondaryIndustries.RemoveRange(existingIndustries);
                    _adatDBContext.SaveChanges();
                }
                catch (DbUpdateConcurrencyException)
                {
                    foreach (var exist in existingIndustries)
                        _adatDBContext.Entry(exist).Reload();
                }
        }

        private APIResponseDTO<bool> ValidateClientUniqueIdentifier(string value, int firmId, int clientId, string fieldName)
        {
            var response = new APIResponseDTO<bool>();
            try
            {
                var clientList = _adatDBContext.AuditFirmClientDetails
                    .Where(p => p.FirmDetailsId == firmId && p.Id != clientId)
                    .Select(p => new { p.Pan, p.Gstn, p.ClientRegistrationNumber })
                    .ToList();

                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);

                bool isDuplicate = false;

                switch (fieldName)
                {
                    case Constants.Pan:
                        isDuplicate = clientList.Any(p => p.Pan == value);
                        break;
                    case Constants.GSTN:
                        isDuplicate = clientList.Any(p => p.Gstn == value);
                        break;
                    case Constants.RegNum:
                        isDuplicate = clientList.Any(p => p.ClientRegistrationNumber == value);
                        break;
                }
                

                response.Result = isDuplicate;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }

            return response;
        }

        public APIResponseDTO<bool> ValidateClientPAN(string pan, int firmDetailsId, int id)
        {
            return ValidateClientUniqueIdentifier(pan, firmDetailsId, id, Constants.Pan);
        }

        public APIResponseDTO<bool> ValidateClientGSTN(string gstn, int firmDetailsId, int id)
        {
            return ValidateClientUniqueIdentifier(gstn, firmDetailsId, id, Constants.GSTN);
        }

        public APIResponseDTO<bool> ValidateClientRegisterNumber(string regNum, int firmDetailsId, int id)
        {
            return ValidateClientUniqueIdentifier(regNum, firmDetailsId, id, Constants.RegNum);
        }


        public APIResponseDTO<string> UpdateAuditFirmClientSetUp(UpdateAFClientSetUpRequestDto request)
        {
            var response = new APIResponseDTO<string>();
            try
            {
                var existingFirm = _adatDBContext.AuditFirmDetails.Where(x => x.FirmCode == request.FirmCode).FirstOrDefault();

                if (existingFirm != null)
                {
                    var existingClientDetail = _adatDBContext.AuditFirmClientDetails.Where(x => x.FirmDetailsId == existingFirm.Id && x.AuditClientRequestId == request.ClientCode).OrderBy(x => x.CreatedTimeStamp).LastOrDefault();
                    if (existingClientDetail != null)
                    {
                        existingClientDetail.IsSetUpComplete = true;
                        _adatDBContext.AuditFirmClientDetails.Update(existingClientDetail);
                        _adatDBContext.SaveChanges();
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);

                    }
                    else
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, UpdateAuditFirmClientSetUpConstants.Spec_client);

                }
                else
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, UpdateAuditFirmClientSetUpConstants.Spec_firm);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }
    }
}

