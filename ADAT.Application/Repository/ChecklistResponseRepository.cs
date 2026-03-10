using ADAT.Application.APIModels;
using ADAT.Application.Repository.Definitions;
using ADAT.Domain.DBModels;
using ADATAuditProcessApp.Helper.Interface;
using ADATAuditProcessApp.Helper;
using ADATAuditProcessApp.Helpers;
using Microsoft.Extensions.Options;
using SampleProjectAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.SharePoint.News.DataModel;
using System.Security.Cryptography;
using ADAT.Application.APIModels.User;
using System.Reflection.PortableExecutable;

namespace ADATAuditProcessApp.Repository
{
    public class ChecklistResponseRepository : IChecklistResponseRespository
    {

        private readonly ADATDBContext _adatDBContext;
        private readonly APIErrorHelper _aPIErrorHelper;
        private readonly ICommonService _commonService;
        private readonly AppSettings _appSettings;
        public SharePointHelper sharePointHelper;

        public ChecklistResponseRepository(ADATDBContext adatDBContext, APIErrorHelper aPIErrorHelper, IOptions<AppSettings> appSettings, ICommonService commonService)// IConfiguration configuration)

        {
            _aPIErrorHelper = aPIErrorHelper;
            //_configuration = configuration;
            //_appSettings = appSettings.Value;
            _commonService = commonService;
            _adatDBContext = adatDBContext ??
                throw new ArgumentNullException(nameof(adatDBContext));
            //sharePointHelper = new SharePointHelper(_aPIErrorHelper, _appSettings);


        }

        private UserInfo? GetApprovalUserName(string? approvalUserId, int? auditFirmClientDetailsId)
        {
            var auditiFirmId = _adatDBContext.AuditFirmClientDetails.FirstOrDefault(x => x.Id == auditFirmClientDetailsId);
            var userDet = _adatDBContext.UserPrivileges.FirstOrDefault(x => x.UserId == approvalUserId && x.RequestId == auditiFirmId.FirmDetailsId);
            if (userDet == null)
                return null;
            UserInfo user = new UserInfo
            {
                userName = userDet.UserName,
                initials = userDet.UserInitials,
                email = userDet.UserId
            };
            return user;

        }

        private async Task<List<AllocatedUSerDetail>> FrameUsers(List<EngagementAfSectionAllocation> engSecAllcoation,int clientDetailsId)
        {
            List<AllocatedUSerDetail> userDetails = new List<AllocatedUSerDetail>();

            foreach(var users in engSecAllcoation)
            {
                AllocatedUSerDetail allocatedUsers = new AllocatedUSerDetail();
                allocatedUsers.userId = users.UserId;
                allocatedUsers.userName = GetApprovalUserName(users.UserId, clientDetailsId).userName;
                allocatedUsers.userInitials = GetApprovalUserName(users.UserId, clientDetailsId).initials;
                userDetails.Add(allocatedUsers);
            }

            return userDetails;

        }

        private List<string> userInitailList(List<string> totalMailId,List<AllocatedUSerDetail> roleMailId)
        {
            List<string> userInitials = new List<string>();
            foreach (var item in roleMailId)
            {
                if (totalMailId.Contains(item.userId))
                {
                    userInitials.Add(item.userInitials);
                }
            }
            return userInitials;
        }


        public async Task<APIResponseDTO<checkListResponseListDto>> ChecklistbyEngcode(string engCodeParam)
        {
           // var response = new APIResponseDTO<ListCheckList>();

            var response = new APIResponseDTO<checkListResponseListDto>();
            try
            {
                var engCode = _adatDBContext.EngagementDetails.FirstOrDefault(x => x.EngagementCode == engCodeParam);



                var engPackName = _adatDBContext.MasterAfBasePacks
                    .FirstOrDefault(x => x.Id == engCode.AuditFileBasePackId)
                   ?.BasePackCode;

                var accStd = _adatDBContext.MasterApplicableAccountingStandards
                    .FirstOrDefault(x => x.Id == engCode.ApplicableAccountingStandardsId);

                var audStd = _adatDBContext.MasterApplicableAuditingStandards
                    .FirstOrDefault(x => x.Id == engCode.ApplicableAuditingStandardsId);

                var legStatus = _adatDBContext.MasterLegalStatuses
                    .FirstOrDefault(x => x.Id == engCode.LegalStatusId);


                var legCate = _adatDBContext.MasterLegalCompanyCategories
                    .FirstOrDefault(x => x.Id == legStatus.LegalStatusCategory)
                    ?.FullForm;

                var masterChecklistItems = _adatDBContext.MasterChecklistTypes
                    .Where(m => m.PackId == engPackName && m.AccStd == accStd.Value && m.AudStd == audStd.Acronym && m.LegalStatus == legCate)
                    .ToList();

                checkListResponseListDto checklistResp = new checkListResponseListDto();

                checklistResp.engCode = engCode.EngagementCode;
                checklistResp.engId = engCode.Id;

                checklistResp.sectionDetail  = new List<SectionDetailDto>();

                if (masterChecklistItems != null)
                {

/*                    var DocId = _adatDBContext.MasterChecklistTypes
                        .Where(x => x.ChecklistId == masterChecklistItems[0].ChecklistId)
                        .Select(x => x.DocId)
                        .FirstOrDefault();

                    var SectionCode = _adatDBContext.EngagementAfSectionDetailsConfigs.FirstOrDefault(x => x.EngagementCode == engCode.EngagementCode && x.DocumentCode == DocId )?.SectionCode;*/
                    // remove the section code
                    var engAfSection = _adatDBContext.EngagementAfSectionConfigs.Where(config => config.EngagementDetailsId == engCode.Id && config.InscopeFlg == true).ToList();

                    var sectionCodes = engAfSection.Select(x => x.SectionCode).ToList();

                    var engAfSectionDetails = _adatDBContext.EngagementAfSectionDetailsConfigs
                        .Where(x => x.EngagementCode == engCode.EngagementCode && sectionCodes.Contains(x.SectionCode) && x.DocumentType == Constants.CHKLT)
                        .ToList();

                    var engAfAllocation = _adatDBContext.EngagementAfSectionAllocations
                          .Where(x => x.EngagementDetailsId == engCode.Id)
                          .ToList();

                    var checkListBySectionCode = engAfSectionDetails.GroupBy(x => x.SectionCode);

                    var masterCheckList = _adatDBContext.MasterChecklists.ToList();

                   var checkListStatus =  _adatDBContext.EngagementChecklistStatuses
                            .Where(x =>  x.EngId == engCode.Id)
                            .ToList();

                    var engSignOff = _adatDBContext.EngagementAfSignOffDetails
                        .Where(x => x.EngagementCode == engCode.EngagementCode)
                        .ToList();

                    foreach (var sections in checkListBySectionCode)
                    {
                        SectionDetailDto sectionDetail = new SectionDetailDto();
                        sectionDetail.checklists = new List<checkListDto>();
                        var sectionConfigId = engAfSection.FirstOrDefault(x => x.SectionCode == sections.Key).Id;
                        var sectionAllocations = engAfAllocation.Where(x => x.EngAfsectionConfigId == sectionConfigId).ToList();

                        var preparerItems = sectionAllocations.Where(x => x.EngagementRoleId == Constants.Preparer).ToList();
                        var eqcrItems = sectionAllocations.Where(x => x.EngagementRoleId == Constants.EQCR_Reviewer1 || x.EngagementRoleId == Constants.EQCR_Reviewer2).ToList();
                        var reviewerItems = sectionAllocations.Where(x => x.EngagementRoleId == Constants.PrimaryReviewer || x.EngagementRoleId == Constants.Reviewer1 || x.EngagementRoleId == Constants.Reviewer2 || x.EngagementRoleId == Constants.Reviewer3 || x.EngagementRoleId == Constants.Reviewer4).ToList();

                        sectionDetail.preparers = await FrameUsers(preparerItems, engCode.AuditFirmClientDetailsId.Value);
                        sectionDetail.reviewers = await FrameUsers(reviewerItems, engCode.AuditFirmClientDetailsId.Value);
                        sectionDetail.eqcr = await FrameUsers(eqcrItems, engCode.AuditFirmClientDetailsId.Value);

                        foreach (var item in sections)
                        {

                            checkListDto checkListDetail = new checkListDto();
                            sectionDetail.sectionCode = item.SectionCode;
                            sectionDetail.sectionName = engAfSection.FirstOrDefault(x => x.SectionCode == item.SectionCode)?.SectionName;
                            checkListDetail.checklistId = masterChecklistItems.FirstOrDefault(x => x.DocId == item.DocumentCode)?.ChecklistId;
                            checkListDetail.checklistName = masterCheckList.FirstOrDefault(x => x.ChecklistId == checkListDetail.checklistId)?.ChecklistName;
                            checkListDetail.docId = item.DocumentCode;
                            checkListDetail.complianceStatus = checkListStatus.FirstOrDefault(x => x.ChecklistId == checkListDetail.checklistId)?.ComplianceStatus;
                            checkListDetail.applicability = checkListStatus.FirstOrDefault(x => x.ChecklistId == checkListDetail.checklistId)?.Applicability;
                            

                            var docSignOffDetails = engSignOff.Where(x => x.DocumentNumber == item.DocumentCode).Select(x=>x.SignedUserMailId).ToList();


                            checkListDetail.preparerSignoff = userInitailList(docSignOffDetails, sectionDetail.preparers);
                            checkListDetail.reviewerSignoff = userInitailList(docSignOffDetails, sectionDetail.reviewers);
                            checkListDetail.eqcrSignoff = userInitailList(docSignOffDetails, sectionDetail.eqcr);

                            /*var preparerMailList = sectionDetail.preparers.Select(x => x.userId).ToList();
                            checkListDetail.preparerSignoffTimestamp = engSignOff.Where(x => x.DocumentNumber == item.DocumentCode && preparerMailList.Contains(x.SignedUserMailId)).Select(x => x.SignedOffTimeStamp).ToList();

                            var reviewerMailList = sectionDetail.reviewers.Select(x => x.userId).ToList();
                            checkListDetail.reviewerSignoffTimestamp = engSignOff.Where(x => x.DocumentNumber == item.DocumentCode && reviewerMailList.Contains(x.SignedUserMailId)).Select(x => x.SignedOffTimeStamp).ToList();*/

                            var reviewerMailList = sectionDetail.reviewers.Select(x => x.userId).ToList();

                            // Create a list of pairs (SignedUserMailId, SignedOffTimeStamp)
                            var reviewerSignoffs = engSignOff
                                .Where(x => x.DocumentNumber == item.DocumentCode && reviewerMailList.Contains(x.SignedUserMailId))
                                .Select(x => new { sectionDetail.reviewers.FirstOrDefault(u => u.userId == x.SignedUserMailId)?.userInitials, x.SignedOffTimeStamp })
                                .ToList();

                            // Separate the pairs into two lists
                            checkListDetail.reviewerSignoff = reviewerSignoffs.Select(x => x.userInitials).ToList();
                            checkListDetail.reviewerSignoffTimestamp = reviewerSignoffs.Select(x => x.SignedOffTimeStamp).ToList();

                            // Do the same for preparerSignoff
                            var preparerMailList = sectionDetail.preparers.Select(x => x.userId).ToList();

                            var preparerSignoffs = engSignOff
                                .Where(x => x.DocumentNumber == item.DocumentCode && preparerMailList.Contains(x.SignedUserMailId))
                                .Select(x => new { sectionDetail.preparers.FirstOrDefault(u => u.userId == x.SignedUserMailId)?.userInitials, x.SignedOffTimeStamp })
                                .ToList();

                            checkListDetail.preparerSignoff = preparerSignoffs.Select(x => x.userInitials).ToList();
                            checkListDetail.preparerSignoffTimestamp = preparerSignoffs.Select(x => x.SignedOffTimeStamp).ToList();


                            var eqcrMailList = sectionDetail.eqcr.Select(x => x.userId).ToList();
                            checkListDetail.eqcrSignoffTimestamp = engSignOff.Where(x => x.DocumentNumber == item.DocumentCode && eqcrMailList.Contains(x.SignedUserMailId)).Select(x => x.SignedOffTimeStamp).ToList();

                            var engchecklist = _adatDBContext.EngagementChecklistStatuses.FirstOrDefault(x => x.ChecklistId == checkListDetail.checklistId);

                            /* if (engchecklist != null)
                             {
                                 checkListDetail.totalComments = _adatDBContext.EngagementReviewCommentRequests
                                     .Count(q => q.RiskStepCategory == Constants.Checklist && q.IsDeleted == false && q.RiskStepId == engchecklist.Id)
                                     .ToString();

                                 checkListDetail.openReviewComments = _adatDBContext.EngagementReviewCommentRequests
                                     .Count(q => q.RiskStepCategory == Constants.Checklist 
                                                 && q.IsDeleted == false
                                                 && (q.Status == Constants.Open || q.Status == Constants.Addressed || q.Status == Constants.ReOpen || q.Status == Constants.Verified)
                                                 && q.RiskStepId == engchecklist.Id)
                                     .ToString();
                             }*/

                            if (engchecklist != null)
                            {
                                    var comments = _adatDBContext.EngagementReviewCommentRequests
                                    .Where(q => q.RiskStepCategory == Constants.Checklist
                                                && q.IsDeleted == false
                                                && q.RiskStepId == engchecklist.Id)
                                    .ToList();

                                // Calculate totalComments
                                checkListDetail.totalComments = comments.Count.ToString();

                                // Calculate openReviewComments
                                checkListDetail.openReviewComments = comments
                                    .Count(q => q.RiskStepCategory == Constants.Checklist
                                                 && q.IsDeleted == false 
                                                 && (q.Status == Constants.Open
                                                || q.Status == Constants.Addressed
                                                || q.Status == Constants.ReOpen
                                                || q.Status == Constants.Verified)
                                                && q.RiskStepId == engchecklist.Id)
                                    .ToString();
                            }


                            sectionDetail.checklists.Add(checkListDetail);
                        }
                        checklistResp.sectionDetail.Add(sectionDetail);

                    }


                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                    response.Result = checklistResp;
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
            return response;
        }



    }
}