using ADAT.Application.APIModels;
using ADAT.Application.Helper;
using ADAT.Domain.DBModels;
using ADATAuditProcessApp.DBModels;
using ADATAuditProcessApp.Helper;
using ADATAuditProcessApp.Helper.Interface;
using ADATAuditProcessApp.Helpers;
using ADATAuditProcessApp.Mapper;
using ADATAuditProcessApp.Repository.Definitions;
using Azure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PnP.Core.Services;
using SampleProjectAPI.Models;
using System.Data;
using System.Reflection.Emit;
using System.Text;
using static ADAT.Application.Helper.ToastMessagesConstants;
using Constants = ADATAuditProcessApp.Helper.Constants;

namespace ADATAuditProcessApp.Repository
{
    public class TrialBalanceRepository : ITrialBalanceRepository
    {
        private readonly ADATDBContext _adatDBContext;
        private readonly APIErrorHelper _aPIErrorHelper;
        private readonly AppSettings _appSettings;
        private readonly ICommonService _commonService;
        public SharePointHelper sharePointHelper;

        public TrialBalanceRepository(ADATDBContext adatDBContext, APIErrorHelper aPIErrorHelper, ICommonService commonService, IOptions<AppSettings> appSettings)// IConfiguration configuration)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _adatDBContext = adatDBContext ??
                throw new ArgumentNullException(nameof(adatDBContext));
            _commonService = commonService;
            _appSettings = appSettings.Value;
            sharePointHelper = new SharePointHelper(_aPIErrorHelper, _appSettings);
        }

        #region EngBranchDetails - Get

        public APIResponseDTO<List<EngagementBranchDetail>> GetAllEngBranchDetails(int clientDetailId, string engCode)
        {
            var apiResponse = new APIResponseDTO<List<EngagementBranchDetail>>();
            try
            {
                var branchDetails = _adatDBContext.EngagementBranchDetails.Where(x => x.AuditFirmClientDetailsId == clientDetailId && x.EngagementCode == engCode).ToList();

                apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.SuccessCode, null, null);
                apiResponse.Result = branchDetails;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return apiResponse;
        }

        #endregion

        #region ProcessDetails - Get

        public APIResponseDTO<List<TBProcessResponseDto>> GetTBProcessDetails(string engCode)
        {
            var apiResponse = new APIResponseDTO<List<TBProcessResponseDto>>();
            try
            {

                var processBranchDetails = _adatDBContext.EngagementBranchDetails
                                            .Where(x => x.EngagementCode == engCode)
                                            .ToList();

                var branchDetailsForSA = processBranchDetails
                                            .Where(x => x.BranchType == Constants.HeadOffice || x.BranchType == Constants.Branch_Division)
                                            .ToList();

                var branchDetailsForCFS = processBranchDetails
                                              .Where(x => x.BranchType == Constants.Subsidiary)
                                              .ToList();

                var allMasterBranchTypes = _adatDBContext.MasterBranchTypes.ToList();
                var allMasterTbStatus = _adatDBContext.MasterTbStatuses.ToList();

                List<TBProcessResponseDto> result = processBranchDetails.Select(e => new TBProcessResponseDto
                {
                    Id = e.Id,
                    EngagementDetailsId = e.EngagementDetailsId,
                    AuditFirmClientDetailsId = e.AuditFirmClientDetailsId,
                    BranchLocation = e.BranchLocation,
                    EngagementCode = e.EngagementCode,
                    BranchCode = e.BranchCode,
                    BranchType = e.BranchType,
                    BranchTypeName = allMasterBranchTypes
                        .Where(m => m.Id == e.BranchType)
                        .Select(m => m.BranchType)
                        .FirstOrDefault(),
                    ProcessStatus = e.ProcessStatus,
                    StatusName = allMasterTbStatus
                        .Where(s => s.StatusId == e.ProcessStatus)
                        .Select(s => s.StatusName)
                        .FirstOrDefault()
                }).ToList();


                // Check if all relevant SA staus are completed
                bool allCompletedForSA = branchDetailsForSA.Any() && branchDetailsForSA.All(x => x.SaStatus == Constants.TBCompleted);
                // Check if all relevant CFS  status are completed
                bool allCompletedForCFS = branchDetailsForCFS.Any() && branchDetailsForCFS.All(x => x.CfsStatus == Constants.TBCompleted);

                // If all relevant SA staus are completed, add additional details for SA
                if (allCompletedForSA)
                {
                    var standaloneBranch = new TBProcessResponseDto
                    {
                        BranchType = Constants.SAType,
                        BranchCode = Constants.TB_SA_Status,
                        BranchTypeName = Constants.SACType,
                        BranchLocation = ConsolidationConstants.SABranchLocation,
                        StatusName = Constants.TBStatusCompleted
                    };
                    result.Add(standaloneBranch);
                }

                // If all relevant CFS staus are completed, add additional details for CFS
                if (allCompletedForCFS)
                {
                    var cfsConsolidation = new TBProcessResponseDto
                    {
                        BranchType = Constants.CFSType,
                        BranchCode = Constants.TB_CFS_Status,
                        BranchTypeName = Constants.CFSCType,
                        BranchLocation = ConsolidationConstants.CFSBranchLocation,
                        StatusName = Constants.TBStatusCompleted
                    };
                    result.Add(cfsConsolidation);
                }


                apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.SuccessCode, null, null);
                apiResponse.Result = result;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return apiResponse;
        }


        #endregion

        #region TBStatusUpdate - Post

        public APIResponseDTO<string> TBStatusUpdate(TBStatusUpdateDto statusUpdateRequest)
        {
            var response = new APIResponseDTO<string>();
            try
            {
                if (statusUpdateRequest != null)
                {
                    var firmDetail = _adatDBContext.AuditFirmDetails.Include(e=> e.AuditFirmClientDetails).FirstOrDefault(fd => fd.FirmCode == statusUpdateRequest.AuditFirmCode);

                    var clientDetail = firmDetail!.AuditFirmClientDetails.FirstOrDefault(cd =>  cd.AuditClientRequestId == statusUpdateRequest.ClientRequestId);

                    var engagementDetail = _adatDBContext.EngagementDetails.FirstOrDefault(ed => ed.AuditFirmClientDetailsId == clientDetail!.Id
                                            && ed.EngagementCode == statusUpdateRequest.EngagementCode);

                    var branchCodes = new List<string>();

                    foreach (var bc in statusUpdateRequest.BranchCode)
                    {
                        if (bc.Contains(','))
                            branchCodes.AddRange(bc.Split(',').Select(code => code.Trim()));
                        else
                            branchCodes.Add(bc);
                    }
                    if (engagementDetail != null && branchCodes != null && branchCodes.Any())
                    {
                    var engBranchDetails = _adatDBContext.EngagementBranchDetails.Where(ebd => ebd.AuditFirmClientDetailsId == clientDetail!.Id
                                            && ebd.EngagementDetailsId == engagementDetail!.Id && branchCodes.Contains(ebd.BranchCode!))
                                           .ToList();

                    if (engBranchDetails.Any())
                    {
                        foreach (var branch in engBranchDetails)
                        {
                            switch (statusUpdateRequest.Step.ToUpper())
                            {
                                case Constants.TB_Setup_Status:
                                    branch.IsTbsetUp = statusUpdateRequest.Status;
                                    break;
                                case Constants.TB_Process_Status:
                                    branch.ProcessStatus = statusUpdateRequest.Status;
                                    //When the Process step  status is 3 then update the following flag as true 
                                    var completedStatus = (statusUpdateRequest.Status == Constants.TBCompleted);
                                    branch.IsTestingSheetGenerated = completedStatus;
                                    branch.IsPapgenerated = completedStatus;
                                    branch.IsCapgenerated = completedStatus;

                                    break;
                                case Constants.TB_SA_Status:
                                    branch.SaStatus = statusUpdateRequest.Status;
                                    break;
                                case Constants.TB_CFS_Status:
                                    branch.CfsStatus = statusUpdateRequest.Status;
                                    break;

                            }
                        }
                        _adatDBContext.EngagementBranchDetails.UpdateRange(engBranchDetails);
                        _adatDBContext.SaveChanges();
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.EngRisk_Upd_UC_CtrlStatus_Succ, null);

                        //Send mail based on status 
                        //Get the list of Engagement Manager and parter based on engCode and the enga designationid for Engagement Manager and Partner
                        var managingPartnerAndPartnerDetails = _adatDBContext.EngagementTeamDetails.Where(x => x.EngagementCode == statusUpdateRequest.EngagementCode &&
                                                               (x.EngagementDesignationId == Constants.EngagementManager || x.EngagementDesignationId == Constants.EngagementPartner)).ToList();

                        //For get the Engagement type
                        var engagementTypeDetail = _adatDBContext.MasterEngagementTypes.FirstOrDefault(et => et.Id == engagementDetail!.EngagementTypeId);

                            
                            if(statusUpdateRequest.Step.ToUpper() == Constants.TB_Setup_Status.ToUpper() || statusUpdateRequest.Step.ToUpper() == Constants.TB_SA_Status.ToUpper() ||  statusUpdateRequest.Step.ToUpper() == Constants.TB_CFS_Status.ToUpper())
                        SendNotificationEmail(statusUpdateRequest, clientDetail!.ClientOrganizationName, engagementTypeDetail!.EngType!, engagementDetail!, branchCodes, managingPartnerAndPartnerDetails);
                    }
                    }
                }

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return response;
        }

        private void SendNotificationEmail(TBStatusUpdateDto statusUpdateRequest, string clientName, string engType, EngagementDetail engagementDetails, List<string> branchCodes,
                            List<EngagementTeamDetail> managingPartnerAndPartnerDetails)
        {

            string mailSubject;
            var emailBody = new StringBuilder();
            switch (statusUpdateRequest.Step.ToUpper())
            {
                case Constants.TB_Setup_Status:
                    mailSubject = $"{engagementDetails.EngagementCode}:{(statusUpdateRequest.Status == Constants.TBCompleted ? TbNotification.TbCreSucc : TbNotification.TbCreUnSucc)}";
                    break;
                case Constants.TB_Process_Status:
                    mailSubject = $"{engagementDetails.EngagementCode}:{(statusUpdateRequest.Status == Constants.TBCompleted ? TbNotification.ProcessSucc : TbNotification.ProcessUnSucc)}";
                    break;
                case Constants.TB_SA_Status:
                    mailSubject = $"{engagementDetails.EngagementCode}:{(statusUpdateRequest.Status == Constants.TBCompleted ? TbNotification.SAConsolidationSucc : TbNotification.SAConsolidationUnSucc)}";
                    break;
                case Constants.TB_CFS_Status:
                    mailSubject = $"{engagementDetails.EngagementCode}:{(statusUpdateRequest.Status == Constants.TBCompleted ? TbNotification.CFSConsolidationSucc : TbNotification.CFSConsolidationUnSuccl)}";
                    break;
                default:
                    mailSubject = $"{engagementDetails.EngagementCode}: {TbNotification.UnknownStep}";
                    break;
            }

            List<string> recipientEmails;

            recipientEmails = managingPartnerAndPartnerDetails
                            .Where(m => !string.IsNullOrEmpty(m.UserId))  
                            .Select(m => m.UserId)
                            .ToList();

            var recipientEmailCommaSepareted = string.Join(";", recipientEmails);

            if (statusUpdateRequest.Step.ToUpper() == Constants.TB_Setup_Status.ToUpper() || statusUpdateRequest.Step.ToUpper() == Constants.TB_Process_Status.ToUpper())
            {
                string tbSetupLabel = statusUpdateRequest.Step.ToUpper() == Constants.TB_Setup_Status.ToUpper() ? TbNotification.IsTBSetUpLabel : TbNotification.ProcessStatusLabel;
                var branchDetails = new StringBuilder();
                branchDetails.AppendLine("<h3>Branch Details:</h3>");
                branchDetails.AppendLine("<ul>");

                foreach (var branchCode in branchCodes)
                {
                    var branch = _adatDBContext.EngagementBranchDetails.FirstOrDefault(ebd => ebd.BranchCode == branchCode &&
                                 ebd.EngagementDetailsId == engagementDetails.Id);
                    if (branch != null)
                    {
                        branchDetails.AppendLine("<li>");
                        branchDetails.AppendLine($"<strong>Branch Code:</strong> {branch.BranchCode}<br/>");
                        branchDetails.AppendLine($"<strong>{tbSetupLabel}:</strong> {(branch.IsTbsetUp == Constants.TBCompleted ? Constants.TBStatusCompleted : branch.IsTbsetUp == Constants.TBInProgress ? Constants.TBStatusINProgress : Constants.TBStatusNotStarted)}<br/>");
                        branchDetails.AppendLine("</li>");
                    }
                }
                branchDetails.AppendLine("</ul>");

                emailBody.AppendLine($"<p>Dear User(s),</p>");
                emailBody.AppendLine($"<p><strong>Engagement Code:</strong> {engagementDetails.EngagementCode}</p>");
                emailBody.AppendLine($"<p><strong>Client Name:</strong> {clientName}</p>");
                emailBody.AppendLine($"<p><strong>Engagement Type:</strong> {engType}</p>");
                emailBody.AppendLine(branchDetails.ToString());

                if (statusUpdateRequest.Status == Constants.TBCompleted)
                    emailBody.AppendLine("<p>The folder setup and sub-folders for TB, Testing, and PAP have been created successfully.</p>");
                else
                {
                    emailBody.AppendLine("<p>The TB creation process was unsuccessful.</p>");
                    emailBody.AppendLine("<p>Please review the TB File Name Convention, Testing, and PAP for the listed branches/subsidiary.</p>");
                }
                emailBody.AppendLine("<p>Thanks,</p>");
                emailBody.AppendLine("<p>Admin.</p>");
            }
            // Generic message for SA or CFS consolidation
            if (statusUpdateRequest.Step.ToUpper() == Constants.TB_SA_Status.ToUpper() || statusUpdateRequest.Step.ToUpper() == Constants.TB_CFS_Status.ToUpper())
            {
                emailBody.AppendLine($"<p>Dear User(s),</p>");
                emailBody.AppendLine($"<p>{statusUpdateRequest.Step.ToUpper()} Consolidation {(statusUpdateRequest.Status == Constants.TBCompleted ? "has been done" : "was unsuccessful")} for the Engagement {engagementDetails.EngagementCode}.</p>");
                emailBody.AppendLine($"<p><strong>Engagement Code:</strong> {engagementDetails.EngagementCode}</p>");
                emailBody.AppendLine($"<p><strong>Client Name:</strong> {clientName}</p>");
                emailBody.AppendLine("<p>Thanks,</p>");
                emailBody.AppendLine("<p>Admin.</p>");
            }

            var emailNotification = new EmailNotification
            {
                MailTo = recipientEmailCommaSepareted,
                MailSubject = mailSubject,
                MailBody = emailBody.ToString(),
                IsEmailSent = true,
                CreatedTimeStamp = DateTime.Now
            };

            _adatDBContext.EmailNotifications.Add(emailNotification);
            _adatDBContext.SaveChanges();


        }

        #endregion

        #region SA & CFS - Get

        public APIResponseDTO<List<TBProcessResponseDto>> GetBranchDetailsByConsolidateType(string engCode, string consolidateType)
        {
            var apiResponse = new APIResponseDTO<List<TBProcessResponseDto>>();
            try
            {
                List<TBProcessResponseDto> result = new List<TBProcessResponseDto>();

                var allMasterBranchTypes = _adatDBContext.MasterBranchTypes.ToList();
                var allMasterTbStatus = _adatDBContext.MasterTbStatuses.ToList();

                var branchDetails = _adatDBContext.EngagementBranchDetails
                                          .Where(x => x.EngagementCode == engCode)
                                           .ToList();

                var branchDetailsForSA = branchDetails
                                             .Where(x =>  (x.BranchType == Constants.HeadOffice || x.BranchType == Constants.Branch_Division))
                                              .ToList();

                //Get the SA details 
                if (consolidateType == Constants.TB_SA_Status)
                {
                    result = branchDetailsForSA.Select(e => new TBProcessResponseDto
                    {
                        Id = e.Id,
                        EngagementDetailsId = e.EngagementDetailsId,
                        AuditFirmClientDetailsId = e.AuditFirmClientDetailsId,
                        AuditClientRequestId = GetAuditClientRequestId(e.AuditFirmClientDetailsId),
                        BranchLocation = e.BranchLocation,
                        EngagementCode = e.EngagementCode,
                        BranchCode = e.BranchCode,
                        BranchType = e.BranchType,
                        BranchTypeName = allMasterBranchTypes
                                        .Where(m => m.Id == e.BranchType)
                                        .Select(m => m.BranchType)
                                        .FirstOrDefault(),
                        ProcessStatus = e.SaStatus,
                        StatusName = allMasterTbStatus
                                     .Where(s => s.StatusId == e.SaStatus)
                                     .Select(s => s.StatusName)
                                     .FirstOrDefault()
                    }).ToList();
                }

                //Get the CFS details 
                else if (consolidateType == Constants.TB_CFS_Status)
                {
                    var branchDetailsForCFS = branchDetails
                                              .Where(x => x.BranchType == Constants.Subsidiary)
                                              .ToList();

                    result = branchDetailsForCFS.Select(e => new TBProcessResponseDto
                    {
                        Id = e.Id,
                        EngagementDetailsId = e.EngagementDetailsId,
                        AuditFirmClientDetailsId = e.AuditFirmClientDetailsId,
                        AuditClientRequestId = GetAuditClientRequestId(e.AuditFirmClientDetailsId),
                        BranchLocation = e.BranchLocation,
                        EngagementCode = e.EngagementCode,
                        BranchCode = e.BranchCode,
                        BranchType = e.BranchType,
                        BranchTypeName = allMasterBranchTypes
                                         .Where(m => m.Id == e.BranchType)
                                         .Select(m => m.BranchType)
                                         .FirstOrDefault(),
                        ProcessStatus = e.CfsStatus,
                        StatusName = allMasterTbStatus
                                    .Where(s => s.StatusId == e.CfsStatus)
                                    .Select(s => s.StatusName)
                                    .FirstOrDefault()
                    }).ToList();

                    //SA_Status for true then it should add SA branch in the list
                    if (branchDetailsForSA.All(x => x.SaStatus == Constants.TBCompleted))
                    {
                        var standaloneBranch = new TBProcessResponseDto
                        {
                            BranchType = Constants.SAType,
                            BranchCode = Constants.TB_SA_Status,
                            BranchTypeName = Constants.SACType,
                            BranchLocation = ConsolidationConstants.SABranchLocation,
                            StatusName = Constants.TBStatusCompleted
                        };
                        result.Add(standaloneBranch);
                    }
                }

                apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.SuccessCode, null, null);
                apiResponse.Result = result;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return apiResponse;
        }

        private string GetAuditClientRequestId(int? auditFirmClientDetailsId)
        {
            if (!auditFirmClientDetailsId.HasValue)
                return null;

            var auditClientRequest = _adatDBContext.AuditFirmClientDetails.FirstOrDefault(x => x.Id == auditFirmClientDetailsId.Value)
                                       ?.AuditClientRequestId;

            return auditClientRequest!;
        }


        #endregion

        #region EngBranchDetails - Upsert

        public APIResponseDTO<List<EngagementBranchDetailResponseDto>> UpsertEngBranchDetails(EngBranchDetailDtos engagementBranchDetail)
        {
            var apiResponse = new APIResponseDTO<List<EngagementBranchDetailResponseDto>>();
            try
            {
                if (engagementBranchDetail.IdToRemove != null && engagementBranchDetail.IdToRemove.Count > 0)
                {
                    var engagementBranchDetailToRemoveInDB = _adatDBContext.EngagementBranchDetails.Where(e => engagementBranchDetail.IdToRemove.Contains(e.Id)).ToList();

                    // NOTDEFINED Here chaged the check condition for true to compeleted
                    var engagementBranchDetailIds = engagementBranchDetailToRemoveInDB.Where(e => e.IsTbsetUp == Constants.TBCompleted).Select(e => e.Id).ToList();


                    if (engagementBranchDetailIds.Any())
                    {
                        //Call the Script

                        var statusCode = HandleTrialBalanceSiteCreation(engagementBranchDetail, engagementBranchDetailIds);

                        if (statusCode == Constants.SuccessCode)
                            apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.SuccessCode, null, null);
                        else if (statusCode == Constants.BadRequestCode)
                            apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.BadRequestCode, null, null);                        
                    }
                    if (engagementBranchDetailToRemoveInDB.Any())
                    { 
                        _adatDBContext.EngagementBranchDetails.RemoveRange(engagementBranchDetailToRemoveInDB);
                        _adatDBContext.SaveChanges();
                    }
                    apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.SuccessCode, Constants.EOB_Upsert_Branch_Rem_Succ, null);

                }
                if (engagementBranchDetail != null)
                {

                    var detailsToUpdate = engagementBranchDetail.engagementBranchDetailDtos!.Where(k => k.Id != 0).ToList();

                    if (detailsToUpdate.Any())
                    {
                        var detailsToUpdateEntities = AutoMapping.Mapper.Map<List<EngagementBranchDetail>>(detailsToUpdate);
                        _adatDBContext.EngagementBranchDetails.UpdateRange(detailsToUpdateEntities);
                        _adatDBContext.SaveChanges();
                    }

                    if (engagementBranchDetail.IsSubmit == true)
                        HandleBranchDetailsAdditionForSumbit(engagementBranchDetail, apiResponse);
                    else
                        HandleBranchDetailsAdditionForSave(engagementBranchDetail, apiResponse);
                    

                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return apiResponse;
        }

        private void HandleBranchDetailsAdditionForSave(EngBranchDetailDtos engagementBranchDetail, APIResponseDTO<List<EngagementBranchDetailResponseDto>> response)
        {
            var detailsToAdd = engagementBranchDetail.engagementBranchDetailDtos?.Where(k => k.Id == 0).ToList();

            if (detailsToAdd != null && detailsToAdd.Any())
            {
                var existingBranchDetails = _adatDBContext.EngagementBranchDetails
                    .Where(e => e.AuditFirmClientDetailsId == engagementBranchDetail.AuditFirmClientDetailsId && e.EngagementDetailsId == engagementBranchDetail.EngagementDetailsId)
                    .ToList();

                foreach (var item in detailsToAdd)
                {
                    var existingBranchCodes = existingBranchDetails.Where(x => x.BranchType == item.BranchType).Select(x => x.BranchCode).ToList();

                    if (existingBranchCodes.Contains(item.BranchCode))
                    {
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, Constants.EOB_Upsert_Branch_Fail, null);
                        response.ResponseMessage = response.ResponseMessage.Replace(EngagementPlaceHolders.BranchCode, item.BranchCode);
                        return;
                    }
                }

                var entitiesToAdd = detailsToAdd.Select(dto => new EngagementBranchDetail
                {
                    AuditFirmClientDetailsId = dto.AuditFirmClientDetailsId,
                    EngagementDetailsId = dto.EngagementDetailsId,
                    BranchLocation = dto.BranchLocation,
                    EngagementCode = dto.EngagementCode,
                    BranchCode = dto.BranchCode,
                    BranchType = dto.BranchType
                }).ToList();

                _adatDBContext.EngagementBranchDetails.AddRange(entitiesToAdd);
                _adatDBContext.SaveChanges();

                var responseDtoList = entitiesToAdd.Select(entity => new EngagementBranchDetailResponseDto
                {
                    Id = entity.Id,
                    AuditFirmClientDetailsId = entity.AuditFirmClientDetailsId,
                    EngagementDetailsId = entity.EngagementDetailsId,
                    BranchLocation = entity.BranchLocation,
                    EngagementCode = entity.EngagementCode,
                    BranchCode = entity.BranchCode,
                    BranchType = entity.BranchType
                }).ToList();


                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, ToastMessagesConstants.TrialBalance.SetupSave, null);
                response.Result = responseDtoList;
            }
        }

        private void HandleBranchDetailsAdditionForSumbit(EngBranchDetailDtos engagementBranchDetail, APIResponseDTO<List<EngagementBranchDetailResponseDto>> response)
        {
            var detailsToAdd = engagementBranchDetail.engagementBranchDetailDtos?.Where(k => k.Id == 0).ToList();
            var existingBranchDetails = _adatDBContext.EngagementBranchDetails
                                            .Where(e => e.AuditFirmClientDetailsId == engagementBranchDetail.AuditFirmClientDetailsId
                                            && e.EngagementDetailsId == engagementBranchDetail.EngagementDetailsId)
                                            .ToList();

            if (detailsToAdd != null && detailsToAdd.Any())
            {
                foreach (var item in detailsToAdd)
                {
                    var existingBranchCodes = existingBranchDetails
                                              .Where(x => x.BranchType == item.BranchType)
                                              .Select(x => x.BranchCode).ToList();

                    if (existingBranchCodes.Contains(item.BranchCode))
                    {
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, Constants.EOB_Upsert_Branch_Fail, null);
                        response.ResponseMessage = response.ResponseMessage!.Replace(EngagementPlaceHolders.BranchCode, item.BranchCode);
                        return;
                    }
                }

                var statusToUpdateForExitingEntries = existingBranchDetails
                                                      .Where(e => engagementBranchDetail.engagementBranchDetailDtos!
                                                      .Any(dto => dto.AuditFirmClientDetailsId == e.AuditFirmClientDetailsId &&
                                                       dto.EngagementDetailsId == e.EngagementDetailsId &&
                                                       dto.BranchCode == e.BranchCode && dto.BranchType == e.BranchType)).ToList();

                foreach (var status in statusToUpdateForExitingEntries)
                {
                    status.IsTbsetUp = Constants.TBInProgress;
                    var existingEntity = _adatDBContext.EngagementBranchDetails.Find(status.Id);

                    if (existingEntity != null)
                        _adatDBContext.Entry(existingEntity).CurrentValues.SetValues(status);
                }

                _adatDBContext.SaveChanges();

                var entitiesToAdd = detailsToAdd.Select(dto => new EngagementBranchDetail
                {
                    AuditFirmClientDetailsId = dto.AuditFirmClientDetailsId,
                    EngagementDetailsId = dto.EngagementDetailsId,
                    BranchLocation = dto.BranchLocation,
                    EngagementCode = dto.EngagementCode,
                    BranchCode = dto.BranchCode,
                    BranchType = dto.BranchType,
                    IsTbsetUp = Constants.TBInProgress
                }).ToList();

                _adatDBContext.EngagementBranchDetails.AddRange(entitiesToAdd);
                _adatDBContext.SaveChanges();

                var responseDtoList = entitiesToAdd.Select(entity => new EngagementBranchDetailResponseDto
                {
                    Id = entity.Id,
                    AuditFirmClientDetailsId = entity.AuditFirmClientDetailsId,
                    EngagementDetailsId = entity.EngagementDetailsId,
                    BranchLocation = entity.BranchLocation,
                    EngagementCode = entity.EngagementCode,
                    BranchCode = entity.BranchCode,
                    BranchType = entity.BranchType,
                    Status = entity.IsTbsetUp
                }).ToList();

                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.EOB_Upsert_Branch_Add_Succ, null);
                response.Result = responseDtoList;
            }
            else
            {
                var statusToUpdateForExitingEntries = existingBranchDetails
                                                      .Where(e => engagementBranchDetail.engagementBranchDetailDtos
                                                      .Any(dto => dto.AuditFirmClientDetailsId == e.AuditFirmClientDetailsId &&
                                                       dto.EngagementDetailsId == e.EngagementDetailsId &&
                                                       dto.BranchCode == e.BranchCode && dto.BranchType == e.BranchType)).ToList();

                foreach (var status in statusToUpdateForExitingEntries)
                {
                    status.IsTbsetUp = Constants.TBInProgress;
                    var existingEntity = _adatDBContext.EngagementBranchDetails.Find(status.Id);

                    if (existingEntity != null)
                        _adatDBContext.Entry(existingEntity).CurrentValues.SetValues(status);
                    
                }

                _adatDBContext.SaveChanges();

                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, ToastMessagesConstants.TrialBalance.SetupSubmit, null);
            }

            // call script
                var statusCode = HandleTrialBalanceSiteCreation(engagementBranchDetail);
                if (statusCode == Constants.SuccessCode)
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                else if (statusCode == Constants.BadRequestCode)
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, null);
        }
        private int HandleTrialBalanceSiteCreation(EngBranchDetailDtos engagementBranchDetail, List<int>? engagementBranchDetailIds = null)
        {
            TrialBalanceSite tbInfo = new TrialBalanceSite();
            var auditFirmClientDetail = _adatDBContext.AuditFirmClientDetails.Include(e=> e.FirmDetails).FirstOrDefault(x => x.Id == engagementBranchDetail.AuditFirmClientDetailsId);
            var engagementAuditFirmDetail = auditFirmClientDetail.FirmDetails;

            var engagementIds = (List<int?>)engagementBranchDetail.engagementBranchDetailDtos!.Select(x => x.EngagementDetailsId).ToList();
            var engagementDetail = _adatDBContext.EngagementDetails
                .Select(e => new EngagementDetail { EngagementCode = e.EngagementCode, Id = e.Id, })
                .FirstOrDefault(x => engagementIds.Any() && engagementIds.Contains(x.Id));


            if (engagementAuditFirmDetail != null && engagementDetail != null)
            {
                tbInfo.SiteUrl = $"{_appSettings.SPBaseUrl}/sites/{engagementAuditFirmDetail.FirmCode}";
                tbInfo.AuditFirmCode = engagementAuditFirmDetail.FirmCode!;
                tbInfo.EngCode = engagementDetail.EngagementCode!;

                var dtoEngagementBranchDetails = engagementBranchDetail.engagementBranchDetailDtos!
                                                .Select(dto => new { dto.EngagementDetailsId, dto.AuditFirmClientDetailsId, dto.BranchCode }).ToList();

                var allBranches = _adatDBContext.EngagementBranchDetails.AsEnumerable().Where(e => dtoEngagementBranchDetails.Any(dto =>
                                    dto.EngagementDetailsId == e.EngagementDetailsId &&
                                    dto.AuditFirmClientDetailsId == e.AuditFirmClientDetailsId))
                                   .ToList();

                var branchCodes = dtoEngagementBranchDetails.Select(e => e.BranchCode).ToList();

                var headOffice = allBranches
                   .FirstOrDefault(ho => ho.AuditFirmClientDetailsId == engagementBranchDetail.AuditFirmClientDetailsId &&
                                         ho.EngagementDetailsId == engagementBranchDetail.EngagementDetailsId &&
                                         ho.BranchType == Constants.HeadOffice)?.BranchCode;


                if (engagementBranchDetailIds != null)
                {
                    var brancodeForIdToRemove = allBranches
                                                    .Where(e => engagementBranchDetail.engagementBranchDetailDtos!
                                                    .Any(dto => engagementBranchDetailIds.Contains(dto.Id)))
                                                    .Select(e => e.BranchCode).ToList();
                    tbInfo.IdToRemoveBranches = string.Join(",", brancodeForIdToRemove); //brancode For IdToRemove From Scrpt
                }
                tbInfo.BranchCode = string.Join(",", branchCodes);
                tbInfo.HeadOffice = headOffice!;
                tbInfo.ClientCode = auditFirmClientDetail!.AuditClientRequestId!;


                var resp = sharePointHelper.CreateTrialBalanceSiteURL(JsonConvert.SerializeObject(tbInfo), true);

                if (resp.ToLower().StartsWith(ConsolidationConstants.SuccessStaus.ToLower()))
                    return Constants.SuccessCode;
                else
                    return Constants.BadRequestCode;
            }
            return Constants.NotFoundCode;
        }
        public APIResponseDTO<TBConsolidtaionResponseDto> TBConsolidation(TBConsolidtaionDto consolidationRequest)
        {
            var apiResponse = new APIResponseDTO<TBConsolidtaionResponseDto>();

            try
            {
                if (consolidationRequest != null)
                {
                    var branchDetails = _adatDBContext.EngagementBranchDetails
                                        .Where(e => e.EngagementCode == consolidationRequest.engCode)
                                        .ToList();

                    if (consolidationRequest.consolidationType == Constants.TB_SA_Status)
                        ProcessConsolidation(consolidationRequest, Constants.TB_SA_Status, apiResponse, branchDetails);
                    
                    else if (consolidationRequest.consolidationType == Constants.TB_CFS_Status)
                        ProcessConsolidation(consolidationRequest, Constants.TB_CFS_Status, apiResponse, branchDetails);

                    else
                        apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.BadRequestCode, ToastMessagesConstants.TrialBalance.Consolidate_Not_Found, null);
                }
                else
                    apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.BadRequestCode, ToastMessagesConstants.TrialBalance.Consolidate_Not_Found, null);     
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return apiResponse;

        }

        public APIResponseDTO<string> TBFileMovement(TBFileMovementRequestDto tBFileMovementRequest)
        {
            var apiResponse = new APIResponseDTO<string>();

            try
            {
                if (tBFileMovementRequest.PresenceInSpflg.HasValue && !string.IsNullOrWhiteSpace(tBFileMovementRequest.EngagementCode) && tBFileMovementRequest.EngagementDetailsId > 0 && tBFileMovementRequest.DocumentCodeList.Any())
                {
                    var allFileMovementItems = _adatDBContext.EngagementAfSectionDetailsConfigs.Where(e => e.EngagementDetailsId == tBFileMovementRequest.EngagementDetailsId
                                                                    && e.EngagementCode == tBFileMovementRequest.EngagementCode && tBFileMovementRequest.DocumentCodeList.Contains(e.DocumentCode!)).ToList();
                    if(allFileMovementItems.Any())
                    {
                        foreach (EngagementAfSectionDetailsConfig file in allFileMovementItems)
                            file.PresenceInSpflg = tBFileMovementRequest.PresenceInSpflg;
                        _adatDBContext.EngagementAfSectionDetailsConfigs.UpdateRange(allFileMovementItems);
                        _adatDBContext.SaveChanges();
                    }

                    apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.SuccessCode, null, null);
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

        private void ProcessConsolidation(TBConsolidtaionDto consolidationRequest, string consolidationType, APIResponseDTO<TBConsolidtaionResponseDto> apiResponse, List<EngagementBranchDetail> branchDetails)
        {
            var tbHOFile = "";
            var consolidationFiles = new List<string>();

            var headOfficeCode = branchDetails.FirstOrDefault(b => b.BranchType == Constants.HeadOffice)?.BranchCode;

            if (!string.IsNullOrEmpty(headOfficeCode))
                tbHOFile = $"Trial Balance - {headOfficeCode}.xlsx";
            else
                _aPIErrorHelper.CreateErrorLogs($"{ConsolidationConstants.HeadOfficeNotFound.Replace(EngagementPlaceHolders.EngagementCode, consolidationRequest.engCode)}", null);

            foreach (var fileName in consolidationRequest.tbBranchSubFile)
            {
                string branchCode = ExtractBranchCode(fileName!);

                if (!string.IsNullOrEmpty(branchCode))
                {
                    var branchDetail = branchDetails.FirstOrDefault(e => e.BranchCode == branchCode);

                    if (branchDetail != null)
                    {
                        switch (branchDetail.BranchType)
                        {
                            case Constants.Branch_Division:
                                if (consolidationType == Constants.TB_SA_Status)
                                    consolidationFiles.Add(fileName!);
                                break;

                            case Constants.Subsidiary:
                                if (consolidationType == Constants.TB_CFS_Status)
                                    consolidationFiles.Add(fileName!);
                                break;

                            default:
                                break;
                        }
                    }
                    else
                        _aPIErrorHelper.CreateErrorLogs($"{ConsolidationConstants.BranchDetailsNotFound} {branchCode}", null);
                }
                else
                    _aPIErrorHelper.CreateErrorLogs($"{ConsolidationConstants.InvalidBranchCodeForFile} { fileName}", null);
            }

            if (consolidationType == Constants.TB_CFS_Status && consolidationFiles.Any())
                            consolidationFiles.Add(ConsolidationConstants.ConsSAFileName);

            var responseDto = new TBConsolidtaionResponseDto
            {
                siteId = consolidationRequest.siteId,
                driveId = consolidationRequest.driveId,
                engCode = consolidationRequest.engCode,
                consolidationType = consolidationRequest.consolidationType,
                tbHOFile = tbHOFile,
                tbBranchSubFile = consolidationFiles!
            };

            var resp = sharePointHelper.TriggerConsolidationURL(JsonConvert.SerializeObject(responseDto));

            apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.SuccessCode,
                              (consolidationType == Constants.TB_SA_Status ? ToastMessagesConstants.TrialBalance.SAJobSumbitSucc : ToastMessagesConstants.TrialBalance.CFSJobSumbitSucc), null);
        }
        private static string ExtractBranchCode(string fileName)
        {
            const string fileStartName = "Trial Balance - "; // corrected to use a regular hyphen
            const string fileEndName = ".xlsx";

            if (fileName.StartsWith(fileStartName) && fileName.EndsWith(fileEndName))
            {
                int startNameValue = fileStartName.Length; // "Trial Balance – ".Length = 16

                int endNameValue = fileName.Length - fileEndName.Length;// "Trial Balance – ASD1.xlsx".Length - ".xlsx".Length = 25 - 5 = 20

                // Extract and return the branch code from the file name
                return fileName.Substring(startNameValue, endNameValue - startNameValue);// fileName.Substring(16, 20 - 16) = fileName.Substring(16, 4) = "ASD1"
            }
            else
                return null;
        }
    }
}



#endregion










