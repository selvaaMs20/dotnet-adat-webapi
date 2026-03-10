using ADAT.Application.ADONET.Interface;
using ADAT.Application.APIModels;
using ADAT.Application.APIModels.RiskRepo;
using ADAT.Application.APIModels.Webhook;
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
using Microsoft.Graph;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.News.DataModel;
using Newtonsoft.Json;
using OfficeOpenXml;
using PnP.Core.Services;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Threading;
using static ADAT.Application.Helper.ToastMessagesConstants;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using Constants = ADATAuditProcessApp.Helper.Constants;

namespace ADATAuditProcessApp.Repository
{
    public class RiskRepository : IRiskRepository
    {
        private readonly ADATDBContext _adatDBContext;
        private readonly APIErrorHelper _aPIErrorHelper;
        private readonly AppSettings _appSettings;

        private readonly ICommonService _commonService;
        private readonly IBLDal _bldal;

        public RiskRepository(ADATDBContext adatDBContext, APIErrorHelper aPIErrorHelper, ICommonService commonService, IOptions<AppSettings> appSettings, IBLDal bldal)// IConfiguration configuration)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _adatDBContext = adatDBContext ??
                throw new ArgumentNullException(nameof(adatDBContext));
            _commonService = commonService;
            _appSettings = appSettings.Value;
            _bldal = bldal;
        }

        public EngagementUabUpResponseDto GetEngUabUp(RiskRequestDto requestDto)
        {
            EngagementUabUpResponseDto response = new EngagementUabUpResponseDto();
            try
            {
                var EngagementRiskStatuses = _adatDBContext.EngagementRiskStatuses.Where(x => x.EngCode == requestDto.EngCode && x.ItemId == requestDto.ItemId && x.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower() && x.RiskProcess.ToLower() == requestDto.RiskProcess.ToLower()).FirstOrDefault();
                if (EngagementRiskStatuses != null)
                    if (EngagementRiskStatuses.Status == Constants.IP || EngagementRiskStatuses.Status == Constants.IPAR)
                        response.TotalStatus = Constants.IP;
                    else
                        response.TotalStatus = EngagementRiskStatuses.Status;

                RiskPermissionDto riskPermissionDto = CheckEngRolewithStatus(requestDto.EngCode, requestDto.ItemId, requestDto.ItemCategory, requestDto.userId, requestDto.RiskProcess);
                response.canView = riskPermissionDto.canView;
                response.canEdit = riskPermissionDto.canEdit;
                response.canEditReview = riskPermissionDto.canEditReview;
                response.roleId = riskPermissionDto.role;
                response.IsLastReviewer = riskPermissionDto.isLastReviewer;
                var engItems = _adatDBContext.EngagementUabUps.Where(x => x.EngCode == requestDto.EngCode && x.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower()).ToList();

                var engagemenUabUpDtoByQuestion = _adatDBContext.EngagementUabUps.Where(x => x.EngCode == requestDto.EngCode && x.ItemId == requestDto.ItemId && x.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower()
     && x.QuestionCategory.ToLower() == requestDto.QuestionCategory.ToLower() && x.ProcessId != null && x.ProcessId != string.Empty)
          .GroupBy(x => requestDto.QuestionCategory.ToLower() == Constants.AB.ToLower() ? x.QuestionId : x.ProcessId).ToList();

                List<EngUabUpResponseDto> engagemenUabUpDtos = new List<EngUabUpResponseDto>();

                if (engagemenUabUpDtoByQuestion != null && engagemenUabUpDtoByQuestion.Count > 0)
                {
                    var EngRisksForFSLevelAssigned = _adatDBContext.EngagementRisks.Where(x => x.EngCode == requestDto.EngCode).ToList();
                    var EngRisks = _adatDBContext.EngagementRisks.Where(x => x.EngCode == requestDto.EngCode && x.ItemId == requestDto.ItemId && x.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower()).ToList();
                    var EngRiskDetail = _adatDBContext.EngagementRiskDetails.Where(x => x.EngCode == requestDto.EngCode && (x.QuestionId != null || x.ProcessId != null)).ToList();
                    var EngagementMappingRiskBranches = _adatDBContext.EngagementMappingRiskBranches.Where(x => x.EngCode == requestDto.EngCode).ToList();
                    var EngagementAssertions = _adatDBContext.EngagementAssertionMappings.Where(x => x.EngCode == requestDto.EngCode && x.ItemId == requestDto.ItemId && x.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower()).ToList();
                    var MasterClassification = _adatDBContext.MasterClassifications.ToList();
                    var MasterAssertion = _adatDBContext.MasterAssertions.ToList();
                    var ENgagementBranches = _adatDBContext.EngagementBranchDetails.ToList();
                    var MasterProcess = _adatDBContext.MasterProcesses.ToList();
                    foreach (var item in engagemenUabUpDtoByQuestion)
                    {
                        var engagemenUabUpDto = AutoMapping.Mapper.Map<EngUabUpResponseDto>(item.First());
                        engagemenUabUpDto.EngProcessDetailResponseDtos = item.Select(k => new ProcessDto { ProcessId = k.ProcessId, ProcessName = k.ProcessName }).DistinctBy(k => new { ProcessId = k.ProcessId, ProcessName = k.ProcessName }).ToList();
                        engagemenUabUpDto.EngQuestionDetailResponseDtos = item.Select(k => new QuestionDto { QuestionId = k.QuestionId, QuestionName = k.QuestionName }).DistinctBy(k => new { QuestionId = k.QuestionId, QuestionName = k.QuestionName }).ToList();
                        List<string> ProcessIds = engagemenUabUpDto.EngProcessDetailResponseDtos.Select(k => k.ProcessId).Distinct().ToList();
                        List<string> QuestionIds = engagemenUabUpDto.EngQuestionDetailResponseDtos.Select(k => k.QuestionId).Distinct().ToList();
                        bool IsNewProcessOrQuestion = false;
                        if ((requestDto.QuestionCategory.ToLower() == Constants.AB.ToLower() && engagemenUabUpDto.EngQuestionDetailResponseDtos.Any(k => k.QuestionId.EndsWith("-C")))
                            || (requestDto.QuestionCategory.ToLower() == Constants.Process.ToLower() && engagemenUabUpDto.EngProcessDetailResponseDtos.Any(k => k.ProcessId.EndsWith("-C"))))
                            IsNewProcessOrQuestion = true;
                        engagemenUabUpDto.engagementFsRiskDtos = new List<EngagementRiskDetailResponseDto>();
                        List<EngagementRisk> EngRisksByProcessId = new List<EngagementRisk>();
                        if (requestDto.QuestionCategory.ToLower() == Constants.AB.ToLower() && IsNewProcessOrQuestion == true)
                            EngRisksByProcessId = EngRisks.Where(x => QuestionIds.Contains(x.QuestionId) && x.RiskCategory.ToLower() == engagemenUabUpDto.QuestionCategory.ToLower()).ToList();
                        else if (requestDto.QuestionCategory.ToLower() == Constants.Process.ToLower() && IsNewProcessOrQuestion == true)
                            EngRisksByProcessId = EngRisks.Where(x => ProcessIds.Contains(x.ProcessId) && x.RiskCategory.ToLower() == engagemenUabUpDto.QuestionCategory.ToLower()).ToList();
                        else
                        {
                            EngRisksByProcessId = requestDto.UabApplicability ?
                            EngRisks.Where(x => ProcessIds.Contains(x.ProcessId) && x.RiskCategory.ToLower() == engagemenUabUpDto.QuestionCategory.ToLower()).ToList() : EngRisks.Where(x => ProcessIds.Contains(x.ProcessId)).ToList();
                        }
                        foreach (var risks in EngRisksByProcessId)
                        {

                            var riskDetail = requestDto.UabApplicability ?
                               EngRiskDetail.Where(x => x.RiskId == risks.RiskId && x.RiskCategory.ToLower() == risks.RiskCategory.ToLower()).FirstOrDefault() : EngRiskDetail.Where(x => x.RiskId == risks.RiskId).FirstOrDefault();


                            if (riskDetail != null)
                            {
                                var EngagementRiskInfo = new EngagementRiskDetailResponseDto();
                                EngagementRiskInfo = AutoMapping.Mapper.Map<EngagementRiskDetailResponseDto>(riskDetail);
                                EngagementRiskInfo.Id = risks.Id;
                                EngagementRiskInfo.RiskDetailsId = _adatDBContext.EngagementRiskDetails.Where(x => x.EngCode == risks.EngCode && x.RiskId == risks.RiskId).Select(x => x.Id).FirstOrDefault();
                                // EngagementRiskInfo.Status = risks.Status;
                                EngagementRiskInfo.RiskType = risks.RiskType;
                                EngagementRiskInfo.IsRiskDetailExist = true;
                                EngagementRiskInfo.ProcessId = risks.ProcessId;
                                EngagementRiskInfo.ProcessName = MasterProcess.Where(x => x.ProcessId == risks.ProcessId).FirstOrDefault()?.ProcessName;
                                EngagementRiskInfo.FilledProcessId = riskDetail.ProcessId;
                                EngagementRiskInfo.FilledQuestionId = riskDetail.QuestionId;
                                if (requestDto.QuestionCategory == Constants.AB)
                                    if (riskDetail.ItemId == requestDto.ItemId && riskDetail.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower())
                                        EngagementRiskInfo.IsRiskEditable = true;
                                    else
                                        EngagementRiskInfo.IsRiskEditable = false;
                                else
                                    if (riskDetail.ItemId == requestDto.ItemId && riskDetail.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower())
                                    EngagementRiskInfo.IsRiskEditable = true;
                                else
                                    EngagementRiskInfo.IsRiskEditable = false;


                                //    EngagementRiskInfo.IsRiskEditable
                                EngagementRiskInfo.EngagementBranchDetailDtos = new List<EngBranchDetailDto>();
                                var RiskBranchMapping = EngagementMappingRiskBranches.Where(x => x.RiskId == risks.RiskId && x.EngCode == risks.EngCode).ToList();
                                if (RiskBranchMapping != null && RiskBranchMapping.Count > 0)
                                {
                                    List<EngBranchDetailDto> engagementBranchDetailDtos = new List<EngBranchDetailDto>();
                                    foreach (var RiskBranch in RiskBranchMapping)
                                    {
                                        EngBranchDetailDto engBranchDetailDto = new EngBranchDetailDto();
                                        engBranchDetailDto = AutoMapping.Mapper.Map<EngBranchDetailDto>(RiskBranch);
                                        engBranchDetailDto.BranchLocation = ENgagementBranches.Where(c => c.Id == RiskBranch.BranchId).FirstOrDefault()?.BranchLocation;
                                        engBranchDetailDto.EngagementCode = ENgagementBranches.Where(c => c.Id == RiskBranch.BranchId).FirstOrDefault()?.EngagementCode;
                                        engBranchDetailDto.EngagementDetailsId = ENgagementBranches.Where(c => c.Id == RiskBranch.BranchId).FirstOrDefault()?.EngagementDetailsId;
                                        engBranchDetailDto.AuditFirmClientDetailsId = ENgagementBranches.Where(c => c.Id == RiskBranch.BranchId).FirstOrDefault()?.AuditFirmClientDetailsId;
                                        engagementBranchDetailDtos.Add(engBranchDetailDto);
                                    }
                                    EngagementRiskInfo.EngagementBranchDetailDtos.AddRange(engagementBranchDetailDtos);

                                }

                                var EngagementAssertionList = EngagementAssertions.Where(x => x.RiskId == risks.RiskId).ToList();
                                EngagementRiskInfo.EngRiskAssertionsDtos = new List<EngRiskAssertionsDto>();
                                if (EngagementAssertionList != null && EngagementAssertionList.Count > 0)
                                {

                                    EngagementRiskInfo.EngRiskAssertionsDtos = AutoMapping.Mapper.Map<List<EngRiskAssertionsDto>>(EngagementAssertionList.ToList());
                                    foreach (var assertion in EngagementRiskInfo.EngRiskAssertionsDtos)
                                    {
                                        assertion.AssertionName = MasterAssertion.Where(x => x.AssertionId == assertion.AssertionId).FirstOrDefault()?.AssertionName;
                                        assertion.ClassificationName = MasterClassification.Where(x => x.Id == assertion.ClassificationId).FirstOrDefault()?.Classification;
                                    }
                                }


                                EngagementRiskInfo.FSLevelAssignedSectionDtos = new List<FsLevelAssignedSectionDto>();
                                var engagementrisks = requestDto.UabApplicability ?
                                    EngRisksForFSLevelAssigned.Where(x => x.RiskId == EngagementRiskInfo.RiskId && x.RiskCategory.ToLower() == EngagementRiskInfo.RiskCategory.ToLower()).ToList() : EngRisksForFSLevelAssigned.Where(x => x.RiskId == EngagementRiskInfo.RiskId).ToList();

                                if (engagementrisks != null && engagementrisks.Count > 0)
                                {
                                    foreach (var risk in engagementrisks)
                                    {
                                        var isNew = engItems.Where(x => x.ItemId == risk.ItemId && x.ItemName == risk.ItemName && x.ProcessId == risk.ProcessId).Select(x => x.Orgin).FirstOrDefault();
                                        EngagementRiskInfo.FSLevelAssignedSectionDtos.Add(new FsLevelAssignedSectionDto
                                        {
                                            ItemId = risk.ItemId,
                                            ItemName = risk.ItemName,
                                            isFSEditable = (riskDetail.ItemId == risk.ItemId) ? true : false,
                                            isNewFS = (!string.IsNullOrEmpty(isNew) && isNew != "ADAT") ? true : false

                                        });
                                    }
                                }
                                engagemenUabUpDto.engagementFsRiskDtos.Add(EngagementRiskInfo);

                            }
                            else
                            {
                                var newEngagementRiskInfo = new EngagementRiskDetailResponseDto();
                                newEngagementRiskInfo.RiskId = risks.RiskId;
                                newEngagementRiskInfo.EngCode = risks.EngCode;
                                newEngagementRiskInfo.RiskDetailsId = _adatDBContext.EngagementRiskDetails.Where(x => x.EngCode == risks.EngCode && x.RiskId == risks.RiskId).Select(x => x.Id).FirstOrDefault();
                                newEngagementRiskInfo.RiskCategory = risks.RiskCategory;
                                newEngagementRiskInfo.RiskDescription = risks.RiskDescription;
                                newEngagementRiskInfo.Id = risks.Id;
                                newEngagementRiskInfo.ProcessId = risks.ProcessId;
                                newEngagementRiskInfo.ProcessName = MasterProcess.Where(x => x.ProcessId == risks.ProcessId).FirstOrDefault()?.ProcessName;
                                //newEngagementRiskInfo.Status = risks.Status;
                                newEngagementRiskInfo.RiskType = risks.RiskType;
                                newEngagementRiskInfo.IsRiskDetailExist = false;

                                newEngagementRiskInfo.IsRiskEditable = true;

                                var fslevelAssignedTo = requestDto.UabApplicability ?
                                 EngRisksForFSLevelAssigned.Where(x => x.RiskId == risks.RiskId && x.RiskCategory.ToLower() == risks.RiskCategory.ToLower()).ToList() : EngRisksForFSLevelAssigned.Where(x => x.RiskId == risks.RiskId).ToList();
                                if (fslevelAssignedTo != null && fslevelAssignedTo.Count > 0)
                                {
                                    newEngagementRiskInfo.FSLevelAssignedSectionDtos = new List<FsLevelAssignedSectionDto>();
                                    foreach (var risk in fslevelAssignedTo)
                                    {
                                        var isNew = engItems.Where(x => x.ItemId == risk.ItemId && x.ItemName == risk.ItemName && x.ProcessId == risk.ProcessId).Select(x => x.Orgin).FirstOrDefault();
                                        newEngagementRiskInfo.FSLevelAssignedSectionDtos.Add(new FsLevelAssignedSectionDto
                                        {
                                            ItemId = risk.ItemId,
                                            ItemName = risk.ItemName,
                                            isNewFS = (!string.IsNullOrEmpty(isNew) && isNew != "ADAT") ? true : false,
                                            isFSEditable = true
                                        });
                                    }
                                }
                                engagemenUabUpDto.engagementFsRiskDtos.Add(newEngagementRiskInfo);
                            }
                        }

                        engagemenUabUpDtos.Add(engagemenUabUpDto);
                    }

                }
                response.EngagementFsUabUpDtos = engagemenUabUpDtos;
                int i = 1;
                int j = 1;
                foreach (var Item in response.EngagementFsUabUpDtos)
                {
                    Item.UIId = Item.QuestionCategory.ToLower() == Constants.AB.ToLower() ?
                        'Q' + i.ToString() : 'P' + i.ToString();
                    foreach (var risk in Item.engagementFsRiskDtos)
                    {
                        risk.uiid = 'R' + j.ToString();
                        j++;
                    }
                    i++;
                }
                return response;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public APIResponseDTO<EngagementUabResponseDto> GetEngUab(RiskRequestDto requestDto)
        {
            var apiResponse = new APIResponseDTO<EngagementUabResponseDto>();
            EngagementUabResponseDto response = new EngagementUabResponseDto();

            try
            {
                var engagementRiskStatuses = _adatDBContext.EngagementRiskStatuses
                    .FirstOrDefault(x => x.EngCode == requestDto.EngCode &&
                                         x.ItemId == requestDto.ItemId &&
                                         x.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower() &&
                                         x.RiskProcess.ToLower() == requestDto.RiskProcess.ToLower());

                response.TotalStatus = engagementRiskStatuses == null ? Constants.NoStatus :
                    (engagementRiskStatuses.Status == Constants.IP || engagementRiskStatuses.Status == Constants.IPAR ? Constants.IP : engagementRiskStatuses.Status);

                var isUcCompletedOnce = IsUcRiskProcessCompletedOnce(requestDto);

                response.isUcCompletedOnce = isUcCompletedOnce;


                RiskPermissionDto riskPermissionDto = CheckEngRolewithStatus(requestDto.EngCode, requestDto.ItemId, requestDto.ItemCategory, requestDto.userId, requestDto.RiskProcess);
                response.canView = riskPermissionDto.canView;
                response.canEdit = riskPermissionDto.canEdit;
                response.canEditReview = riskPermissionDto.canEditReview;
                response.roleId = riskPermissionDto.role;
                response.IsLastReviewer = riskPermissionDto.isLastReviewer;

                var engUabDetailsByQuestion = _adatDBContext.EngagementUabUps
                    .Where(x => x.EngCode == requestDto.EngCode &&
                                x.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower() &&
                                x.ItemId == requestDto.ItemId &&
                                x.QuestionCategory.ToLower() == Constants.AB.ToLower())
                    .GroupBy(x => x.QuestionId)
                    .ToList();

                if (engUabDetailsByQuestion != null && engUabDetailsByQuestion.Count > 0)
                {
                    var engRisksForFSLevelAssigned = _adatDBContext.EngagementRisks.Where(x => x.EngCode == requestDto.EngCode).ToList();
                    var engRisks = _adatDBContext.EngagementRisks
                        .Where(x => x.EngCode == requestDto.EngCode &&
                                    x.ItemId == requestDto.ItemId &&
                                    x.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower() &&
                                    x.RiskCategory.ToLower() == Constants.AB.ToLower()
                                    && x.RiskType.ToLower() == Constants.Originated.ToLower())
                        .ToList();

                    var engRiskDetail = _adatDBContext.EngagementRiskDetails
                        .Where(x => x.EngCode == requestDto.EngCode &&
                                    x.ItemId == requestDto.ItemId &&
                                    x.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower() &&
                                    x.RiskCategory.ToLower() == Constants.AB.ToLower() &&
                                    x.QuestionId != null && x.ProcessId != null)
                        .ToList();

                    var engagementMappingRiskBranches = _adatDBContext.EngagementMappingRiskBranches.Where(x => x.EngCode == requestDto.EngCode).ToList();
                    var engagementAssertions = _adatDBContext.EngagementAssertionMappings
                        .Where(x => x.EngCode == requestDto.EngCode &&
                                    x.ItemId == requestDto.ItemId &&
                                    x.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower())
                        .ToList();

                    var masterClassification = _adatDBContext.MasterClassifications.ToList();
                    var masterAssertion = _adatDBContext.MasterAssertions.ToList();
                    var engagementBranches = _adatDBContext.EngagementBranchDetails.Where(x => x.EngagementCode == requestDto.EngCode).ToList();
                    var masterProcess = _adatDBContext.MasterProcesses.ToList();
                    var masterQuestion = _adatDBContext.MasterQuestions.ToList();

                    List<EngUabResponseDto> engagemenUabDtos = new List<EngUabResponseDto>();

                    foreach (var item in engUabDetailsByQuestion)
                    {
                        var engagemenUabDto = AutoMapping.Mapper.Map<EngUabResponseDto>(item.First());

                        engagemenUabDto.EngQuestionDetailResponseDtos = item
                            .Select(k => new QuestionDto { QuestionId = k.QuestionId, QuestionName = k.QuestionName })
                            .DistinctBy(k => new { k.QuestionId, k.QuestionName })
                            .ToList();

                        engagemenUabDto.EngProcessDetailResponseDtos = item
                            .Select(k => new ProcessDto { ProcessId = k.ProcessId, ProcessName = k.ProcessName })
                            .DistinctBy(k => new { k.ProcessId, k.ProcessName })
                        .ToList();

                        //Earlier only the new questions risk will have question id Now all the risk in UAB will come with quetionid

                        engagemenUabDto.engagementFsRiskDtos = new List<EngagementRiskDetailResponseDto>();

                        var engRisksByQuestionId = engRisks.Where(x => x.QuestionId == engagemenUabDto.QuestionId &&
                                                                       x.RiskCategory.ToLower() == engagemenUabDto.QuestionCategory.ToLower())
                                                            .ToList();

                        foreach (var risks in engRisksByQuestionId)

                        {

                            var riskDetail = engRiskDetail.FirstOrDefault(x => x.RiskId == risks.RiskId &&
                                                                               x.RiskCategory.ToLower() == risks.RiskCategory.ToLower());

                            if (riskDetail != null)
                            {
                                var engagementRiskInfo = AutoMapping.Mapper.Map<EngagementRiskDetailResponseDto>(riskDetail);
                                engagementRiskInfo.Rommflag = risks.Rommflag;
                                engagementRiskInfo.Id = risks.Id;
                                engagementRiskInfo.RiskDetailsId = riskDetail?.Id;
                                engagementRiskInfo.RiskType = risks.RiskType;
                                engagementRiskInfo.IsRiskDetailExist = true;
                                engagementRiskInfo.ProcessId = risks.ProcessId;
                                engagementRiskInfo.ProcessName = masterProcess.FirstOrDefault(x => x.ProcessId == risks.ProcessId)?.ProcessName;
                                engagementRiskInfo.QuestionId = risks.QuestionId;
                                engagementRiskInfo.QuestionName = masterQuestion.FirstOrDefault(x => x.QuestionId == risks.QuestionId)?.Question;
                                engagementRiskInfo.FilledProcessId = riskDetail.ProcessId;
                                engagementRiskInfo.FilledQuestionId = riskDetail.QuestionId;
                                engagementRiskInfo.IsRiskEditable = IsRommEditable(risks , requestDto.RiskProcess);
                                var riskBranchMapping = engagementMappingRiskBranches
                                    .Where(x => x.RiskId == risks.RiskId && x.EngCode == risks.EngCode)
                                    .ToList();
                                engagementRiskInfo.IsControlAssigned = IsControlAssignedForRisk(risks.EngCode, risks.RiskId, risks.ItemId, risks.ItemCategory);
                                if (riskBranchMapping != null && riskBranchMapping.Any())
                                {
                                    engagementRiskInfo.EngagementBranchDetailDtos = riskBranchMapping
                                        .Select(riskBranch =>
                                        {
                                            var branchDetailDto = AutoMapping.Mapper.Map<EngBranchDetailDto>(riskBranch);
                                            var branch = engagementBranches.FirstOrDefault(c => c.Id == riskBranch.BranchId);
                                            if (branch != null)
                                            {
                                                branchDetailDto.BranchLocation = branch.BranchLocation;
                                                branchDetailDto.EngagementCode = branch.EngagementCode;
                                                branchDetailDto.EngagementDetailsId = branch.EngagementDetailsId;
                                                branchDetailDto.AuditFirmClientDetailsId = branch.AuditFirmClientDetailsId;
                                            }
                                            return branchDetailDto;
                                        }).ToList();
                                }

                                if (engagementAssertions != null && engagementAssertions.Any())
                                {
                                    engagementRiskInfo.EngRiskAssertionsDtos = engagementAssertions
                                        .Where(x => x.RiskId == risks.RiskId)
                                        .Select(assertion =>
                                        {
                                            var assertionDto = AutoMapping.Mapper.Map<EngRiskAssertionsDto>(assertion);
                                            assertionDto.AssertionName = masterAssertion
                                                .FirstOrDefault(x => x.AssertionId == assertion.AssertionId)?.AssertionName;
                                            assertionDto.ClassificationName = masterClassification
                                                .FirstOrDefault(x => x.Id == assertion.ClassificationId)?.Classification;
                                            return assertionDto;
                                        })
                                        .ToList();
                                }

                                //If UAB applicablity is not checked because this api only will call when the UAB applicablity is true
                                if (engRisksForFSLevelAssigned != null && engRisksForFSLevelAssigned.Any())
                                {
                                    engagementRiskInfo.FSLevelAssignedSectionDtos = engRisksForFSLevelAssigned
                                    .Where(x => x.RiskId == engagementRiskInfo.RiskId &&
                                                x.RiskCategory.ToLower() == engagementRiskInfo.RiskCategory.ToLower())
                                    .Select(risk =>
                                    {
                                        var isNew = item
                                            .Where(x => x.ItemId == risk.ItemId && x.ItemName == risk.ItemName && x.ProcessId == risk.ProcessId)
                                            .Select(x => x.Orgin)
                                            .FirstOrDefault();

                                        return new FsLevelAssignedSectionDto
                                        {
                                            ItemId = risk.ItemId,
                                            ItemName = risk.ItemName,
                                            isFSEditable = riskDetail.ItemId == risk.ItemId,
                                            isNewFS = !string.IsNullOrEmpty(isNew) && isNew.ToLower() != Constants.AdatOrgin.ToLower()
                                        };
                                    })
                                        .ToList();
                                }

                                engagemenUabDto.engagementFsRiskDtos.Add(engagementRiskInfo);
                            }
                            else
                            {
                                var newEngagementRiskInfo = new EngagementRiskDetailResponseDto
                                {
                                    RiskId = risks.RiskId,
                                    EngCode = risks.EngCode,
                                    RiskDetailsId = riskDetail?.Id,
                                    Rommflag = risks.Rommflag,
                                    RiskCategory = risks.RiskCategory,
                                    RiskDescription = risks.RiskDescription,
                                    Id = risks.Id,
                                    ProcessId = risks.ProcessId,
                                    ProcessName = masterProcess.FirstOrDefault(x => x.ProcessId == risks.ProcessId)?.ProcessName,
                                    QuestionId = risks.QuestionId,
                                    QuestionName = masterQuestion.FirstOrDefault(x => x.QuestionId == risks.QuestionId)?.Question,
                                    RiskType = risks.RiskType,
                                    IsRiskDetailExist = false,
                                    IsRiskEditable = IsRommEditable(risks , requestDto.RiskProcess),
                                    IsControlAssigned = IsControlAssignedForRisk(risks.EngCode, risks.RiskId, risks.ItemId, risks.ItemCategory),
                                    FSLevelAssignedSectionDtos = engRisksForFSLevelAssigned
                                        .Where(x => x.RiskId == risks.RiskId && x.RiskCategory.ToLower() == risks.RiskCategory.ToLower())
                                        .Select(risk =>
                                        {
                                            var isNew = item.Where(x => x.ItemId == risk.ItemId && x.ItemName == risk.ItemName && x.ProcessId == risk.ProcessId)
                                                            .Select(x => x.Orgin)
                                                            .FirstOrDefault();
                                            return new FsLevelAssignedSectionDto
                                            {
                                                ItemId = risk.ItemId,
                                                ItemName = risk.ItemName,
                                                isNewFS = !string.IsNullOrEmpty(isNew) && isNew.ToLower() != Constants.AdatOrgin.ToLower(),
                                                isFSEditable = true
                                            };
                                        })
                                        .ToList()
                                };

                                engagemenUabDto.engagementFsRiskDtos.Add(newEngagementRiskInfo);
                            }
                        }

                        engagemenUabDtos.Add(engagemenUabDto);
                    }

                    response.EngagementFsUabUpDtos = engagemenUabDtos;

                    int questionCounter = 1;

                    int riskCounter = 1;

                    foreach (var engagementUabItem in response.EngagementFsUabUpDtos)
                    {

                        engagementUabItem.UIId = $"Q{questionCounter}";

                        foreach (var riskItem in engagementUabItem.engagementFsRiskDtos)
                        {
                            riskItem.uiid = $"R{riskCounter}";
                            riskCounter++;
                        }
                        questionCounter++;
                    }


                    apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.SuccessCode, null, null);
                    apiResponse.Result = response;
                }
                else
                    apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.NotFoundCode, Constants.Eng_Details_Not_Found, null);
            }
            catch (Exception Ex)
            {
                _aPIErrorHelper.CreateErrorLogs(Ex.Message, Ex.StackTrace);
                apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.InternalServerErrorCode, null, Ex.Message);
            }

            return apiResponse;
        }
        private bool IsRommEditable(EngagementRisk engRisk , string RiskProcess)
        {
            bool _isRomEdit = true;
            if (engRisk.RiskType.Equals(Constants.Linked, StringComparison.OrdinalIgnoreCase))
            {
                var engRiskOrignate = _adatDBContext.EngagementRisks.Where(x =>
                    x.EngCode == engRisk.EngCode &&
                    x.RiskId == engRisk.RiskId &&
                    x.ItemCategory.ToLower() == Constants.ItemCategory.ToLower() &&
                    x.RiskType.ToLower() == Constants.Originated.ToLower()).ToList();

                if (engRiskOrignate.Count() > 0)
                    _isRomEdit = engRiskOrignate.FirstOrDefault().Rommflag == null ? false : engRiskOrignate.FirstOrDefault().Rommflag.Value;
            }
            else if (RiskProcess == Constants.UP && engRisk.RiskCategory == Constants.AB) {
                _isRomEdit = false;
            }
            return _isRomEdit;
        }
        private bool IsControlAssignedForRisk(string engCode, string riskId, string itemId, string itemCategory)
        {
            return _adatDBContext.EngagementControls.Any(x => x.EngCode == engCode && x.RiskId == riskId && x.ItemId == itemId && x.ItemCategory.ToLower() == itemCategory.ToLower() && x.Status == Constants.Assign);
        }

        public APIResponseDTO<EngagementUabUpResponseDto> GetEngUp(RiskRequestDto requestDto)
        {
            var apiResponse = new APIResponseDTO<EngagementUabUpResponseDto>();
            var response = new EngagementUabUpResponseDto();

            try
            {
                var engagementRiskStatuses = _adatDBContext.EngagementRiskStatuses
                    .FirstOrDefault(x => x.EngCode == requestDto.EngCode &&
                                         x.ItemId == requestDto.ItemId &&
                                         x.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower() &&
                                         x.RiskProcess.ToLower() == requestDto.RiskProcess.ToLower());

                if (engagementRiskStatuses != null)
                    response.TotalStatus = (engagementRiskStatuses.Status == Constants.IP || engagementRiskStatuses.Status == Constants.IPAR)
                            ? Constants.IP
                            : engagementRiskStatuses.Status;
                else
                    response.TotalStatus = Constants.NoStatus;

                var isUcCompletedOnce = IsUcRiskProcessCompletedOnce(requestDto);

                response.isUcCompletedOnce = isUcCompletedOnce;

                var riskPermissionDto = CheckEngRolewithStatus(
                    requestDto.EngCode, requestDto.ItemId, requestDto.ItemCategory, requestDto.userId, requestDto.RiskProcess);

                response.canView = riskPermissionDto.canView;
                response.canEdit = riskPermissionDto.canEdit;
                response.canEditReview = riskPermissionDto.canEditReview;
                response.roleId = riskPermissionDto.role;
                response.IsLastReviewer = riskPermissionDto.isLastReviewer;
                var engUpDetailsByProcess = new List<EngagementUabUp>();

                if (requestDto.UabApplicability)
                    engUpDetailsByProcess = _adatDBContext.EngagementUabUps
                        .Where(x => x.EngCode == requestDto.EngCode &&
                                    x.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower() &&
                                    x.ItemId == requestDto.ItemId && x.QuestionCategory.ToLower() == Constants.Process.ToLower())
                        .ToList();
                else
                    engUpDetailsByProcess = _adatDBContext.EngagementUabUps
                       .Where(x => x.EngCode == requestDto.EngCode &&
                                   x.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower() &&
                                   x.ItemId == requestDto.ItemId)
                       .ToList();


                if (engUpDetailsByProcess != null && engUpDetailsByProcess.Count > 0)
                {
                    var engRisksForFSLevelAssigned = _adatDBContext.EngagementRisks.Where(x => x.EngCode == requestDto.EngCode).ToList();

                    var engRisks = _adatDBContext.EngagementRisks
                        .Where(x => x.EngCode == requestDto.EngCode &&
                                    x.ItemId == requestDto.ItemId &&
                                    x.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower())
                        .ToList();



                    var engRiskDetail = _adatDBContext.EngagementRiskDetails
                        .Where(x => x.EngCode == requestDto.EngCode &&
                                    x.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower() &&
                                    x.QuestionId != null &&
                                    x.ProcessId != null)
                        .ToList();

                    var engagementMappingRiskBranches = _adatDBContext.EngagementMappingRiskBranches
                        .Where(x => x.EngCode == requestDto.EngCode)
                        .ToList();

                    var engagementAssertions = _adatDBContext.EngagementAssertionMappings
                        .Where(x => x.EngCode == requestDto.EngCode &&
                                    x.ItemId == requestDto.ItemId &&
                                    x.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower())
                        .ToList();

                    var masterClassification = _adatDBContext.MasterClassifications.ToList();

                    var masterAssertion = _adatDBContext.MasterAssertions.ToList();

                    var engagementBranches = _adatDBContext.EngagementBranchDetails
                        .Where(x => x.EngagementCode == requestDto.EngCode)
                        .ToList();

                    var masterProcess = _adatDBContext.MasterProcesses.ToList();

                    var masterQuestion = _adatDBContext.MasterQuestions.ToList();

                    var engagemenUpDtos = new List<EngUabUpResponseDto>();

                    var engUpDetailsByProcessId = engUpDetailsByProcess.GroupBy(x => x.ProcessId).ToList();

                    foreach (var processGroup in engUpDetailsByProcessId)
                    {
                        var firstProcess = processGroup.First();
                        var engagemenUpDto = AutoMapping.Mapper.Map<EngUabUpResponseDto>(firstProcess);

                        var processId = firstProcess.ProcessId;

                        var engRisksByProcessId = engRisks.Where(x => x.ProcessId == processId).ToList();

                        engagemenUpDto.engagementFsRiskDtos = new List<EngagementRiskDetailResponseDto>();

                        foreach (var risk in engRisksByProcessId)
                        {

                            var riskDetailByProcess = engRiskDetail.FirstOrDefault(x => x.RiskId == risk.RiskId);


                            if (riskDetailByProcess != null)
                            {
                                var engagementRiskInfo = AutoMapping.Mapper.Map<EngagementRiskDetailResponseDto>(riskDetailByProcess);
                                engagementRiskInfo.Rommflag = risk.Rommflag;
                                engagementRiskInfo.Id = risk.Id;
                                engagementRiskInfo.RiskDetailsId = riskDetailByProcess.Id;
                                engagementRiskInfo.RiskType = risk.RiskType;
                                engagementRiskInfo.IsRiskDetailExist = true;
                                engagementRiskInfo.ProcessId = risk.ProcessId;
                                engagementRiskInfo.ProcessName = masterProcess.FirstOrDefault(u => u.ProcessId == risk.ProcessId) == null ? firstProcess.ProcessName : masterProcess.FirstOrDefault(u => u.ProcessId == risk.ProcessId)?.ProcessName;
                                engagementRiskInfo.QuestionId = risk.QuestionId;
                                engagementRiskInfo.QuestionName = masterQuestion
                                    .FirstOrDefault(x => x.QuestionId == risk.QuestionId)?.Question;
                                engagementRiskInfo.FilledProcessId = riskDetailByProcess.ProcessId;
                                engagementRiskInfo.FilledQuestionId = riskDetailByProcess.QuestionId;
                                engagementRiskInfo.IsUabRisk = risk.RiskCategory.ToLower() == Constants.AB.ToLower();
                                engagementRiskInfo.IsRiskEditable = IsRommEditable(risk , requestDto.RiskProcess);
                                engagementRiskInfo.IsControlAssigned = IsControlAssignedForRisk(risk.EngCode, risk.RiskId, risk.ItemId, risk.ItemCategory);
                                engagementRiskInfo.FSLevelAssignedSectionDtos = FsLevelAssignedSectionDetails(engagementRiskInfo, engRisksForFSLevelAssigned, engUpDetailsByProcess, riskDetailByProcess.ItemId);
                                engagementRiskInfo.EngRiskAssertionsDtos = RiskAssertionDetails(engagementRiskInfo.RiskId, engagementAssertions, masterAssertion, masterClassification);
                                engagementRiskInfo.EngagementBranchDetailDtos = RiskBranchMappingDetails(engagementRiskInfo, engagementMappingRiskBranches, engagementBranches);
                                engagemenUpDto.engagementFsRiskDtos.Add(engagementRiskInfo);
                            }
                            else
                            {
                                var newEngagementRiskInfo = new EngagementRiskDetailResponseDto
                                {
                                    RiskId = risk.RiskId,
                                    EngCode = risk.EngCode,
                                    RiskDetailsId = engRiskDetail.FirstOrDefault(x => x.RiskId == risk.RiskId)?.Id,
                                    RiskCategory = risk.RiskCategory,
                                    Rommflag = risk.Rommflag,
                                    IsRiskFraud = engRiskDetail.FirstOrDefault(x => x.RiskId == risk.RiskId)?.IsRiskFraud,
                                    Justification = engRiskDetail.FirstOrDefault(x => x.RiskId == risk.RiskId)?.Justification,
                                    FilledProcessId = engRiskDetail.FirstOrDefault(x => x.RiskId == risk.RiskId)?.ProcessId,
                                    FilledQuestionId = engRiskDetail.FirstOrDefault(x => x.RiskId == risk.RiskId)?.QuestionId,
                                    RiskDescription = risk.RiskDescription,
                                    IsUabRisk = risk.RiskCategory.ToLower() == Constants.AB.ToLower(),
                                    Id = risk.Id,
                                    ProcessId = risk.ProcessId,
                                    ProcessName = masterProcess.FirstOrDefault(u => u.ProcessId == risk.ProcessId) == null ? firstProcess.ProcessName : masterProcess.FirstOrDefault(u => u.ProcessId == risk.ProcessId)?.ProcessName,
                                    QuestionId = risk.QuestionId,
                                    QuestionName = masterQuestion.FirstOrDefault(x => x.QuestionId == risk.QuestionId)?.Question,
                                    RiskType = risk.RiskType,
                                    IsRiskDetailExist = false,
                                    IsRiskEditable = IsRommEditable(risk , requestDto.RiskProcess),
                                    IsControlAssigned = IsControlAssignedForRisk(risk.EngCode, risk.RiskId, risk.ItemId, risk.ItemCategory)

                                };
                                newEngagementRiskInfo.FSLevelAssignedSectionDtos = FsLevelAssignedSectionDetails(newEngagementRiskInfo, engRisksForFSLevelAssigned, engUpDetailsByProcess, engRiskDetail.FirstOrDefault(x => x.RiskId == risk.RiskId)?.ItemId);
                                newEngagementRiskInfo.EngRiskAssertionsDtos = RiskAssertionDetails(risk.RiskId, engagementAssertions, masterAssertion, masterClassification);
                                newEngagementRiskInfo.EngagementBranchDetailDtos = RiskBranchMappingDetails(newEngagementRiskInfo, engagementMappingRiskBranches, engagementBranches);
                                engagemenUpDto.engagementFsRiskDtos.Add(newEngagementRiskInfo);
                            }
                        }

                        engagemenUpDtos.Add(engagemenUpDto);
                    }

                    response.EngagementFsUabUpDtos = engagemenUpDtos;

                    int processCounter = 1;
                    int riskCounter = 1;

                    foreach (var engagementItem in response.EngagementFsUabUpDtos)
                    {
                        engagementItem.UIId = $"P{processCounter}";

                        foreach (var riskItem in engagementItem.engagementFsRiskDtos)
                        {
                            riskItem.uiid = $"R{riskCounter}";
                            riskCounter++;
                        }

                        processCounter++;
                    }


                    apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.SuccessCode, null, null);
                    apiResponse.Result = response;
                }
                else
                    apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.NotFoundCode, Constants.Eng_Details_Not_Found, null);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.InternalServerErrorCode, null, ex.Message);
            }

            return apiResponse;
        }

        private List<FsLevelAssignedSectionDto>? FsLevelAssignedSectionDetails(EngagementRiskDetailResponseDto engagementRiskInfo, List<EngagementRisk> engRisksForFSLevelAssigned, List<EngagementUabUp> engUpDetailsByProcess, string itemid)
        {
            var result = new List<FsLevelAssignedSectionDto>();
            if (engRisksForFSLevelAssigned.Any())
            {
                result = engRisksForFSLevelAssigned
                .Where(x => x.RiskId == engagementRiskInfo.RiskId &&
                            x.RiskCategory.ToLower() == engagementRiskInfo.RiskCategory.ToLower())
                .Select(riskFS => new FsLevelAssignedSectionDto
                {
                    ItemId = riskFS.ItemId,
                    ItemName = riskFS.ItemName,
                    isFSEditable = itemid == riskFS.ItemId,
                    isNewFS = engUpDetailsByProcess
                                 .FirstOrDefault(x => x.ItemId == riskFS.ItemId && x.ItemName == riskFS.ItemName &&
                                  x.ProcessId == riskFS.ProcessId)?.Orgin.ToLower() != Constants.AdatOrgin.ToLower(),
                }).ToList();
            }
            return result;
        }

        private List<EngRiskAssertionsDto>? RiskAssertionDetails(string? riskId, List<EngagementAssertionMapping> engagementAssertions, List<MasterAssertion> masterAssertion, List<MasterClassification> masterClassification)
        {
            var result = new List<EngRiskAssertionsDto>();
            if (engagementAssertions.Any())
            {
                result = engagementAssertions
                    .Where(x => x.RiskId == riskId)
                    .Select(assertion =>
                    {
                        var assertionDto = AutoMapping.Mapper.Map<EngRiskAssertionsDto>(assertion);
                        assertionDto.AssertionName = masterAssertion
                            .FirstOrDefault(x => x.AssertionId == assertion.AssertionId)?.AssertionName;
                        assertionDto.ClassificationName = masterClassification
                            .FirstOrDefault(x => x.Id == assertion.ClassificationId)?.Classification;
                        return assertionDto;
                    })
                    .ToList();
            }
            return result;
        }

        private List<EngBranchDetailDto>? RiskBranchMappingDetails(EngagementRiskDetailResponseDto riskDetailInfo, List<EngagementMappingRiskBranch> engagementMappingRiskBranches, List<EngagementBranchDetail> engagementBranches)
        {
            var result = new List<EngBranchDetailDto>();
            var riskBranchMapping = engagementMappingRiskBranches
                                                    .Where(x => x.RiskId == riskDetailInfo.RiskId && x.EngCode == riskDetailInfo.EngCode)
                                                    .ToList();

            if (riskBranchMapping.Any())
            {
                result = riskBranchMapping
                    .Select(riskBranch =>
                    {
                        var branchDetailDto = AutoMapping.Mapper.Map<EngBranchDetailDto>(riskBranch);
                        var branch = engagementBranches.FirstOrDefault(c => c.Id == riskBranch.BranchId);
                        if (branch != null)
                        {
                            branchDetailDto.BranchLocation = branch.BranchLocation;
                            branchDetailDto.EngagementCode = branch.EngagementCode;
                            branchDetailDto.EngagementDetailsId = branch.EngagementDetailsId;
                            branchDetailDto.AuditFirmClientDetailsId = branch.AuditFirmClientDetailsId;
                        }
                        return branchDetailDto;
                    }).ToList();
            }
            return result;
        }

        private bool IsUcRiskProcessCompletedOnce(RiskRequestDto requestDto)
        {
            var ucCompletedOnce = _adatDBContext.EngagementRiskStatuses
                                  .FirstOrDefault(x => x.EngCode == requestDto.EngCode &&
                                  x.ItemId == requestDto.ItemId &&
                                  x.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower() &&
                                  x.RiskProcess.ToLower() == Constants.UC.ToLower())?.IsCompletedOnce;

            return ucCompletedOnce.HasValue && ucCompletedOnce.Value;
        }


        public RiskPermissionDto CheckEngRolewithStatus(string EngCode, string ItemId, string ItemCategory, string UserId, string RiskProcess)
        {
            RiskPermissionDto response = new RiskPermissionDto();
            response.canView = true;
            response.canEdit = false;
            var engagementRiskStatus = new EngagementRiskStatus();
            engagementRiskStatus = _adatDBContext.EngagementRiskStatuses.FirstOrDefault(c => c.EngCode == EngCode && c.ItemId == ItemId && c.ItemCategory.ToLower() == ItemCategory.ToLower() && c.RiskProcess.ToLower() == RiskProcess.ToLower());

            if (engagementRiskStatus != null)
            {
                var engdetail = _adatDBContext.EngagementDetails.FirstOrDefault(x => x.EngagementCode == engagementRiskStatus.EngCode);

                if (engdetail != null)
                {
                    var sectionConfigDetail = _adatDBContext.EngagementAfSectionConfigs.FirstOrDefault(c => c.EngagementDetailsId == engdetail.Id && c.SectionCode == engagementRiskStatus.ItemId);

                    if (sectionConfigDetail != null)
                    {
                        var SectionAllocation = _adatDBContext.EngagementAfSectionAllocations.FirstOrDefault(x => x.EngAfsectionConfigId == sectionConfigDetail.Id && x.EngagementCode == EngCode
        && x.UserId == UserId);

                        if (SectionAllocation != null)
                        {

                            response.role = SectionAllocation.EngagementRoleId.Value;
                            if ((SectionAllocation.EngagementRoleId == Constants.Preparer && (engagementRiskStatus.Status == Constants.IP || engagementRiskStatus.Status == Constants.IPAR || engagementRiskStatus.Status == Constants.NotStarted || engagementRiskStatus.Status == Constants.Completed)) //Not completed
                                || (SectionAllocation.EngagementRoleId == Constants.PrimaryReviewer && engagementRiskStatus.Status == Constants.PR)
                                || (SectionAllocation.EngagementRoleId == Constants.Reviewer1 && engagementRiskStatus.Status == Constants.R1)
                                || (SectionAllocation.EngagementRoleId == Constants.Reviewer2 && engagementRiskStatus.Status == Constants.R2)
                                || (SectionAllocation.EngagementRoleId == Constants.Reviewer3 && engagementRiskStatus.Status == Constants.R3)
                                || (SectionAllocation.EngagementRoleId == Constants.Reviewer4 && engagementRiskStatus.Status == Constants.R4)
                                || (SectionAllocation.EngagementRoleId == Constants.EQCR_Reviewer1 && (engagementRiskStatus.Status == Constants.IPEQCR1))
                                || (SectionAllocation.EngagementRoleId == Constants.EQCR_Reviewer2 && (engagementRiskStatus.Status == Constants.IPEQCR2)))
                                response.canEdit = true;

                            var LastRoleId = _adatDBContext.EngagementAfSectionAllocations.Where(x => x.EngAfsectionConfigId == sectionConfigDetail.Id).OrderByDescending(m => m.EngagementRoleId).Select(k => k.EngagementRoleId).FirstOrDefault();
                            response.isLastReviewer = LastRoleId.HasValue && SectionAllocation.EngagementRoleId == LastRoleId ? true : false;

                            if ((SectionAllocation.EngagementRoleId == Constants.EQCR_Reviewer1 || SectionAllocation.EngagementRoleId == Constants.EQCR_Reviewer2) && (engagementRiskStatus.Status != Constants.IP && engagementRiskStatus.Status != Constants.NotStarted))
                                response.canEditReview = true;
                            else
                                response.canEditReview = false;
                        }
                    }
                }
            }
            else
            {
                response.canEdit = false;
            }
            return response;
        }


        public APIResponseDTO<List<EngagementRiskAbItprDto>> GetRiskDashBoardDetails(string engCode, string itemCategory)
        {
            var response = new APIResponseDTO<List<EngagementRiskAbItprDto>>();

            try
            {
                var responseDto = AutoMapping.Mapper.Map<List<EngagementRiskStatusDto>>(_adatDBContext.EngagementRiskStatuses
                    .Where(x => x.EngCode == engCode && x.ItemCategory.ToLower() == itemCategory.ToLower() && x.ItemId != Constants.ITPRItemId) // excluding IT element in AB
                    .ToList());

                var riskProcessItems = responseDto.GroupBy(x => x.ItemId).ToList();
                List<EngagementRiskAbItprDto> riskItems = new List<EngagementRiskAbItprDto>();
                List<EngagementRisk> engagementRisks = _adatDBContext.EngagementRisks
                    .Where(k => k.EngCode == engCode && k.ItemCategory.ToLower() == itemCategory.ToLower() && k.Rommflag.HasValue && k.Rommflag.Value)
                    .ToList();

                foreach (var items in riskProcessItems)
                {
                    EngagementRiskAbItprDto risktItem = new EngagementRiskAbItprDto();
                    risktItem.EngCode = engCode;
                    risktItem.ItemId = items.Key.ToString();
                    foreach (var risk in items)
                    {
                        risktItem.ItemName = risk.ItemName;
                        switch (risk.RiskProcess.ToUpper())
                        {
                            case Constants.UAB:
                                risktItem.Uabstatus = risk.Status;
                                risktItem.IsUabCompleteOnce = risk.IsCompletedOnce;
                                break;
                            case Constants.UP:
                                risktItem.Upstatus = risk.Status;
                                risktItem.IsUpCompleteOnce = risk.IsCompletedOnce;
                                break;
                            case Constants.UC:
                                risktItem.Ucstatus = risk.Status;
                                risktItem.IsUcEnabled = engagementRisks.Any(k => k.ItemId == risk.ItemId);
                                risktItem.IsUcCompleteOnce = risk.IsCompletedOnce;
                                break;
                            case Constants.DI:
                                risktItem.Distatus = risk.Status;
                                risktItem.IsDiCompleteOnce = risk.IsCompletedOnce;
                                break;
                            case Constants.APAOE:
                                risktItem.Apaoestatus = risk.Status;
                                risktItem.IsApaoeCompleteOnce = risk.IsCompletedOnce;
                                break;
                            case Constants.APAST:
                                risktItem.Apaststatus = risk.Status;
                                risktItem.IsApastCompleteOnce = risk.IsCompletedOnce;
                                break;
                            case Constants.APA:
                                risktItem.ApaStatus = risk.Status;
                                risktItem.IsApaCompleteOnce = risk.IsCompletedOnce;
                                break;
                            case Constants.OET:
                                risktItem.Oetstatus = risk.Status;
                                break;
                            case Constants.STA:
                                risktItem.Ststatus = risk.Status;
                                break;
                        }

                    }

                    risktItem.OverallStatus = CheckOverAllStatus(risktItem);
                    riskItems.Add(risktItem);
                    response.Result = riskItems;
                }

                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = riskItems;


            }
            catch (Exception Ex)
            {
                _aPIErrorHelper.CreateErrorLogs(Ex.Message, Ex.StackTrace);

                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, Ex.Message);

            }
            return response;
        }

        private int? CheckOverAllStatus(EngagementRiskAbItprDto riskItem)
        {
            var statuses = new List<int?> { riskItem.Uabstatus, riskItem.Upstatus, riskItem.Ucstatus, riskItem.Distatus, riskItem.ApaStatus, riskItem.Apaoestatus, riskItem.Apaststatus, riskItem.Oetstatus, riskItem.Ststatus };

            if (statuses.All(s => s == Constants.NotStarted || s == Constants.NotApplicable))
                return Constants.NotStarted;

            if (statuses.All(s => s == Constants.Completed || s == Constants.NotApplicable))
                return Constants.Completed;

            return Constants.IP;
        }


        private int getNextRole(int engSecId, int currentRole)
        {
            int NextRoleId = 0;
            try
            {
                var engSecAlloation = _adatDBContext.EngagementAfSectionAllocations.Where(x => x.EngAfsectionConfigId == engSecId).OrderBy(m => m.EngagementRoleId).ToList();
                List<int> EngRoleList = engSecAlloation.Select(x => x.EngagementRoleId.Value).ToList();
                int index = EngRoleList.BinarySearch(currentRole);
                if (index >= 0)
                {
                    NextRoleId = EngRoleList[index + 1];
                }
            }
            catch (ArgumentOutOfRangeException agex)
            {
                NextRoleId = Constants.Completed;
            }
            catch (Exception ex)
            {
                throw;
            }
            return NextRoleId;
        }

        private bool setOverAllStatus(string engCode, string userId, string itemId, string itemCategory, string riskProcess, int status)
        {
            try
            {
                var riskstatusupdation = _adatDBContext.EngagementRiskStatuses.FirstOrDefault(x => x.EngCode == engCode && x.ItemId == itemId && x.ItemCategory.ToLower() == itemCategory.ToLower() && x.RiskProcess.ToLower() == riskProcess.ToLower());
                if (riskstatusupdation != null)
                {
                    var engDetail = _adatDBContext.EngagementDetails.FirstOrDefault(x => x.EngagementCode == engCode);

                    if (status == Constants.UISendBack)
                        riskstatusupdation.Status = Constants.IPAR;
                    else if (status == Constants.UISubmit)
                    {
                        if (engDetail != null)
                        {
                            var engSec = _adatDBContext.EngagementAfSectionConfigs.FirstOrDefault(x => x.EngagementDetailsId == engDetail.Id && x.SectionCode == itemId);
                            if (engSec != null)
                            {
                                var engSecAlloation = _adatDBContext.EngagementAfSectionAllocations.Where(x => x.EngAfsectionConfigId == engSec.Id).OrderBy(m => m.EngagementRoleId).ToList();
                                List<int> engRoleList = engSecAlloation.Select(x => x.EngagementRoleId.Value).ToList();
                                var currentUser = engSecAlloation.FindLast(x => x.UserId == userId);
                                if (currentUser != null)
                                {
                                    if (currentUser.EngagementRoleId == engSecAlloation[engSecAlloation.Count - 1].EngagementRoleId)
                                    {
                                        riskstatusupdation.Status = Constants.Completed;
                                        riskstatusupdation.IsCompletedOnce = true;
                                    }   
                                    else
                                    {
                                        int nextRoleId = getNextRole(engSec.Id, currentUser.EngagementRoleId.Value);
                                        switch (nextRoleId)
                                        {
                                            case Constants.PrimaryReviewer:
                                                riskstatusupdation.Status = Constants.PR;
                                                break;
                                            case Constants.Reviewer1:
                                                riskstatusupdation.Status = Constants.R1;
                                                break;
                                            case Constants.Reviewer2:
                                                riskstatusupdation.Status = Constants.R2;
                                                break;
                                            case Constants.Reviewer3:
                                                riskstatusupdation.Status = Constants.R3;
                                                break;
                                            case Constants.Reviewer4:
                                                riskstatusupdation.Status = Constants.R4;
                                                break;
                                            case Constants.EQCR_Reviewer1:
                                                riskstatusupdation.Status = Constants.IPEQCR1;
                                                break;
                                            case Constants.EQCR_Reviewer2:
                                                riskstatusupdation.Status = Constants.IPEQCR2;
                                                break;
                                            case Constants.Completed:
                                                riskstatusupdation.Status = Constants.Completed;
                                                riskstatusupdation.IsCompletedOnce = true;
                                                break;
                                            default:
                                                riskstatusupdation.Status = Constants.NotStarted;
                                                break;

                                        }
                                    }
                                }
                                if (riskProcess.ToLower() != Constants.UAB.ToLower() && riskProcess.ToLower() != Constants.UP.ToLower())
                                    CreateEngagementRiskSubmissionStatus(engCode, itemId, itemCategory, riskProcess, riskstatusupdation.Status, userId, engDetail.AuditFileBasePackId, (int)(currentUser.EngagementRoleId));
                            }
                        }
                    }
                    else if (status == Constants.UIInProgress)
                    {
                        if (engDetail != null)
                        {
                            var engSec = _adatDBContext.EngagementAfSectionConfigs.Where(x => x.EngagementDetailsId == engDetail.Id && x.SectionCode == itemId).FirstOrDefault();
                            if (engSec != null)
                            {
                                var engSecAlloation = _adatDBContext.EngagementAfSectionAllocations.Where(x => x.EngAfsectionConfigId == engSec.Id).OrderBy(m => m.EngagementRoleId).ToList();
                                List<int> engRoleList = engSecAlloation.Select(x => x.EngagementRoleId.Value).ToList();
                                var currentUser = engSecAlloation.FindLast(x => x.UserId == userId);
                                if (currentUser.EngagementRoleId == Constants.Preparer && riskstatusupdation?.Status == Constants.NotStarted)
                                    riskstatusupdation.Status = Constants.IP;
                                else
                                    riskstatusupdation.Status = riskstatusupdation.Status;
                            }
                        }
                    }
                    
                    _adatDBContext.EngagementRiskStatuses.Update(riskstatusupdation).Property(p => p.Id).IsModified = false;
                    _adatDBContext.SaveChanges();
                    if (riskstatusupdation.Status == Constants.Completed)
                    {
                        riskstatusupdation.IsCompletedOnce = true;
                        MoveABDataBasedOnRiskStep(engCode, userId, itemId, itemCategory, riskProcess);
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;//To add error logs into table
            }
            return true;
        }
        private void MoveABDataBasedOnRiskStep(string engCode, string userId, string itemId, string itemCategory, string riskProcess)
        {
            switch (riskProcess)
            {
                case Constants.UP:
                    var upStatus = _adatDBContext.EngagementRiskStatuses.FirstOrDefault(x => x.EngCode == engCode && x.ItemId == itemId && x.ItemCategory == itemCategory && x.RiskProcess == riskProcess)?.Status;
                    if (upStatus != Constants.NotStarted && upStatus != Constants.Inprogress && upStatus != null)
                        MoveToUC(engCode, itemId, itemCategory, userId);
                    break;
                case Constants.UC:
                    var currentStatus = _adatDBContext.EngagementRiskStatuses.FirstOrDefault(x => x.EngCode == engCode && x.ItemId == itemId && x.ItemCategory == itemCategory && x.RiskProcess == riskProcess)?.Status;
                    if (currentStatus != Constants.NotStarted && currentStatus != Constants.Inprogress && currentStatus != null)
                        MoveToDI(engCode, itemId, itemCategory, userId);
                    break;
                case Constants.DI:
                    var diStatus = _adatDBContext.EngagementRiskStatuses.FirstOrDefault(x => x.EngCode == engCode && x.ItemId == itemId && x.ItemCategory == itemCategory && x.RiskProcess == riskProcess)?.Status;
                    if (diStatus != Constants.NotStarted && diStatus != Constants.Inprogress && diStatus != null)
                    {
                        MoveToAPOE(engCode, itemId, itemCategory, userId);
                        MoveToAPST(engCode, itemId, itemCategory, userId);
                    }
                    break;
                case Constants.APA:

                    var apaStatus = _adatDBContext.EngagementRiskStatuses.FirstOrDefault(x => x.EngCode == engCode && x.ItemId == itemId && x.ItemCategory == itemCategory && x.RiskProcess == Constants.APA)?.Status;

                    if (apaStatus == Constants.Completed)
                    {
                        MoveToOE(engCode, itemId, itemCategory, userId);
                        if (itemCategory.ToLower() == Constants.Section.ToLower())
                            MoveToST(engCode, itemId, itemCategory, userId);
                    }
                    break;
                default:
                    break;

            }
        }

        public void MoveToUC(string engCode, string itemId, string itemCategory, string userId)
        {
            try
            {
                var riskIds = _adatDBContext.EngagementRisks.Where(x => x.EngCode == engCode && x.ItemId == itemId && x.ItemCategory.ToLower() == itemCategory.ToLower() && x.Rommflag.HasValue && x.Rommflag.Value).Select(c => c.RiskId).ToList();
                var masterMappingControls = _adatDBContext.MasterMappingControls.ToList();
                List<EngagementControl> engagementcontrol = new List<EngagementControl>();

                foreach (var riskId in riskIds)
                {
                    if (!_adatDBContext.EngagementControls.Any(k => k.EngCode == engCode && k.ItemId == itemId && k.ItemCategory.ToLower() == itemCategory.ToLower() && k.RiskId == riskId))
                    {
                        var mappingControlByRiskId = masterMappingControls.Where(x => x.RiskId == riskId).ToList();
                        foreach (var mappingControl in mappingControlByRiskId)
                        {
                            EngagementControl engagementControl = new EngagementControl();
                            engagementControl.EngCode = engCode;
                            engagementControl.ItemId = itemId;
                            engagementControl.ItemCategory = Constants.Section;
                            engagementControl.RiskId = riskId;
                            engagementControl.ControlId = mappingControl.ControlId;
                            engagementControl.CreatedTimestamp = DateTime.Now;
                            engagementControl.CreatedUserId = userId;
                            engagementControl.Status = Constants.NotStarted;
                            engagementcontrol.Add(engagementControl);
                        }
                    }
                }
                _adatDBContext.EngagementControls.AddRange(engagementcontrol);
                _adatDBContext.SaveChanges();

                var engControlIds = _adatDBContext.EngagementControls.Where(k => k.EngCode == engCode && k.ItemId == itemId && k.ItemCategory.ToLower() == itemCategory.ToLower()).Select(k => k.ControlId).Distinct().ToList();
                var masterMappingIUCs = _adatDBContext.MasterMappingIucs.Where(k => engControlIds.Contains(k.ControlId)).ToList();
                var existingEngIUCs = _adatDBContext.EngagementIucs.Where(k => k.EngCode == engCode && engControlIds.Contains(k.CtrlId)).ToList();
                if (masterMappingIUCs != null && masterMappingIUCs.Count > 0)
                {
                    List<EngagementIuc> engagementIucs = new List<EngagementIuc>();
                    foreach (var iuc in masterMappingIUCs)
                    {
                        if (!existingEngIUCs.Any(k => k.CtrlId == iuc.ControlId && k.Iucid == iuc.IucId))
                        {
                            engagementIucs.Add(new EngagementIuc
                            {
                                EngCode = engCode,
                                CtrlId = iuc.ControlId,
                                Iucid = iuc.IucId,
                                CreatedTimestamp = DateTime.UtcNow
                            });
                        }
                    }
                    _adatDBContext.EngagementIucs.AddRange(engagementIucs);
                    _adatDBContext.SaveChanges();
                }

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        private void CreateEngagementRiskSubmissionStatus(string engCode, string itemId, string itemCategory, string riskProcess, int? status, string userId, int? packId, int RoleID)
        {
            var engRiskSubmissionStatus = new EngagementAfSignOffDetail();

            engRiskSubmissionStatus.EngagementCode = engCode;
            engRiskSubmissionStatus.DocumentNumber = GetDocumentNumber(engCode, itemId, riskProcess);
            engRiskSubmissionStatus.SignOffVersionId = GenerateSignOffVersionId(engCode, engRiskSubmissionStatus.DocumentNumber);
            engRiskSubmissionStatus.SignedUserMailId = userId;
            engRiskSubmissionStatus.SignedOffTimeStamp = DateTime.UtcNow;
            var commentsCounts = GetTotalComments(engCode, itemId, itemCategory, riskProcess);
            engRiskSubmissionStatus.TotalReviewComments = commentsCounts.TotalReviewComments;
            engRiskSubmissionStatus.TotalReviewCommentsClosed = commentsCounts.TotalClosedReviewComments;
            _adatDBContext.EngagementAfSignOffDetails.Add(engRiskSubmissionStatus);
            _adatDBContext.SaveChanges();

        }

        private int? GenerateSignOffVersionId(string engCode, string? documentCode)
        {

            int? signOffVersionId = null;

            var existingSignOffVersionId = _adatDBContext.EngagementAfSignOffDetails.Where(v => v.EngagementCode == engCode
            && v.DocumentNumber == documentCode).Max(v => v.SignOffVersionId);

            signOffVersionId = existingSignOffVersionId.HasValue ? existingSignOffVersionId.Value + 1 : 1;

            return signOffVersionId;
        }
        private ReviewCommentsCounts GetTotalComments(string engCode, string itemId, string itemCategory, string riskProcess)
        {
            var reviewCommentsCounts = new ReviewCommentsCounts();

            var commentRequests = _adatDBContext.EngagementReviewCommentRequests
                                 .Where(x => x.EngCode == engCode && x.ItemId == itemId && x.ItemCategory == itemCategory);

            switch (riskProcess.ToUpper())
            {
                case Constants.UC:
                    commentRequests = commentRequests.Where(x => x.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.AB.ToLower() ||
                                                                 x.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.RiskAB.ToLower() ||
                                                                 x.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.Process.ToLower() ||
                                                                 x.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.RiskProcess.ToLower() ||
                                                                 x.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.Controls.ToLower() ||
                                                                 x.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.IUC.ToLower());
                    break;

                case Constants.DI:
                    commentRequests = commentRequests.Where(x => x.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.DI.ToLower());
                    break;

                case Constants.OET:
                    commentRequests = commentRequests.Where(x => x.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.OE.ToLower());
                    break;

                case Constants.STA:
                    commentRequests = commentRequests.Where(x => x.RiskStepCategory.ToUpper() == ReviewCommentsModuleKey.ST.ToLower());
                    break;

                case Constants.APA:
                    commentRequests = commentRequests.Where(x => x.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.APAOE.ToLower() ||
                                                                 x.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.APAST.ToLower() ||
                                                                 x.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.IPE.ToLower());
                    break;

                default:
                    return reviewCommentsCounts;
            }

            reviewCommentsCounts.TotalReviewComments = commentRequests.Count();
            reviewCommentsCounts.TotalClosedReviewComments = commentRequests.Where(x => x.Status == Constants.close).Count();


            return reviewCommentsCounts;
        }
        private string? GetDocumentNumber(string engCode, string itemId, string riskProcess)
        {
            var docCode = _adatDBContext.EngagementAfSectionDetailsConfigs
                                 .FirstOrDefault(a => a.EngagementCode == engCode &&
                                             a.SectionCode == itemId &&
                                             a.RiskStep == riskProcess)?.DocumentCode;
            return docCode;
        }

        public APIResponseDTO<CreateUpdateEngUabUpResponseDto> UpdateEngUp(EngUpRequest UpRequest)
        {
            var response = new APIResponseDTO<CreateUpdateEngUabUpResponseDto>();
            try
            {
                if (UpRequest.EngUpDtos != null)
                {
                    var engUps = _adatDBContext.EngagementUabUps.Where(x => x.EngCode == UpRequest.EngCode && x.ItemId == UpRequest.ItemId && x.ItemCategory.ToLower() == UpRequest.Itemcategory.ToLower()
                                           && x.ProcessId != null && x.ProcessId != string.Empty && x.QuestionCategory.ToLower() == Constants.Process.ToLower()).ToList();

                    foreach (var Up in UpRequest.EngUpDtos)
                    {
                        if (Up.ProcessId != null && Up.ProcessId != string.Empty)
                        {
                            var engUP = engUps.Where(k => k.ProcessId == Up.ProcessId).ToList();
                            foreach (var process in engUP)
                            {
                                process.Status = Up.Status;
                                process.Response = Up.Response;
                                process.Attachments = Up.Attachments;
                                process.ProcessName = Up.ProcessName;
                                process.LastModifiedUserId = UpRequest.CreatedUserId;
                                process.LastModifiedTimestamp = DateTime.UtcNow;
                                if ((process.QuestionId == null || process.QuestionId == string.Empty) && Up.ProcessId.Contains("-C") && Up.EngQuestionDto != null && Up.EngQuestionDto.Any())
                                {
                                    process.QuestionId = Up.EngQuestionDto[0].QuestionId;
                                    process.QuestionName = Up.EngQuestionDto[0].QuestionName;
                                    process.Orgin = FindOriginByEngCode(UpRequest.EngCode);
                                }
                                _adatDBContext.EngagementUabUps.Update(process);
                                _adatDBContext.SaveChanges();

                            }
                        }
                        else
                        {
                            response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, Constants.EngRisk_Upd_EngUp_Error);
                        }
                    }
                    RiskRequestDto riskRequestDto = new RiskRequestDto
                    {
                        ItemId = UpRequest.ItemId,
                        ItemCategory = UpRequest.Itemcategory,
                        EngCode = UpRequest.EngCode,
                        QuestionCategory = Constants.Process,
                        userId = UpRequest.CreatedUserId,
                        RiskProcess = Constants.UP,
                        UabApplicability = UpRequest.UabApplicability
                    };
                    EngagementUabUpResponseDto engUpResponse = GetEngUabUp(riskRequestDto);
                    response.Result = new CreateUpdateEngUabUpResponseDto();
                    response.Result.engagementFsUabUpResponse = engUpResponse.EngagementFsUabUpDtos;

                    //validation for comparing eng assertion with risk mapping assertion
                    if (UpRequest.IsSubmit == true) //RECHECK validation on submit by last reviewer
                        response.Result.RiskItemAssertionsWarningResponse = ValidateUpRisk_ItemAssertion(UpRequest.EngCode, UpRequest.ItemId, UpRequest.ItemName, UpRequest.Itemcategory, UpRequest.EngUpDtos);

                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);

                }
                else
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, Constants.EngRisk_Upd_EngUp_Fail);

                bool uabCompleted = _adatDBContext.EngagementRiskStatuses.Any(x => x.EngCode == UpRequest.EngCode && x.ItemId == UpRequest.ItemId
                                    && x.ItemCategory.ToLower() == UpRequest.Itemcategory.ToLower() && x.RiskProcess.ToLower() == Constants.UAB.ToLower()
                                    && x.IsCompletedOnce.HasValue && x.IsCompletedOnce.Value);
                if (uabCompleted)
                    setOverAllStatus(UpRequest.EngCode, UpRequest.CreatedUserId, UpRequest.ItemId, UpRequest.Itemcategory, Constants.UP, UpRequest.Status);

                else
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, RiskSumbit.RiskUpSumbitFail);
                return response;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }

        public APIResponseDTO<CreateUpdateEngUabUpResponseDto> UpdateEngUab(EngUabRequest UabRequest)
        {
            var response = new APIResponseDTO<CreateUpdateEngUabUpResponseDto>();
            try
            {
                if (UabRequest.EngUabDtos != null)
                {
                    response.Result = new CreateUpdateEngUabUpResponseDto();
                    response.Result.engagementFsUabUpResponse = new List<EngUabUpResponseDto>();

                    var EngUabs = _adatDBContext.EngagementUabUps.Where(x => x.EngCode == UabRequest.EngCode && x.ItemId == UabRequest.ItemId && x.ItemCategory.ToLower() == UabRequest.Itemcategory.ToLower()
                                            && x.QuestionId != null && x.QuestionId != string.Empty && x.QuestionCategory.ToLower() == Constants.AB.ToLower()).ToList();

                    foreach (var Uab in UabRequest.EngUabDtos)
                    {
                        if (Uab.QuestionId != null && Uab.QuestionId != string.Empty)
                        {
                            var EngUab = EngUabs.Where(k => k.QuestionId == Uab.QuestionId).ToList();

                            foreach (var items in EngUab)
                            {
                                items.QuestionName = Uab.QuestionName;
                                items.Status = Uab.Status;
                                items.Response = Uab.Response;
                                items.Attachments = Uab.Attachments;
                                items.LastModifiedUserId = UabRequest.CreatedUserId;
                                items.LastModifiedTimestamp = DateTime.UtcNow;
                                if ((items.ProcessId == null || items.ProcessId == string.Empty) && items.QuestionId.EndsWith("-C"))
                                {
                                    items.ProcessId = Uab.EngProcessDto[0].ProcessId;
                                    items.ProcessName = Uab.EngProcessDto[0].ProcessName;
                                    items.Orgin = FindOriginByEngCode(UabRequest.EngCode);
                                }
                                _adatDBContext.EngagementUabUps.Update(items);
                                _adatDBContext.SaveChanges();
                            }
                        }
                        else
                        {

                            response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, Constants.EngRisk_Upd_EngUab_Error);

                        }
                    }
                    RiskRequestDto riskRequestDto = new RiskRequestDto
                    {
                        ItemId = UabRequest.ItemId,
                        ItemCategory = UabRequest.Itemcategory,
                        EngCode = UabRequest.EngCode,
                        QuestionCategory = Constants.AB,
                        userId = UabRequest.CreatedUserId,
                        RiskProcess = Constants.UAB,
                        UabApplicability = UabRequest.UabApplicability
                    };
                    EngagementUabUpResponseDto enguabresponse = GetEngUabUp(riskRequestDto);
                    response.Result.engagementFsUabUpResponse = enguabresponse.EngagementFsUabUpDtos;
                    if (UabRequest.IsSubmit == true)
                    {
                        //validation for comparing eng assertion with risk mapping assertion
                        List<MasterMappingRiskAssertion> UnMappedRiskAssertions = ValidateUabRiskAssertion(UabRequest.EngCode, UabRequest.ItemId, UabRequest.Itemcategory, UabRequest.EngUabDtos);
                        if (UnMappedRiskAssertions != null && UnMappedRiskAssertions.Count > 0)
                        {
                            response.Result.RiskItemAssertionsWarningResponse = new RiskAndItemAssertionWarningDto
                            {
                                UnMappedRiskAssertions = UnMappedRiskAssertions,
                                RiskAssertionMessage = "Few Mandatory Risk Assertions are Missing"
                            };
                        }
                    }
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);

                }
                else
                {
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, Constants.EngRisk_Upd_EngUab_Fail);

                }
                setOverAllStatus(UabRequest.EngCode, UabRequest.CreatedUserId, UabRequest.ItemId, UabRequest.Itemcategory, Constants.UAB, UabRequest.Status);
                return response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        private List<MasterMappingRiskAssertion> ValidateUabRiskAssertion(string EngCode, string ItemId, string ItemCategory, List<EngUabDto> EngQuestionDtos)
        {
            var UnMappedRiskAssertions = new List<MasterMappingRiskAssertion>();
            if (EngQuestionDtos != null && EngQuestionDtos.Count > 0)
            {
                var EngRisks = _adatDBContext.EngagementRisks.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && x.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();
                var EngagementAsserts = _adatDBContext.EngagementAssertionMappings.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && x.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();
                //Get the propertis based on engCode
                var properties = GetDetailsForEngamentRiskMovementProperties(EngCode);
                // RiskAssertMapping based on itemId,audStd
                var RiskAssertMapping = _adatDBContext.MasterMappingRiskAssertions.Where(x => x.ItemId == ItemId && x.AudStd == properties.AudStd).ToList();
                foreach (var Uab in EngQuestionDtos)
                {
                    List<string> ProcessIds = Uab.EngProcessDto.Select(k => k.ProcessId).Distinct().ToList();
                    List<EngagementRisk> Risks = new List<EngagementRisk>();

                    if (Uab.QuestionId.EndsWith("-C"))
                    {
                        Risks = EngRisks.Where(x => x.QuestionId == Uab.QuestionId && x.RiskCategory.ToLower() == Constants.AB.ToLower()).ToList();
                    }
                    else
                    {
                        Risks = EngRisks.Where(x => ProcessIds.Contains(x.ProcessId) && x.RiskCategory.ToLower() == Constants.AB.ToLower()).ToList();
                    }
                    foreach (var Risk in Risks)
                    {
                        var RiskAssertionsByRisk = RiskAssertMapping.Where(x => x.RiskId == Risk.RiskId).ToList();
                        var EngagementAssertsByRisk = EngagementAsserts.Where(x => x.RiskId == Risk.RiskId).ToList().Select(y => y.AssertionId);
                        foreach (var item in RiskAssertionsByRisk)
                        {
                            if (!(EngagementAssertsByRisk.Contains(item.AssertionId)) && !UnMappedRiskAssertions.Contains(item))
                            {
                                UnMappedRiskAssertions.Add(item);
                            }
                        }
                    }
                }
            }
            return UnMappedRiskAssertions;
        }

        private RiskAndItemAssertionWarningDto ValidateUpRisk_ItemAssertion(string EngCode, string ItemId, string ItemName, string ItemCategory, List<EngUpDto> EngProcessDtos)
        {
            RiskAndItemAssertionWarningDto RiskItemAssertWarningResponse = new RiskAndItemAssertionWarningDto();

            var UnMappedRiskAssertions = new List<MasterMappingRiskAssertion>();
            if (EngProcessDtos != null && EngProcessDtos.Count > 0)
            {
                var EngRisks = _adatDBContext.EngagementRisks.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && x.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();
                var EngagementAsserts = _adatDBContext.EngagementAssertionMappings.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && x.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();
                //Get the propertis based on engCode
                var properties = GetDetailsForEngamentRiskMovementProperties(EngCode);
                // RiskAssertMapping based on itemId,audStd
                var RiskAssertMapping = _adatDBContext.MasterMappingRiskAssertions.Where(x => x.ItemId == ItemId && x.AudStd == properties.AudStd).ToList();

                foreach (var Up in EngProcessDtos)
                {
                    List<EngagementRisk> Risks = EngRisks.Where(x => x.ProcessId == Up.ProcessId && x.RiskCategory.ToLower() == Constants.Process.ToLower()).ToList();
                    foreach (var Risk in Risks)
                    {
                        var RiskAssertionsByRisk = RiskAssertMapping.Where(x => x.RiskId == Risk.RiskId).ToList();
                        var EngagementAssertsByRisk = EngagementAsserts.Where(x => x.RiskId == Risk.RiskId).ToList().Select(y => y.AssertionId);
                        foreach (var item in RiskAssertionsByRisk)
                        {
                            if (!(EngagementAssertsByRisk.Contains(item.AssertionId)) && !UnMappedRiskAssertions.Contains(item))
                            {
                                UnMappedRiskAssertions.Add(item);
                            }
                        }
                    }
                }

                if (UnMappedRiskAssertions != null && UnMappedRiskAssertions.Count > 0)
                {
                    RiskItemAssertWarningResponse.RiskAssertionMessage = "Few Mandatory Risk Assertions are Missing";
                    RiskItemAssertWarningResponse.UnMappedRiskAssertions = UnMappedRiskAssertions;
                }
                List<EngagementItemAssertionMappingsDto> UnMappedItemAssertions = ValidateUpItemAssertion(EngCode, ItemId, ItemName, ItemCategory, EngagementAsserts);

                if (UnMappedItemAssertions != null && UnMappedItemAssertions.Count > 0)
                {
                    RiskItemAssertWarningResponse.ItemAssertionMessage = "Few Mandatory Item Assertions are Missing";
                    RiskItemAssertWarningResponse.UnMappedItemAssertions = UnMappedItemAssertions;
                }
            }
            return RiskItemAssertWarningResponse;
        }

        //private RiskAndItemAssertionWarningDto ValidateUabUpRiskAssertion(CreateOrUpdateEngUabUpDto createUpdateEngUabUpDto)
        //{
        //    RiskAndItemAssertionWarningDto RiskItemAssertWarningResponse = new RiskAndItemAssertionWarningDto();
        //    if (createUpdateEngUabUpDto.engagementFsUabUpDtos != null && createUpdateEngUabUpDto.engagementFsUabUpDtos.Count > 0)
        //    {
        //        var EngRisks = _adatDBContext.EngagementRisks.Where(x => x.EngCode == createUpdateEngUabUpDto.EngCode && x.ItemId == createUpdateEngUabUpDto.ItemId && x.ItemCategory.ToLower() == createUpdateEngUabUpDto.Itemcategory.ToLower()).ToList();
        //        var EngagementAsserts = _adatDBContext.EngagementAssertionMappings.Where(x => x.EngCode == createUpdateEngUabUpDto.EngCode && x.ItemId == createUpdateEngUabUpDto.ItemId && x.ItemCategory.ToLower() == createUpdateEngUabUpDto.Itemcategory.ToLower()).ToList();
        //        var RiskAssertMapping = _adatDBContext.MasterMappingRiskAssertions.Where(x => x.ItemId == createUpdateEngUabUpDto.ItemId).ToList();
        //        var UnMappedRiskAssertions = new List<MasterMappingRiskAssertion>();
        //        foreach (var UabUp in createUpdateEngUabUpDto.engagementFsUabUpDtos)
        //        {
        //            List<string> ProcessIds = UabUp.EngProcessDetailResponseDtos.Select(k => k.ProcessId).Distinct().ToList();
        //            List<EngagementRisk> RiskByUabUp = new List<EngagementRisk>();
        //            if (UabUp.QuestionCategory.ToLower() == Constants.AB.ToLower() && UabUp.QuestionId.EndsWith("_C"))
        //            {
        //                RiskByUabUp = EngRisks.Where(x => x.QuestionId == UabUp.QuestionId && x.RiskCategory.ToLower() == UabUp.QuestionCategory.ToLower()).ToList();
        //            }
        //            else if (UabUp.QuestionCategory.ToLower() == Constants.Process.ToLower() && UabUp.ProcessId.EndsWith("_C"))
        //            {
        //                RiskByUabUp = EngRisks.Where(x => x.ProcessId == UabUp.ProcessId && x.RiskCategory.ToLower() == UabUp.QuestionCategory.ToLower()).ToList();
        //            }
        //            else
        //            {
        //                RiskByUabUp = EngRisks.Where(x => ProcessIds.Contains(x.ProcessId) && x.RiskCategory.ToLower() == UabUp.QuestionCategory.ToLower()).ToList();
        //            }

        //            foreach (var Risk in RiskByUabUp)
        //            {
        //                var RiskAssertionsByRisk = RiskAssertMapping.Where(x => x.RiskId == Risk.RiskId).ToList();
        //                var EngagementAssertsByRisk = EngagementAsserts.Where(x => x.RiskId == Risk.RiskId).ToList().Select(y => y.AssertionId);
        //                foreach (var item in RiskAssertionsByRisk)
        //                {
        //                    if (!(EngagementAssertsByRisk.Contains(item.AssertionId)) && !UnMappedRiskAssertions.Contains(item))
        //                    {
        //                        UnMappedRiskAssertions.Add(item);
        //                    }
        //                }
        //            }
        //        }
        //        if (UnMappedRiskAssertions != null && UnMappedRiskAssertions.Count > 0)
        //        {
        //            RiskItemAssertWarningResponse.RiskAssertionMessage = "Few Mandatory Risk Assertions are Missing";
        //            RiskItemAssertWarningResponse.UnMappedRiskAssertions = UnMappedRiskAssertions;
        //        }

        //        if (createUpdateEngUabUpDto.RiskProcess == Constants.UP)
        //        {
        //            List<EngagementItemAssertionMappingsDto> UnMappedItemAssertions = ValidateUabUpAssertion(createUpdateEngUabUpDto.EngCode, createUpdateEngUabUpDto.ItemId, createUpdateEngUabUpDto.ItemName, createUpdateEngUabUpDto.Itemcategory, EngagementAsserts);

        //            if (UnMappedItemAssertions != null && UnMappedItemAssertions.Count > 0)
        //            {
        //                RiskItemAssertWarningResponse.ItemAssertionMessage = "Few Mandatory Item Assertions are Missing";
        //                RiskItemAssertWarningResponse.UnMappedItemAssertions = UnMappedItemAssertions;
        //            }
        //        }

        //    }
        //    return RiskItemAssertWarningResponse;

        //}

        private List<EngagementItemAssertionMappingsDto> ValidateUpItemAssertion(string EngCode, string ItemId, string ItemName, string ItemCategory, List<EngagementAssertionMapping>? EngagementAsserts)
        {
            //Get the propertis based on engCode
            var properties = GetDetailsForEngamentRiskMovementProperties(EngCode);
            //Get the ItemAssertions based on itemId,accStd and audStd
            var ItemAssertions = _adatDBContext.MasterMappingItemAssertions.Where(x => x.ItemId == ItemId
                                && x.AccStd == properties.AccStd && x.AudStd == properties.AudStd).ToList();

            var MasterAssertions = _adatDBContext.MasterAssertions.ToList();

            var EngItemAssertionMappings = _adatDBContext.EngagementItemAssertionMappings.Where(k => k.EngCode == EngCode && k.ItemId == ItemId
          && k.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();

            List<EngagementItemAssertionMapping> UnMappedItemAssertions = new List<EngagementItemAssertionMapping>();
            List<EngagementItemAssertionMappingsDto> UnMappedItemAssertionsResponse = new List<EngagementItemAssertionMappingsDto>();
            foreach (var item in ItemAssertions)
            {
                if (!(EngagementAsserts.Any(k => k.AssertionId == item.AssertionId)))
                {
                    var EngItemAssertionMapping = EngItemAssertionMappings.Where(k => k.AssertionId == item.AssertionId).FirstOrDefault();
                    EngagementItemAssertionMapping UnMappedItemAssertion = new EngagementItemAssertionMapping();
                    UnMappedItemAssertion = new EngagementItemAssertionMapping
                    {
                        EngCode = EngCode,
                        ItemId = ItemId,
                        ItemName = ItemName,
                        ItemCategory = ItemCategory,
                        AssertionId = item.AssertionId,

                    };
                    if (EngItemAssertionMapping == null)
                    {
                        UnMappedItemAssertions.Add(UnMappedItemAssertion);
                    }
                    if (EngItemAssertionMapping == null || (EngItemAssertionMapping.Justification == null || EngItemAssertionMapping.Justification == string.Empty))
                    {
                        UnMappedItemAssertionsResponse.Add(new EngagementItemAssertionMappingsDto
                        {
                            AssertionId = item.AssertionId,
                            AssertionName = MasterAssertions.Where(k => k.AssertionId == item.AssertionId).FirstOrDefault()?.AssertionName
                        });
                    }
                }
            }
            if (UnMappedItemAssertions != null && UnMappedItemAssertions.Count > 0)
            {
                _adatDBContext.EngagementItemAssertionMappings.AddRange(UnMappedItemAssertions);
                _adatDBContext.SaveChanges();
            }
            return UnMappedItemAssertionsResponse;
        }
        private string? FindOriginByEngCode(string? engCode)
        {
            var EngagementtDetail = _adatDBContext.EngagementDetails.Where(x => x.EngagementCode == engCode).FirstOrDefault();
            if (EngagementtDetail != null)
            {
                var AuditFirmDetailId = _adatDBContext.AuditFirmClientDetails.Where(x => x.Id == EngagementtDetail.AuditFirmClientDetailsId).FirstOrDefault()?.FirmDetailsId;
                return AuditFirmDetailId.ToString();
            }
            else
            {
                return "";
            }
        }

        public APIResponseDTO<List<EngBranchDetailDto>> GetBranchDetailsByEngCode(string engCode)
        {
            var Apiresponse = new APIResponseDTO<List<EngBranchDetailDto>>();
            try
            {
                List<EngBranchDetailDto> Response = new List<EngBranchDetailDto>();
                var engagementDetail = _adatDBContext.EngagementDetails.Where(x => x.EngagementCode == engCode).FirstOrDefault();
                if (engagementDetail != null)
                {
                    Response = AutoMapping.Mapper.Map<List<EngBranchDetailDto>>(_adatDBContext.EngagementBranchDetails.Where(x => x.EngagementDetailsId == engagementDetail.Id).ToList());
                }
                Response = Response.OrderBy(x => x.BranchLocation).ToList();
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);

                Apiresponse.Result = Response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);

                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return Apiresponse;
        }

        public APIResponseDTO<string> CreateOrUpdateEngReviewCommentRequest(CreateEngagementReviewRequestDto engReviewRequest)
        {
            var Apiresponse = new APIResponseDTO<string>();
            var engagement_details = _adatDBContext.EngagementDetails.FirstOrDefault(x => x.EngagementCode == engReviewRequest.EngCode);
            // Check if the engagement details are found
            if (engagement_details == null)
            {
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.BadRequestCode, "Engagement details not found", null);
                return Apiresponse;
            }

            // Check if RiskStepCategory is "Checklist" and get the checklist details if so
            var engchecklist = engReviewRequest.ReviewCategory == Constants.Checklist
                ? _adatDBContext.EngagementChecklistStatuses.FirstOrDefault(x => x.EngId == engagement_details.Id && x.ChecklistId == engReviewRequest.ChecklistId)
                : null;
            try
            {
                EngagementReviewCommentRequest reviewCommentRequest = new EngagementReviewCommentRequest();
                reviewCommentRequest = AutoMapping.Mapper.Map<EngagementReviewCommentRequest>(engReviewRequest);

                // If RiskStepCategory is "Checklist", assign RiskStepId from engchecklist
                if (engReviewRequest.ReviewCategory == Constants.Checklist && engchecklist != null)
                {
                    reviewCommentRequest.RiskStepId = engchecklist.Id;
                }
                reviewCommentRequest.RiskStepCategory = engReviewRequest.ReviewCategory;
                if (reviewCommentRequest.Id == 0)
                {
                    reviewCommentRequest.CreatedTimeStamp = DateTime.UtcNow;
                    reviewCommentRequest.LastModifiedTimestamp = DateTime.UtcNow;
                    reviewCommentRequest.ReviewCommentId = GenerateReviewCommentId(engReviewRequest);
                    _adatDBContext.EngagementReviewCommentRequests.Add(reviewCommentRequest);
                    _adatDBContext.SaveChanges();
                    Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, Constants.EngRisk_Cre_Upd_Rev_Com_Req_Update_Succ, null);
                    Apiresponse.ResponseMessage = Apiresponse.ResponseMessage.Replace("{reviewCommentRequestid}", reviewCommentRequest.Id.ToString());
                }
                else
                {
                    if (reviewCommentRequest.ReviewCommentId != null && reviewCommentRequest.ReviewCommentId != string.Empty)
                    {

                        if (engReviewRequest.ReviewCategory == Constants.Checklist && engchecklist != null)
                        {
                            var revCom = _adatDBContext.EngagementReviewCommentRequests.FirstOrDefault(x => x.Id == engReviewRequest.Id);
                            //reviewCommentRequest.CreatedTimeStamp = revCom.CreatedTimeStamp;

                        }
                        reviewCommentRequest.LastModifiedTimestamp = DateTime.UtcNow;
                        _adatDBContext.EngagementReviewCommentRequests.Update(reviewCommentRequest);
                        _adatDBContext.SaveChanges();

                        //Deletion of Review Response
                        if (engReviewRequest.IsDeleted == true)
                        {
                            var ENgagementReviewResponses = _adatDBContext.EngagementReviewCommentResponses.Where(x => x.ReviewReqId == reviewCommentRequest.Id).ToList();
                            ENgagementReviewResponses.ForEach(x => x.IsDeleted = true);
                            _adatDBContext.UpdateRange(ENgagementReviewResponses);
                            _adatDBContext.SaveChanges();
                        }
                        Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, Constants.EngRisk_Cre_Upd_Rev_Com_Req_Succ, null);
                        Apiresponse.ResponseMessage = Apiresponse.ResponseMessage.Replace("{reviewCommentRequestid}", reviewCommentRequest.Id.ToString());

                    }
                    else
                    {
                        Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, Constants.EngRisk_Cre_Upd_Rev_Com_Req_Id_Miss_Fail, null);
                    }
                }

            }
            catch (Exception Ex)
            {
                _aPIErrorHelper.CreateErrorLogs(Ex.Message, Ex.StackTrace);

                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, Ex.Message);
            }
            return Apiresponse;
        }

        private string? GenerateReviewCommentId(CreateEngagementReviewRequestDto engReviewRequest)
        {
            string fieldId = string.Empty;

            var reviewCommentRequest = new EngagementReviewCommentRequest();

            if (engReviewRequest.ReviewCategory.ToLower() == Constants.Checklist.ToLower())

                reviewCommentRequest = _adatDBContext.EngagementReviewCommentRequests.Where(x => x.EngCode == engReviewRequest.EngCode
                                          && x.RiskStepCategory.ToLower() == engReviewRequest.ReviewCategory.ToLower()
                                          && x.RiskStepId == engReviewRequest.RiskStepId).OrderBy(c => c.Id).LastOrDefault();
            else
                reviewCommentRequest = _adatDBContext.EngagementReviewCommentRequests.Where(x => x.EngCode == engReviewRequest.EngCode
                                            && x.ItemId == engReviewRequest.ItemId
                                            && x.RiskStepCategory.ToLower() == engReviewRequest.ReviewCategory.ToLower())
                                           .OrderBy(c => c.Id).LastOrDefault();

            if (reviewCommentRequest != null)
            {
                int lastReviewGeneratedId = 0;

                var idParts = reviewCommentRequest.ReviewCommentId.Split("-");

                int parsedId;

                if (idParts.Length > 0 && int.TryParse(idParts.LastOrDefault(), out parsedId))
                    lastReviewGeneratedId = parsedId + 1;
                else
                    lastReviewGeneratedId = 1;

                if (reviewCommentRequest.RiskStepCategory.ToLower() == Constants.AB.ToLower())
                    fieldId = $"RC-Q-{lastReviewGeneratedId.ToString()}";
                else
                    fieldId = $"RC-{reviewCommentRequest.RiskStepCategory.Substring(0, 1)}-{lastReviewGeneratedId.ToString()}";
            }
            else
            {
                if (engReviewRequest.ReviewCategory.ToLower() == Constants.AB.ToLower())
                    fieldId = "RC-Q-01";
                else if (engReviewRequest.ReviewCategory.ToLower() == Constants.Checklist.ToLower())
                    fieldId = "RC-C-01"; // Initial ID for Checklist
                else
                    fieldId = $"RC-{engReviewRequest.ReviewCategory.Substring(0, 1)}-1";
            }
            return fieldId;
        }

        public APIResponseDTO<string> CreateOrUpdateEngReviewCommentResponse(EngagementReviewCommentResponseDto engreviewResponseDto)
        {
            var Apiresponse = new APIResponseDTO<string>();
            try
            {
                EngagementReviewCommentResponse reviewCommentResponse = new EngagementReviewCommentResponse();
                EngagementReviewCommentResponse engagementReviewCommentResponse = new EngagementReviewCommentResponse();
                engagementReviewCommentResponse = AutoMapping.Mapper.Map<EngagementReviewCommentResponse>(engreviewResponseDto);
                if (engagementReviewCommentResponse.Id == 0)
                {
                    engagementReviewCommentResponse.LastModifiedTimestamp = DateTime.UtcNow;
                    _adatDBContext.EngagementReviewCommentResponses.Add(engagementReviewCommentResponse);
                    _adatDBContext.SaveChanges();
                    // return "Review comment response added successfully";
                    Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, Constants.EngRisk_Cre_Upd_Rev_Com_Res_Succ, null);

                }
                else
                {
                    engagementReviewCommentResponse.LastModifiedTimestamp = DateTime.UtcNow;
                    _adatDBContext.EngagementReviewCommentResponses.Update(engagementReviewCommentResponse);
                    _adatDBContext.SaveChanges();

                    // return "Review comment response updated successfully";

                    Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, Constants.EngRisk_Cre_Upd_Rev_Com_Res_Update_Succ, null);

                }
            }
            catch (Exception Ex)
            {
                _aPIErrorHelper.CreateErrorLogs(Ex.Message, Ex.StackTrace);

                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, Ex.Message);

            }
            return Apiresponse;
        }

        public APIResponseDTO<List<FsLevelAssignedSectionDto>> GetFsLevelAssignedSections(string engcode)
        {
            var Apiresponse = new APIResponseDTO<List<FsLevelAssignedSectionDto>>();

            try
            {
                List<FsLevelAssignedSectionDto> response = new List<FsLevelAssignedSectionDto>();
                var FslevelAssignedSections = _adatDBContext.EngagementRiskConfigurations.Where(x => x.EngagementCode == engcode).ToList();
                if (FslevelAssignedSections != null && FslevelAssignedSections.Count > 0)
                {
                    var DistinctFSLevelSections = FslevelAssignedSections.Select(k => k.SectionNo).Distinct();
                    var sectionConfigItem = _adatDBContext.EngagementAfSectionConfigs.Where(k => DistinctFSLevelSections.Contains(k.SectionCode)).ToList();
                    response = AutoMapping.Mapper.Map<List<FsLevelAssignedSectionDto>>(FslevelAssignedSections).ToList();
                    foreach (var item in response)
                    {
                        item.ItemName = sectionConfigItem.Where(x => x.SectionCode == item.ItemId).FirstOrDefault()?.SectionName;
                    }
                }
                response = response.OrderBy(x => x.ItemName).ToList();
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null); ;
                Apiresponse.Result = response;
                return Apiresponse;
            }
            catch (Exception Ex)
            {
                _aPIErrorHelper.CreateErrorLogs(Ex.Message, Ex.StackTrace);

                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, Ex.Message);
            }
            return Apiresponse;
        }

        public APIResponseDTO<List<MasterAssertionDto>> MasterFsAssetionsBySections(String ItemId, String RiskId, string EngCode)
        {
            var Apiresponse = new APIResponseDTO<List<MasterAssertionDto>>();
            try
            {
                List<MasterAssertionDto> response = new List<MasterAssertionDto>();
                response = AutoMapping.Mapper.Map<List<MasterAssertionDto>>(_adatDBContext.MasterAssertions.ToList());
                if (response != null && response.Count > 0)
                {
                    //Get the propertis based on engCode
                    var properties = GetDetailsForEngamentRiskMovementProperties(EngCode);
                    // AssertionIds based on itemId,riskId and audStd
                    var AssertionIds = _adatDBContext.MasterMappingRiskAssertions.Where(x => x.ItemId == ItemId && x.RiskId == RiskId
                                       && x.AudStd == properties.AudStd).ToList().Select(y => y.AssertionId);

                    foreach (var assertion in response)
                    {
                        if (AssertionIds.Contains(assertion.AssertionId))
                            assertion.IsRiskRelated = true;
                        else
                            assertion.IsRiskRelated = false;
                    }
                    response = response.OrderBy(x => x.AssertionName).ToList();
                }

                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                Apiresponse.Result = response;

            }
            catch (Exception ex)
            {

                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, ex.Message);

                //throw ex;



            }
            return Apiresponse;
        }

        public APIResponseDTO<CreateOrUpdateEngRiskDetailsResponseDto> CreateOrUpdateRiskDetails(CreateOrUpdateRiskDetails createOrUpdateRiskDetails)
        {
            var Apiresponse = new APIResponseDTO<CreateOrUpdateEngRiskDetailsResponseDto>();
            CreateOrUpdateEngRiskDetailsResponseDto response = new CreateOrUpdateEngRiskDetailsResponseDto();

            try
            {
                if (createOrUpdateRiskDetails.engagementRiskDetailsDto != null && createOrUpdateRiskDetails.engagementRiskDetailsDto.ProcessId != null)
                {
                    if (createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.Id != 0)
                    {
                        var updateEngagementRisk = _adatDBContext.EngagementRisks.Where(x => x.Id == createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.Id).FirstOrDefault();
                        if (updateEngagementRisk != null)
                        {
                            var updateRiskDetail = _adatDBContext.EngagementRiskDetails.FirstOrDefault(x => x.RiskId == createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.RiskId && x.EngCode == createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.EngCode);

                            updateEngagementRisk.RiskDescription = createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.RiskDescription;
                            updateEngagementRisk.ProcessId = createOrUpdateRiskDetails.engagementRiskDetailsDto.ProcessId;
                            updateEngagementRisk.QuestionId = createOrUpdateRiskDetails.engagementRiskDetailsDto.QuestionId;
                            updateEngagementRisk.RiskCategory = createOrUpdateRiskDetails.engagementRiskDetailsDto.RiskCategory;
                            updateEngagementRisk.Rommflag = createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.Rommflag;
                            _adatDBContext.EngagementRisks.Update(updateEngagementRisk);
                            _adatDBContext.SaveChanges();
                            UpdateRommFlag(updateEngagementRisk);

                            if (updateRiskDetail != null)
                            {
                                updateRiskDetail.Justification = createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.Justification;
                                updateRiskDetail.RiskDescription = createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.RiskDescription;
                                updateRiskDetail.IsRiskFraud = createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.IsRiskFraud;
                                updateRiskDetail.IsBranchAll = createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.IsBranchAll;
                                if (updateRiskDetail.RiskId.Contains("-C"))
                                    updateRiskDetail.Orgin = FindOriginByEngCode(updateRiskDetail.EngCode);
                                else
                                    updateRiskDetail.Orgin = Constants.ADAT;

                                _adatDBContext.EngagementRiskDetails.Update(updateRiskDetail);
                                _adatDBContext.SaveChanges();

                            }
                            else
                            {
                                EngagementRiskDetail newEngagementRiskWitDetail = new EngagementRiskDetail();
                                newEngagementRiskWitDetail.EngCode = createOrUpdateRiskDetails.engagementRiskDetailsDto.EngCode;
                                newEngagementRiskWitDetail.ItemId = createOrUpdateRiskDetails.engagementRiskDetailsDto.ItemId;
                                newEngagementRiskWitDetail.ItemCategory = createOrUpdateRiskDetails.engagementRiskDetailsDto.ItemCategory;
                                newEngagementRiskWitDetail.RiskCategory = createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.RiskCategory;
                                newEngagementRiskWitDetail.RiskDescription = createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.RiskDescription;
                                newEngagementRiskWitDetail.RiskId = createOrUpdateRiskDetails.engagementRiskDetailsDto.RiskId;
                                newEngagementRiskWitDetail.Justification = createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.Justification;
                                newEngagementRiskWitDetail.IsRiskFraud = createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.IsRiskFraud;
                                newEngagementRiskWitDetail.IsBranchAll = createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.IsBranchAll;
                                newEngagementRiskWitDetail.ProcessId = createOrUpdateRiskDetails.engagementRiskDetailsDto.ProcessId;
                                newEngagementRiskWitDetail.QuestionId = createOrUpdateRiskDetails.engagementRiskDetailsDto.QuestionId;
                                if (newEngagementRiskWitDetail.RiskId.Contains("-C"))
                                    newEngagementRiskWitDetail.Orgin = FindOriginByEngCode(newEngagementRiskWitDetail.EngCode);
                                else
                                    newEngagementRiskWitDetail.Orgin = Constants.ADAT;
                                _adatDBContext.EngagementRiskDetails.Add(newEngagementRiskWitDetail);
                                _adatDBContext.SaveChanges();

                            }


                            if (createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.FSLevelAssignedSectionDtos != null && createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.FSLevelAssignedSectionDtos.Count > 0)
                            {
                                List<EngagementRisk> newEngagementRisks = new List<EngagementRisk>();
                                foreach (var fslevelsection in createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.FSLevelAssignedSectionDtos)
                                {
                                    if (!(_adatDBContext.EngagementRisks.Any(s => s.ItemId == fslevelsection.ItemId && s.ItemCategory.ToLower() == createOrUpdateRiskDetails.engagementRiskDetailsDto.ItemCategory.ToLower() && s.EngCode == createOrUpdateRiskDetails.engagementRiskDetailsDto.EngCode && s.RiskId == createOrUpdateRiskDetails.engagementRiskDetailsDto.RiskId)))
                                    {
                                         if (createOrUpdateRiskDetails.engagementRiskDetailsDto.RiskCategory == Constants.AB || createOrUpdateRiskDetails.engagementRiskDetailsDto.RiskCategory == Constants.Process)
                                            //For Section AB - Linked Risks comes under ALL-UPC-100 default for current scenarios
                                            createOrUpdateRiskDetails.engagementRiskDetailsDto.ProcessId = Constants.ALLUPC100;
                                        
                                        var enguabup = _adatDBContext.EngagementUabUps.FirstOrDefault(x => x.EngCode == createOrUpdateRiskDetails.engagementRiskDetailsDto.EngCode && x.ItemId == fslevelsection.ItemId && x.ProcessId == createOrUpdateRiskDetails.engagementRiskDetailsDto.ProcessId);
                                        //if question id /process id itself is not present in new FS ,we have to add the question /process b4 addig risk
                                        if (enguabup == null)
                                        {
                                            EngagementUabUp newUabUp = new EngagementUabUp();
                                            newUabUp.EngCode = createOrUpdateRiskDetails.engagementRiskDetailsDto.EngCode;
                                            newUabUp.ItemId = fslevelsection.ItemId;
                                            newUabUp.ItemName = fslevelsection.ItemName;
                                            newUabUp.ItemCategory = createOrUpdateRiskDetails.engagementRiskDetailsDto.ItemCategory;
                                            newUabUp.QuestionCategory = Constants.Process;
                                            newUabUp.Orgin = FindOriginByEngCode(createOrUpdateRiskDetails.engagementRiskDetailsDto.EngCode);
                                            newUabUp.Status = Constants.NotStarted;
                                            newUabUp.QuestionId = createOrUpdateRiskDetails.engagementRiskDetailsDto.QuestionId;
                                            newUabUp.QuestionName = _adatDBContext.EngagementUabUps.Where(x => x.EngCode == createOrUpdateRiskDetails.engagementRiskDetailsDto.EngCode && x.QuestionId == createOrUpdateRiskDetails.engagementRiskDetailsDto.QuestionId).Select(x => x.QuestionName).FirstOrDefault();
                                            newUabUp.ProcessId = createOrUpdateRiskDetails.engagementRiskDetailsDto.ProcessId;
                                            newUabUp.ProcessName = _adatDBContext.EngagementUabUps.Where(x => x.EngCode == createOrUpdateRiskDetails.engagementRiskDetailsDto.EngCode && x.ProcessId == createOrUpdateRiskDetails.engagementRiskDetailsDto.ProcessId).Select(x => x.ProcessName).FirstOrDefault();
                                            _adatDBContext.EngagementUabUps.Add(newUabUp);
                                            _adatDBContext.SaveChanges();
                                        }

                                        EngagementRisk engagementRisk = new EngagementRisk();
                                        engagementRisk.EngCode = createOrUpdateRiskDetails.engagementRiskDetailsDto.EngCode;
                                        engagementRisk.ItemName = fslevelsection.ItemName;
                                        engagementRisk.ItemId = fslevelsection.ItemId;
                                        engagementRisk.ItemCategory = createOrUpdateRiskDetails.engagementRiskDetailsDto.ItemCategory;
                                        engagementRisk.RiskId = createOrUpdateRiskDetails.engagementRiskDetailsDto.RiskId;
                                        engagementRisk.ProcessId = createOrUpdateRiskDetails.engagementRiskDetailsDto.ProcessId;
                                        engagementRisk.RiskDescription = createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.RiskDescription;
                                        engagementRisk.RiskCategory = createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.RiskCategory;
                                        engagementRisk.Rommflag = createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.Rommflag;
                                        engagementRisk.RiskType = Constants.Linked;
                                        newEngagementRisks.Add(engagementRisk);
                                    }

                                }
                                _adatDBContext.EngagementRisks.AddRange(newEngagementRisks);
                                _adatDBContext.SaveChanges();

                            }

                            if (createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.FSLevelAssignedSectionIdsToRemove != null
                                && createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.FSLevelAssignedSectionIdsToRemove.Count > 0)
                            {
                                var EngRisksToRemove = _adatDBContext.EngagementRisks.Where(k => k.EngCode == createOrUpdateRiskDetails.engagementRiskDetailsDto.EngCode && k.RiskId == createOrUpdateRiskDetails.engagementRiskDetailsDto.RiskId && k.RiskCategory.ToLower() == createOrUpdateRiskDetails.engagementRiskDetailsDto.RiskCategory.ToLower() &&
                                 createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.FSLevelAssignedSectionIdsToRemove.Contains(k.ItemId) && k.ItemCategory.ToLower() == createOrUpdateRiskDetails.engagementRiskDetailsDto.ItemCategory.ToLower()).ToList();
                                _adatDBContext.EngagementRisks.RemoveRange(EngRisksToRemove);
                                _adatDBContext.SaveChanges();
                                var enguabupToRemove = _adatDBContext.EngagementUabUps.Where(x => x.EngCode == createOrUpdateRiskDetails.engagementRiskDetailsDto.EngCode && x.QuestionCategory.ToLower() == createOrUpdateRiskDetails.engagementRiskDetailsDto.RiskCategory.ToLower() &&
                                createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.FSLevelAssignedSectionIdsToRemove.Contains(x.ItemId) && x.ProcessId == createOrUpdateRiskDetails.engagementRiskDetailsDto.ProcessId && x.QuestionId == createOrUpdateRiskDetails.engagementRiskDetailsDto.QuestionId).ToList();
                                _adatDBContext.EngagementUabUps.RemoveRange(enguabupToRemove);
                                _adatDBContext.SaveChanges();
                            }
                            if (createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.EngagementBranchDetailDtos != null && createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.EngagementBranchDetailDtos.Count > 0)
                            {
                                var existingMapping = _adatDBContext.EngagementMappingRiskBranches.Where(k => k.RiskId == updateEngagementRisk.RiskId && k.EngCode == createOrUpdateRiskDetails.engagementRiskDetailsDto.EngCode).ToList();
                                var removedMappingIds = createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.EngagementBranchDetailDtos.Where(x => x.IsDelete.HasValue && x.IsDelete.Value).Select(v => v.Id);
                                if (removedMappingIds != null && removedMappingIds.Any())
                                    _adatDBContext.EngagementMappingRiskBranches.RemoveRange(existingMapping.Where(c => removedMappingIds.Contains(c.Id)));

                                List<EngagementMappingRiskBranch> engagementMappingRiskBranches = new List<EngagementMappingRiskBranch>();
                                foreach (var BranchItem in createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.EngagementBranchDetailDtos)
                                {

                                    if (!(existingMapping.Any(s => s.BranchId == BranchItem.BranchId)))
                                    {
                                        EngagementMappingRiskBranch engagementMappingRiskBranch = new EngagementMappingRiskBranch();
                                        engagementMappingRiskBranch.RiskId = updateEngagementRisk.RiskId;
                                        engagementMappingRiskBranch.EngCode = createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.EngCode;
                                        engagementMappingRiskBranch.BranchId = BranchItem.BranchId;
                                        engagementMappingRiskBranches.Add(engagementMappingRiskBranch);
                                    }

                                }
                                _adatDBContext.EngagementMappingRiskBranches.AddRange(engagementMappingRiskBranches);
                                _adatDBContext.SaveChanges();
                            }

                            var engAssertionMapping = _adatDBContext.EngagementAssertionMappings.Where(k => k.EngCode == createOrUpdateRiskDetails.engagementRiskDetailsDto.EngCode
                        && k.ItemId == createOrUpdateRiskDetails.engagementRiskDetailsDto.ItemId && k.ItemCategory.ToLower() == createOrUpdateRiskDetails.engagementRiskDetailsDto.ItemCategory.ToLower()).ToList();

                            var engAssertionMappingByRisk = engAssertionMapping.Where(k => k.RiskId == createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.RiskId).ToList();
                            if (createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.EngRiskAssertionIdsToRemove != null && createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.EngRiskAssertionIdsToRemove.Count > 0)
                            {
                                var EngRiskAssertionIdsToRemove = engAssertionMappingByRisk.Where(p => createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.EngRiskAssertionIdsToRemove.Contains(p.Id));
                                _adatDBContext.EngagementAssertionMappings.RemoveRange(EngRiskAssertionIdsToRemove);
                                _adatDBContext.SaveChanges();
                            }
                            if (createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.EngRiskAssertionsDtos != null && createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.EngRiskAssertionsDtos.Count > 0)
                            {
                                List<EngagementAssertionMapping> engagementAssertionMappingToAdd = new List<EngagementAssertionMapping>();
                                List<EngagementAssertionMapping> engagementAssertionMappingToUpdate = new List<EngagementAssertionMapping>();
                                foreach (var engAssertion in createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.EngRiskAssertionsDtos)
                                {
                                    EngagementAssertionMapping engagementAssertion = engAssertionMappingByRisk.Where(k => k.AssertionId == engAssertion.AssertionId).FirstOrDefault();
                                    if (engagementAssertion == null)
                                    {
                                        engagementAssertion = new EngagementAssertionMapping
                                        {
                                            EngCode = createOrUpdateRiskDetails.engagementRiskDetailsDto.EngCode,
                                            ItemId = createOrUpdateRiskDetails.engagementRiskDetailsDto.ItemId,
                                            ItemName = createOrUpdateRiskDetails.engagementRiskDetailsDto.ItemName,
                                            ItemCategory = createOrUpdateRiskDetails.engagementRiskDetailsDto.ItemCategory,
                                            RiskId = createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.RiskId,
                                            AssertionId = engAssertion.AssertionId
                                        };
                                    }
                                    engagementAssertion.ClassificationId = engAssertion.ClassificationId;
                                    if (engagementAssertion.Id != null && engagementAssertion.Id != 0)
                                        engagementAssertionMappingToUpdate.Add(engagementAssertion);
                                    else
                                        engagementAssertionMappingToAdd.Add(engagementAssertion);
                                }
                                var distictItemAssertionIds = createOrUpdateRiskDetails.engagementRiskDetailsDto.engagementRiskDetails.EngRiskAssertionsDtos.Select(k => k.AssertionId).Distinct();
                                var itemAssertionIdsToRemove = _adatDBContext.EngagementItemAssertionMappings.Where(p => p.EngCode == createOrUpdateRiskDetails.engagementRiskDetailsDto.EngCode
                                && p.ItemId == createOrUpdateRiskDetails.engagementRiskDetailsDto.ItemId && p.ItemCategory.ToLower() == createOrUpdateRiskDetails.engagementRiskDetailsDto.ItemCategory.ToLower()
                                && distictItemAssertionIds.Contains(p.AssertionId));
                                _adatDBContext.EngagementItemAssertionMappings.RemoveRange(itemAssertionIdsToRemove);
                                _adatDBContext.SaveChanges();

                                if (engagementAssertionMappingToAdd != null && engagementAssertionMappingToAdd.Count > 0)
                                    _adatDBContext.EngagementAssertionMappings.AddRange(engagementAssertionMappingToAdd);
                                if (engagementAssertionMappingToUpdate != null && engagementAssertionMappingToUpdate.Count > 0)
                                    _adatDBContext.EngagementAssertionMappings.UpdateRange(engagementAssertionMappingToUpdate);
                                _adatDBContext.SaveChanges();

                            }
                            if (createOrUpdateRiskDetails.engagementRiskDetailsDto.RiskCategory == Constants.Process)
                                ValidateUpItemAssertion(createOrUpdateRiskDetails.engagementRiskDetailsDto.EngCode, createOrUpdateRiskDetails.engagementRiskDetailsDto.ItemId, createOrUpdateRiskDetails.engagementRiskDetailsDto.ItemName, createOrUpdateRiskDetails.engagementRiskDetailsDto.ItemCategory, engAssertionMapping);
                            response.EngagementRiskDetails = new EngagementRiskDetailsDto();
                            response.EngagementRiskDetails = createOrUpdateRiskDetails.engagementRiskDetailsDto;

                        }
                    }
                    else
                        Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, Constants.EngRisk_Cre_Upd_RiskDet_RiskId_Requ_Succ, null);
                }
                else
                    Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, Constants.EngRisk_Cre_Upd_RiskDet_ProcessId_Requ_Succ, null);
                Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                Apiresponse.Result = response;
            }
            catch (Exception Ex)
            {
                _aPIErrorHelper.CreateErrorLogs(Ex.Message, Ex.StackTrace);

                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, Ex.Message);
            }
            return Apiresponse;
        }
        private void UpdateRommFlag(EngagementRisk updateRisk)
        {
            try
            {
                var isNotUcCompletedAtleastOnce = _adatDBContext.EngagementRiskStatuses.Any(c => c.EngCode == updateRisk.EngCode && c.ItemId == updateRisk.ItemId && c.ItemCategory.ToLower() == updateRisk.ItemCategory.ToLower() && c.RiskProcess.ToLower() == Constants.UC.ToLower() && (!c.IsCompletedOnce.Value || !c.IsCompletedOnce.HasValue));

                if (isNotUcCompletedAtleastOnce)
                {
                    if (updateRisk?.RiskType.ToLower() == Constants.Originated.ToLower())
                    {
                        var linkedRisksInlcudingOriginating = _adatDBContext.EngagementRisks.Where(x => x.RiskId == updateRisk.RiskId && x.EngCode == updateRisk.EngCode && x.ItemCategory == updateRisk.ItemCategory).ToList();

                        foreach (var riskDetail in linkedRisksInlcudingOriginating)
                        {
                            if (updateRisk.Id != riskDetail.Id)
                                riskDetail.Rommflag = updateRisk.Rommflag.Value;
                            updateRiskControlsForRommFlag(riskDetail);
                        }
                        _adatDBContext.EngagementRisks.UpdateRange(linkedRisksInlcudingOriginating.Where(x => x.Id != updateRisk.Id).ToList());
                        _adatDBContext.SaveChanges();
                    }
                    else
                        updateRiskControlsForRommFlag(updateRisk);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void updateRiskControlsForRommFlag(EngagementRisk updateRiskDetail)
        {
            if (updateRiskDetail.Rommflag.HasValue && !updateRiskDetail.Rommflag.Value)
            {
                var controlsByEngCodeAndItem = _adatDBContext.EngagementControls.Where(x => x.EngCode == updateRiskDetail.EngCode && x.ItemId == updateRiskDetail.ItemId && x.ItemCategory.ToLower() == updateRiskDetail.ItemCategory.ToLower()).ToList();
                if (controlsByEngCodeAndItem != null && controlsByEngCodeAndItem.Any())
                {
                    var assignedControls = controlsByEngCodeAndItem.Where(x => x.RiskId == updateRiskDetail.RiskId && (x.Status == Constants.Assign || x.Status == Constants.Inprogress)).ToList();
                    if (assignedControls != null && assignedControls.Any())
                    {
                        var controlDetails = _adatDBContext.EngagementControlDetails.Where(c => c.EngCode == updateRiskDetail.EngCode && c.ItemId == updateRiskDetail.ItemId && c.ItemCategory.ToLower() == updateRiskDetail.ItemCategory.ToLower()).ToList();
                        List<EngagementControlDetail> controlDetailsToRemove = new List<EngagementControlDetail>();
                        foreach (var control in assignedControls)
                        {
                            control.Status = Constants.NotStarted;
                            bool isControlShared = controlsByEngCodeAndItem.Any(x => x.ControlId == control.ControlId && x.RiskId != updateRiskDetail.RiskId);
                            if (!isControlShared)
                            {
                                var controlDetail = controlDetails.FirstOrDefault(c => c.ControlId == control.ControlId && c.RiskId == updateRiskDetail.RiskId);
                                if (controlDetail != null)
                                    controlDetailsToRemove.Add(controlDetail);
                            }
                        }
                        if (assignedControls != null && assignedControls.Any())
                            _adatDBContext.EngagementControls.UpdateRange(assignedControls);
                        if (controlDetailsToRemove != null && controlDetailsToRemove.Any())
                            _adatDBContext.EngagementControlDetails.RemoveRange(controlDetailsToRemove);
                        _adatDBContext.SaveChanges();
                    }
                }
            }
        }
        public CreateCustomFieldReqDto AddNewCustomFields(CreateCustomFieldDto CustomFieldDto)
        {
            try
            {
                CreateCustomFieldReqDto response = new CreateCustomFieldReqDto();
                if (CustomFieldDto.FieldName.ToLower() == Constants.Risk.ToLower())
                {
                    if (string.IsNullOrEmpty(CustomFieldDto.ProcessId))
                    {
                        response.errorResponse = "Process Id is required";
                    }
                }
                if (CustomFieldDto.FieldName.ToLower() == Constants.ControlField.ToLower())
                {
                    if (string.IsNullOrEmpty(CustomFieldDto.RiskId))
                    {
                        response.errorResponse = "Risk Id is required";
                    }
                }
                if (CustomFieldDto.FieldName.ToLower() == Constants.IUCField.ToLower())
                {
                    if (string.IsNullOrEmpty(CustomFieldDto.ControlId))
                    {
                        response.errorResponse = "Control Id is required";
                    }
                }
                if (CustomFieldDto.FieldName.ToLower() == Constants.STField.ToLower())
                {
                    if (string.IsNullOrEmpty(CustomFieldDto.RiskId))
                    {
                        response.errorResponse = "Risk Id is required";
                    }
                }

                if (CustomFieldDto.FieldName.ToLower() == Constants.IPEField.ToLower())
                {
                    if (string.IsNullOrEmpty(CustomFieldDto.STId))
                    {
                        response.errorResponse = "ST Id is required";
                    }
                }
                if (CustomFieldDto.ActionType.ToLower() == Constants.Save.ToLower())
                {

                    string FieldId;
                    var MasterSectionAcronym = _adatDBContext.MasterSectionAcronyms.Where(c => c.ItemId == CustomFieldDto.ItemId).FirstOrDefault();
                    if (MasterSectionAcronym != null)
                    {
                        var RiskCustomFieldInfo = _adatDBContext.RiskCustomFields.Where(x => x.EngCode == CustomFieldDto.EngCode && x.FieldName.ToLower() == CustomFieldDto.FieldName.ToLower()).FirstOrDefault();
                        if (RiskCustomFieldInfo != null)
                        {
                            RiskCustomFieldInfo.LastGenerationCode += 1;
                            _adatDBContext.Update(RiskCustomFieldInfo);
                            _adatDBContext.SaveChanges();

                            FieldId = MasterSectionAcronym.Acronym + "-" + CustomFieldDto.FieldName.Substring(0, 1) + "-" + RiskCustomFieldInfo.LastGenerationCode.ToString() + "-C";
                            response = CreateRowBasedField(CustomFieldDto, FieldId);
                            response.FieldId = FieldId;
                            return response;
                        }
                        else
                        {
                            RiskCustomField riskCustomField = new RiskCustomField();
                            riskCustomField.EngCode = CustomFieldDto.EngCode;
                            riskCustomField.FieldName = CustomFieldDto.FieldName;
                            riskCustomField.LastGenerationCode = 1;

                            _adatDBContext.RiskCustomFields.Add(riskCustomField);
                            _adatDBContext.SaveChanges();
                            FieldId = MasterSectionAcronym.Acronym + "-" + CustomFieldDto.FieldName.Substring(0, 1) + "-1-C";
                            response = CreateRowBasedField(CustomFieldDto, FieldId);
                            response.FieldId = FieldId;
                            return response;
                        }
                    }
                    return response;

                }
                else if (CustomFieldDto.ActionType.ToLower() == Constants.Cancel.ToLower())
                {

                    var removeCustField = _adatDBContext.RiskCustomFields.Where(x => x.EngCode == CustomFieldDto.EngCode && x.FieldName.ToLower() == CustomFieldDto.FieldName.ToLower()).FirstOrDefault();
                    if (removeCustField != null && removeCustField.LastGenerationCode >= 1)
                    {
                        if (CustomFieldDto.FieldName.ToLower() == Constants.QuestionField.ToLower())
                        {
                            var RemoveUab = _adatDBContext.EngagementUabUps.Where(x => x.EngCode == CustomFieldDto.EngCode && x.QuestionId.Contains(CustomFieldDto.FieldName.Substring(0, 1) + "-" + removeCustField.LastGenerationCode.ToString())).OrderByDescending(a => a.Id).FirstOrDefault();
                            if (RemoveUab != null)
                            {
                                _adatDBContext.EngagementUabUps.Remove(RemoveUab);
                                _adatDBContext.SaveChanges();
                                response.Id = RemoveUab.Id;
                                response.FieldName = CustomFieldDto.FieldName;
                            }

                        }
                        else if (CustomFieldDto.FieldName.ToLower() == Constants.ProcessField.ToLower())
                        {
                            var RemoveUp = _adatDBContext.EngagementUabUps.Where(x => x.EngCode == CustomFieldDto.EngCode && x.ProcessId.Contains(CustomFieldDto.FieldName.Substring(0, 1) + "-" + removeCustField.LastGenerationCode.ToString())).OrderByDescending(a => a.Id).FirstOrDefault();
                            if (RemoveUp != null)
                            {
                                _adatDBContext.EngagementUabUps.Remove(RemoveUp);
                                _adatDBContext.SaveChanges();
                                response.Id = RemoveUp.Id;
                                response.FieldName = CustomFieldDto.FieldName;

                            }

                        }
                        else if (CustomFieldDto.FieldName.ToLower() == Constants.RiskField.ToLower())
                        {
                            var RemoveRisk = _adatDBContext.EngagementRisks.Where(x => x.EngCode == CustomFieldDto.EngCode && x.RiskId.Contains(CustomFieldDto.FieldName.Substring(0, 1) + "-" + removeCustField.LastGenerationCode.ToString())).OrderByDescending(a => a.Id).FirstOrDefault();
                            if (RemoveRisk != null)
                            {
                                _adatDBContext.EngagementRisks.Remove(RemoveRisk);
                                _adatDBContext.SaveChanges();
                                response.Id = RemoveRisk.Id;
                                response.FieldName = CustomFieldDto.FieldName;
                            }

                        }
                        else if (CustomFieldDto.FieldName.ToLower() == Constants.IUCField.ToLower())
                        {
                            var RemoveIUC = _adatDBContext.EngagementIucs.Where(x => x.EngCode == CustomFieldDto.EngCode && x.Iucid.Contains(CustomFieldDto.FieldName.Substring(0, 1) + "-" + removeCustField.LastGenerationCode.ToString())).OrderByDescending(a => a.Id).FirstOrDefault();
                            if (RemoveIUC != null)
                            {
                                _adatDBContext.EngagementIucs.Remove(RemoveIUC);
                                _adatDBContext.SaveChanges();
                                response.Id = RemoveIUC.Id;
                                response.FieldName = CustomFieldDto.FieldName;
                            }
                        }
                        else if (CustomFieldDto.FieldName.ToLower() == Constants.STField.ToLower())
                        {
                            var RemoveApST = _adatDBContext.EngagementApSts.Where(x => x.EngCode == CustomFieldDto.EngCode && x.Stid.Contains(CustomFieldDto.FieldName.Substring(0, 1) + "-" + removeCustField.LastGenerationCode.ToString())).OrderByDescending(a => a.Id).FirstOrDefault();
                            if (RemoveApST != null)
                            {
                                _adatDBContext.EngagementApSts.Remove(RemoveApST);
                                _adatDBContext.SaveChanges();
                                response.Id = RemoveApST.Id;
                                response.FieldName = CustomFieldDto.FieldName;
                            }
                        }
                        else if (CustomFieldDto.FieldName.ToLower() == Constants.IPEField.ToLower())
                        {
                            var RemoveIPE = _adatDBContext.EngagementApIpes.Where(x => x.EngCode == CustomFieldDto.EngCode && x.Ipeid.Contains(CustomFieldDto.FieldName.Substring(0, 1) + "-" + removeCustField.LastGenerationCode.ToString())).OrderByDescending(a => a.Id).FirstOrDefault();
                            if (RemoveIPE != null)
                            {
                                _adatDBContext.EngagementApIpes.Remove(RemoveIPE);
                                _adatDBContext.SaveChanges();
                                response.Id = RemoveIPE.Id;
                                response.FieldName = CustomFieldDto.FieldName;
                            }
                        }
                        else if (CustomFieldDto.FieldName.ToLower() == Constants.ControlField.ToLower())
                        {
                            var RemoveControl = _adatDBContext.EngagementControls.Where(x => x.EngCode == CustomFieldDto.EngCode && x.ControlId.Contains(CustomFieldDto.FieldName.Substring(0, 1) + "-" + removeCustField.LastGenerationCode.ToString())).OrderByDescending(a => a.Id).FirstOrDefault();
                            if (RemoveControl != null)
                            {
                                _adatDBContext.EngagementControls.Remove(RemoveControl);
                                _adatDBContext.SaveChanges();
                                response.Id = RemoveControl.Id;
                                response.FieldName = CustomFieldDto.FieldName;
                            }
                        }
                        removeCustField.LastGenerationCode -= 1;
                        _adatDBContext.Update(removeCustField);
                        _adatDBContext.SaveChanges();
                    }
                    return response;
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private CreateCustomFieldReqDto CreateRowBasedField(CreateCustomFieldDto createCustomFieldDto, string? fieldId)
        {
            switch (createCustomFieldDto.FieldName)
            {
                case Constants.QuestionField:
                    return CreateQuestionField(createCustomFieldDto, fieldId);
                case Constants.ProcessField:
                    return CreateProcessField(createCustomFieldDto, fieldId);
                case Constants.RiskField:
                    return CreateRiskField(createCustomFieldDto, fieldId);
                case Constants.ControlField:
                    return CreateControlField(createCustomFieldDto, fieldId);
                case Constants.IUCField:
                    return CreateIUCField(createCustomFieldDto, fieldId);
                case Constants.STField:
                    return CreateSTField(createCustomFieldDto, fieldId);
                case Constants.IPEField:
                    return CreateIPEField(createCustomFieldDto, fieldId);
                default:
                    return null;

            }
        }

        private CreateCustomFieldReqDto CreateIPEField(CreateCustomFieldDto createCustomFieldDto, string? fieldId)
        {
            EngagementApIpe engagementApIpe = new EngagementApIpe
            {
                EngCode = createCustomFieldDto.EngCode,
                Stid = createCustomFieldDto.STId,
                Ipeid = fieldId,
                CreatedTimeStamp = DateTime.UtcNow
            };
            _adatDBContext.EngagementApIpes.Add(engagementApIpe);
            _adatDBContext.SaveChanges();
            return new CreateCustomFieldReqDto
            {
                FieldName = createCustomFieldDto.FieldName,
                Id = engagementApIpe.Id
            };
        }

        private CreateCustomFieldReqDto CreateSTField(CreateCustomFieldDto createCustomFieldDto, string? fieldId)
        {
            EngagementApSt engagementApSt = new EngagementApSt
            {
                EngCode = createCustomFieldDto.EngCode,
                ItemId = createCustomFieldDto.ItemId,
                ItemCategory = Constants.Section,
                RiskId = createCustomFieldDto.RiskId,
                Stid = fieldId,
                CreatedTimestamp = DateTime.UtcNow
            };
            _adatDBContext.EngagementApSts.Add(engagementApSt);
            _adatDBContext.SaveChanges();
            return new CreateCustomFieldReqDto
            {
                FieldName = createCustomFieldDto.FieldName,
                Id = engagementApSt.Id
            };
        }

        private CreateCustomFieldReqDto CreateIUCField(CreateCustomFieldDto createCustomFieldDto, string? fieldId)
        {
            EngagementIuc engagementIuc = new EngagementIuc
            {
                EngCode = createCustomFieldDto.EngCode,
                CtrlId = createCustomFieldDto.ControlId,
                Iucid = fieldId,
                CreatedTimestamp = DateTime.UtcNow
            };
            _adatDBContext.EngagementIucs.Add(engagementIuc);
            _adatDBContext.SaveChanges();
            return new CreateCustomFieldReqDto
            {
                FieldName = createCustomFieldDto.FieldName,
                Id = engagementIuc.Id
            };
        }

        private CreateCustomFieldReqDto CreateControlField(CreateCustomFieldDto createCustomFieldDto, string? fieldId)
        {
            EngagementControl engagementControl = new EngagementControl
            {
                EngCode = createCustomFieldDto.EngCode,
                RiskId = createCustomFieldDto.RiskId,
                ItemId = createCustomFieldDto.ItemId,
                ItemCategory = Constants.Section,
                ControlId = fieldId,
                CreatedTimestamp = DateTime.UtcNow
            };
            _adatDBContext.EngagementControls.Add(engagementControl);
            _adatDBContext.SaveChanges();
            return new CreateCustomFieldReqDto
            {
                FieldName = createCustomFieldDto.FieldName,
                Id = engagementControl.Id
            };
        }

        private CreateCustomFieldReqDto CreateRiskField(CreateCustomFieldDto createCustomFieldDto, string? fieldId)
        {
            EngagementRisk engagementRisk = new EngagementRisk();
            engagementRisk.EngCode = createCustomFieldDto.EngCode;
            engagementRisk.ItemId = createCustomFieldDto.ItemId;
            engagementRisk.ItemName = createCustomFieldDto.ItemName;
            engagementRisk.ItemCategory = Constants.Section;
            engagementRisk.RiskCategory = createCustomFieldDto.RiskCategory;
            engagementRisk.ProcessId = createCustomFieldDto.ProcessId;
            if (!string.IsNullOrEmpty(createCustomFieldDto.QuestionId) && createCustomFieldDto.QuestionId.EndsWith("-C"))
                engagementRisk.QuestionId = createCustomFieldDto.QuestionId;
            //RECHECK- Origin to be added in Risk Detail table
            engagementRisk.RiskId = fieldId;
            engagementRisk.RiskType = Constants.Originated;
            _adatDBContext.EngagementRisks.Add(engagementRisk);
            _adatDBContext.SaveChanges();
            return new CreateCustomFieldReqDto
            {
                FieldName = createCustomFieldDto.FieldName,
                Id = engagementRisk.Id
            };
        }

        private CreateCustomFieldReqDto CreateProcessField(CreateCustomFieldDto createCustomFieldDto, string? fieldId)
        {
            EngagementUabUp engagementUp = new EngagementUabUp();
            engagementUp.EngCode = createCustomFieldDto.EngCode;
            engagementUp.ItemId = createCustomFieldDto.ItemId;
            engagementUp.ItemName = createCustomFieldDto.ItemName;
            engagementUp.ItemCategory = Constants.Section;
            engagementUp.QuestionCategory = Constants.Process;
            // engagementUp.Orgin = "AFID";
            engagementUp.Status = Constants.IP;
            engagementUp.ProcessId = fieldId;
            _adatDBContext.EngagementUabUps.Add(engagementUp);
            _adatDBContext.SaveChanges();
            return new CreateCustomFieldReqDto
            {
                FieldName = createCustomFieldDto.FieldName,
                Id = engagementUp.Id
            };
        }

        private CreateCustomFieldReqDto CreateQuestionField(CreateCustomFieldDto createCustomFieldDto, string? fieldId)
        {
            EngagementUabUp engagementUab = new EngagementUabUp();
            engagementUab.EngCode = createCustomFieldDto.EngCode;
            engagementUab.ItemId = createCustomFieldDto.ItemId;
            engagementUab.ItemName = createCustomFieldDto.ItemName;
            engagementUab.ItemCategory = Constants.Section;
            engagementUab.QuestionCategory = Constants.AB;
            //engagementUab.Orgin = "AFID";
            engagementUab.Status = Constants.IP;
            engagementUab.QuestionId = fieldId;
            _adatDBContext.EngagementUabUps.Add(engagementUab);
            _adatDBContext.SaveChanges();
            return new CreateCustomFieldReqDto
            {
                FieldName = createCustomFieldDto.FieldName,
                Id = engagementUab.Id
            };
        }

        public APIResponseDTO<EngReviewCommentRequestResponseDto> GetEngUABUPReviewCommentRequests(EngReviewCommentDto RequestDto)
        {
            var ApiResponse = new APIResponseDTO<EngReviewCommentRequestResponseDto>();
            EngReviewCommentRequestResponseDto response = new EngReviewCommentRequestResponseDto();
            try
            {
                string riskStepCategory = string.Empty;
                if (RequestDto.RiskStepCategeory.ToLower() == Constants.UAB.ToLower())
                    riskStepCategory = Constants.AB;
                else if (RequestDto.RiskStepCategeory.ToLower() == Constants.UP.ToLower())
                    riskStepCategory = Constants.Process;

                response.engReviewCommentRequestDtos = new List<EngReviewCommentRequestDto>();
                RiskPermissionDto riskPermissionDto = CheckEngRolewithStatus(RequestDto.Engcode, RequestDto.ItemId, RequestDto.ItemCategory, RequestDto.UserId, RequestDto.RiskStepCategeory);
                response.canView = riskPermissionDto.canView;
                response.canEdit = riskPermissionDto.canEdit;
                response.role = riskPermissionDto.role;
                response.canEditReview = riskPermissionDto.canEditReview;
                var SectionAllocation = GetEngAFSectionAllocationDtls(RequestDto.Engcode, RequestDto.ItemId);

                if (riskStepCategory.ToLower() == Constants.AB.ToLower() || riskStepCategory.ToLower() == Constants.Process.ToLower())
                {
                    response.engReviewCommentRequestDtos = GetEngReviewCommentRequestForUABUP(RequestDto.Engcode, RequestDto.ItemId, RequestDto.ItemName, RequestDto.ItemCategory, riskStepCategory, SectionAllocation);
                }
                //RECHECK - To remove if its not used for UC
                else if (RequestDto.RiskStepCategeory.ToLower() == Constants.UC.ToLower())
                {
                    response.engReviewCommentRequestDtos = GetEngReviewCommentRequestForUC(RequestDto.Engcode, RequestDto.ItemId, RequestDto.ItemCategory, SectionAllocation);
                }

                ApiResponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(ApiResponse, Constants.SuccessCode, null, null);
                ApiResponse.Result = response;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                ApiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(ApiResponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return ApiResponse;
        }

        public List<EngReviewCommentRequestDto> GetEngReviewCommentRequestForUABUP(string EngCode, string ItemId, string ItemName, string ItemCategory, string RiskStepCategory, List<EngagementAfSectionAllocation> SectionAllocation)
        {
            List<EngReviewCommentRequestDto> engReviewCommentRequestDto = new List<EngReviewCommentRequestDto>();
            var EngagementUabUps = _adatDBContext.EngagementUabUps.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && x.ItemCategory.ToLower() == ItemCategory.ToLower() && x.ItemName == ItemName && x.QuestionCategory.ToLower() == RiskStepCategory.ToLower()).ToList();
            if (EngagementUabUps != null && EngagementUabUps.Count > 0)
            {
                var EngReviewCommentRequest = _adatDBContext.EngagementReviewCommentRequests.Where(k => k.EngCode == EngCode && k.ItemId == ItemId && k.ItemCategory.ToLower() == ItemCategory.ToLower() && (k.RiskStepCategory.ToLower() == RiskStepCategory.ToLower() || k.RiskStepCategory.ToLower() == Constants.Risk.ToLower()) && k.IsDeleted == false).ToList();

                // var EngReviewCommentRequest = _adatDBContext.EngagementReviewCommentRequests.Where(k => k.EngCode == RequestDto.Engcode && (k.RiskStepCategory.ToLower() == RiskStepCategory.ToLower() || k.RiskStepCategory.ToLower() == Constants.Risk.ToLower()) && k.IsDeleted == false).ToList();
                //To check if v hav to get all the response here or to get response based on review request ID.

                var EngagementRisk = _adatDBContext.EngagementRisks.Where(x => x.EngCode == EngCode && x.ItemCategory.ToLower() == ItemCategory.ToLower() && x.ItemId == ItemId && x.RiskCategory.ToLower() == RiskStepCategory.ToLower()).ToList();
                List<int> EngagementRiskIdsMappedByUABUP = new List<int>();
                foreach (var UabUpItem in EngagementUabUps)
                {
                    var RiskItemIds = EngagementRisk.Where(x => x.ProcessId == UabUpItem.ProcessId).ToList().Select(c => c.Id);
                    if (RiskItemIds != null && RiskItemIds.Count() > 0)
                    {
                        EngagementRiskIdsMappedByUABUP.AddRange(RiskItemIds);
                    }

                    var reviewCommentsFrUab = EngReviewCommentRequest.Where(x => x.RiskStepId == UabUpItem.Id && x.RiskStepCategory.ToLower() == RiskStepCategory.ToLower()).ToList();
                    if (reviewCommentsFrUab != null && reviewCommentsFrUab.Count > 0)
                    {
                        var reviewUAB = AutoMapping.Mapper.Map<List<EngReviewCommentRequestDto>>(reviewCommentsFrUab);
                        foreach (var uab in reviewUAB)
                        {
                            if (uab.RiskStepCategory.ToLower() == Constants.AB.ToLower())
                            {
                                uab.ParentId = UabUpItem.QuestionId; // EngagementUabUps.Where(x => x.Id == uab.RiskStepId).FirstOrDefault()?.QuestionId;
                            }
                            else if (uab.RiskStepCategory.ToLower() == Constants.Process.ToLower())
                            {
                                uab.ParentId = UabUpItem.ProcessId; // EngagementUabUps.Where(x => x.Id == uab.RiskStepId).FirstOrDefault()?.ProcessId;
                            }
                            //To send the last modified role id
                            uab.LastRoleId = GetLastRoleIdByModifiedUserId(SectionAllocation, uab.ModifiedUserId);
                        }
                        engReviewCommentRequestDto.AddRange(reviewUAB);
                    }
                }
                var UniqueRiskIdsMappedByUABUP = EngagementRiskIdsMappedByUABUP.Distinct();
                foreach (var RiskId in UniqueRiskIdsMappedByUABUP)
                {
                    var reviewCommentsFrRisk = EngReviewCommentRequest.Where(x => x.RiskStepId == RiskId && x.RiskStepCategory.ToLower() == Constants.Risk.ToLower()).ToList();
                    if (reviewCommentsFrRisk != null && reviewCommentsFrRisk.Count > 0)
                    {
                        var ReviewRisks = AutoMapping.Mapper.Map<List<EngReviewCommentRequestDto>>(reviewCommentsFrRisk);
                        foreach (var reviewRisk in ReviewRisks)
                        {
                            reviewRisk.ParentId = EngagementRisk.Where(x => x.Id == reviewRisk.RiskStepId).FirstOrDefault()?.RiskId;
                            reviewRisk.LastRoleId = GetLastRoleIdByModifiedUserId(SectionAllocation, reviewRisk.ModifiedUserId);
                        }
                        engReviewCommentRequestDto.AddRange(ReviewRisks);
                    }
                }

            }
            if (engReviewCommentRequestDto.Any())
            {
                var EngReviewCommentResponse = _adatDBContext.EngagementReviewCommentResponses.Where(k => k.IsDeleted == false && k.EngCode == EngCode).ToList();

                foreach (var item in engReviewCommentRequestDto)
                {
                    item.UserName = GetUserNameByMailId(item.CreatedUserId);
                    item.engReviewCommentResponses = new List<EngReviewCommentResponseDto>();
                    var EngaementReviewResponseByReviewId = AutoMapping.Mapper.Map<List<EngReviewCommentResponseDto>>(EngReviewCommentResponse.Where(x => x.ReviewReqId == item.Id).ToList());
                    item.engReviewCommentResponses = EngaementReviewResponseByReviewId;
                    foreach (var commentResponse in item.engReviewCommentResponses)
                    {
                        commentResponse.UserName = GetUserNameByMailId(commentResponse.UserId);
                    }
                }
            }

            return engReviewCommentRequestDto;
        }

        public List<EngReviewCommentRequestDto> GetEngReviewCommentRequestForUC(string EngCode, string ItemId, string ItemCategory, List<EngagementAfSectionAllocation> SectionAllocation)
        {
            var EngReviewCommentRequest = _adatDBContext.EngagementReviewCommentRequests.Where(k => k.EngCode == EngCode
            && k.ItemId == ItemId && k.ItemCategory.ToLower() == ItemCategory.ToLower() && k.IsDeleted == false
            && (k.RiskStepCategory.ToLower() == Constants.ControlField.ToLower() || k.RiskStepCategory.ToLower() == Constants.IUCField.ToLower())).ToList();

            List<EngReviewCommentRequestDto> engReviewCommentRequestDto = new List<EngReviewCommentRequestDto>();
            if (EngReviewCommentRequest.Any())
            {
                engReviewCommentRequestDto = AutoMapping.Mapper.Map<List<EngReviewCommentRequestDto>>(EngReviewCommentRequest);
                var controlIds = EngReviewCommentRequest.Where(k => k.RiskStepCategory.ToLower() == Constants.ControlField.ToLower()).Select(k => k.RiskStepId).Distinct();
                var iucIds = EngReviewCommentRequest.Where(k => k.RiskStepCategory.ToLower() == Constants.IUCField.ToLower()).Select(k => k.RiskStepId).Distinct();
                var EngagementControls = _adatDBContext.EngagementControlDetails.Where(k => controlIds.Contains(k.Id)).ToList();
                var EngagementIUC = _adatDBContext.EngagementIucs.Where(k => iucIds.Contains(k.Id)).ToList();
                var ReviewRequestIds = EngReviewCommentRequest.Select(k => k.Id).ToList();
                var EngReviewCommentResponses = _adatDBContext.EngagementReviewCommentResponses.Where(k => k.IsDeleted == false && k.EngCode == EngCode
                                                && ReviewRequestIds.Contains((int)k.ReviewReqId)).ToList();


                foreach (var review in engReviewCommentRequestDto)
                {
                    if (review.RiskStepCategory.ToLower() == Constants.ControlField.ToLower())
                    {
                        review.ParentId = EngagementControls.FirstOrDefault(k => k.Id == review.RiskStepId)?.ControlId;
                    }
                    else if (review.RiskStepCategory.ToLower() == Constants.IUCField.ToLower())
                    {
                        review.ParentId = EngagementIUC.FirstOrDefault(k => k.Id == review.RiskStepId)?.Iucid;
                    }
                    review.LastRoleId = GetLastRoleIdByModifiedUserId(SectionAllocation, review.ModifiedUserId);

                    review.UserName = GetUserNameByMailId(review.CreatedUserId);
                    review.engReviewCommentResponses = new List<EngReviewCommentResponseDto>();
                    var EngaementReviewResponseByReviewId = AutoMapping.Mapper.Map<List<EngReviewCommentResponseDto>>(EngReviewCommentResponses.Where(x => x.ReviewReqId == review.Id).ToList());
                    review.engReviewCommentResponses = EngaementReviewResponseByReviewId;
                    foreach (var commentResponse in review.engReviewCommentResponses)
                    {
                        commentResponse.UserName = GetUserNameByMailId(commentResponse.UserId);
                    }
                }
            }
            return engReviewCommentRequestDto;
        }

        public int GetLastRoleIdByModifiedUserId(List<EngagementAfSectionAllocation> SectionAllocation, string UserId)
        {
            if (SectionAllocation.Any())
            {
                var EngagementRoleId = SectionAllocation.FirstOrDefault(x => x.UserId == UserId)?.EngagementRoleId;

                if (EngagementRoleId != null)
                {
                    return EngagementRoleId.Value;
                }
            }
            return 0;
        }
        public List<EngagementAfSectionAllocation> GetEngAFSectionAllocationDtls(string EngCode, string ItemId)
        {
            var engdetail = _adatDBContext.EngagementDetails.Where(x => x.EngagementCode == EngCode).FirstOrDefault();
            var sectionConfigDetail = new EngagementAfSectionConfig();
            var SectionAllocation = new List<EngagementAfSectionAllocation>();
            if (engdetail != null)
            {
                sectionConfigDetail = _adatDBContext.EngagementAfSectionConfigs.Where(c => c.EngagementDetailsId == engdetail.Id && c.SectionCode == ItemId).FirstOrDefault();
                if (sectionConfigDetail != null)
                     SectionAllocation = _adatDBContext.EngagementAfSectionAllocations.Where(x => x.EngAfsectionConfigId == sectionConfigDetail.Id && x.EngagementCode == EngCode).ToList();
            }
            return SectionAllocation;
        }

        private string? GetUserNameByMailId(string? userId)
        {
            var UserDetails = _adatDBContext.UserPrivileges.Where(x => x.UserId == userId).FirstOrDefault();
            if (UserDetails != null)
            {
                return UserDetails.UserName;
            }
            else
            {
                return null;
            }
        }

        public APIResponseDTO<List<MasterClassificationDto>> GetMasterClassification()
        {
            var response = new APIResponseDTO<List<MasterClassificationDto>>();
            try
            {
                var MasterClassifications = AutoMapping.Mapper.Map<List<MasterClassificationDto>>(_adatDBContext.MasterClassifications.ToList());
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = MasterClassifications;
            }

            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
            return response;
        }

        public APIResponseDTO<string> CreateEngagementAttachment(EngagementWorkPaperAttachmentDto engAttach)
        {
            var Apiresponse = new APIResponseDTO<string>();
            try
            {
                if (engAttach != null)
                {
                    _adatDBContext.EngagementWorkPaperAttachments.Add(AutoMapping.Mapper.Map<EngagementWorkPaperAttachment>(engAttach));
                    _adatDBContext.SaveChanges();
                    // return "WorkPaper Created";
                    Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, Constants.EngRisk_Cre_EngAttach_Cre_Workpaper_Succ, null);

                }
                else
                {
                    Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, Constants.EngRisk_Cre_EngAttach_Cre_Workpaper_Fail, null);

                    // return "Creation Failed";
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
            return Apiresponse;
        }

        public APIResponseDTO<List<MasterRiskStepStatusDto>> GetMasterRiskStepStatus()
        {
            var Apiresponse = new APIResponseDTO<List<MasterRiskStepStatusDto>>();
            try
            {
                List<int> IdsToIgnore = new List<int> { Constants.NotStarted, Constants.R4, Constants.IPEQCR2, Constants.Done, Constants.Completed, Constants.Applicable };
                List<MasterRiskStepStatusDto> response = new List<MasterRiskStepStatusDto>();
                response = AutoMapping.Mapper.Map<List<MasterRiskStepStatusDto>>(_adatDBContext.MasterRiskStepStatuses.Where(k => !IdsToIgnore.Contains(k.Id)).ToList());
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

        public APIResponseDTO<string> ViewWorkPaper(RiskRequestDto req)
        {
            var Apiresponse = new APIResponseDTO<string>();
            string response = "";
            try
            {

                var EngWorkPaperAttach = new List<EngagementWorkPaperAttachment>();
                if (req.RiskProcess.ToLower() == Constants.DI.ToLower())
                {
                    EngWorkPaperAttach = _adatDBContext.EngagementWorkPaperAttachments.Where(x => x.EngCode == req.EngCode && x.ControlId == req.ControlId
                   && x.RiskProcess.ToLower() == req.RiskProcess.ToLower()).ToList();
                }
                else
                {
                    EngWorkPaperAttach = _adatDBContext.EngagementWorkPaperAttachments.Where(x => x.EngCode == req.EngCode && x.ItemId == req.ItemId
                   && x.RiskProcess.ToLower() == req.RiskProcess.ToLower()).ToList();
                }
                response = EngWorkPaperAttach.OrderByDescending(x => x.CreatedTimestamp).Select(x => x.Url).FirstOrDefault();
                if (EngWorkPaperAttach == null)
                {
                    Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, Constants.EngRisk_View_Workpaper_Fail, null);
                }
                else
                {
                    Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                    Apiresponse.Result = response;
                }
            }
            catch (Exception Ex)
            {
                _aPIErrorHelper.CreateErrorLogs(Ex.Message, Ex.StackTrace);

                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, Ex.Message);

            }
            return Apiresponse;

        }

        public APIResponseDTO<List<EngagementControlDetailsDto>> GetControlsByRiskId(string RiskId, string EngCode, string ItemId, string ItemCategory)
        {
            // Item Id is added in EngagementControls to maintain applicable / not applocable status Itemwise.
            var Apiresponse = new APIResponseDTO<List<EngagementControlDetailsDto>>();
            try
            {
                var engagementControls = _adatDBContext.EngagementControls.Where(t => t.RiskId == RiskId && t.EngCode == EngCode && t.ItemId == ItemId && t.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();

                var controlIds = engagementControls.Select(ec => ec.ControlId).ToList();

                var controlDetails = _adatDBContext.EngagementControlDetails.Where(e => e.EngCode == EngCode && e.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();

                var EngControlFrequency = _adatDBContext.MasterControlFrequencies.ToList();

                var engagementIucs = _adatDBContext.EngagementIucs.Where(b => b.EngCode == EngCode).ToList();

                var branchDetail = _adatDBContext.EngagementMappingCtrlBranches.Where(b => b.RiskId == RiskId && b.EngCode == EngCode).ToList();
                var masterIucs = _adatDBContext.MasterIucs.ToList();

                var iucDetails = new List<EngagementIucDetail>();

                foreach (var engagementIuc in engagementIucs)
                {
                    var iucDetail = _adatDBContext.EngagementIucDetails.FirstOrDefault(x => x.EngCode == EngCode && x.Iucid == engagementIuc.Iucid);
                    if (iucDetail != null)
                        iucDetails.Add(iucDetail);
                }

                List<EngagementControlDetailsDto> result = new List<EngagementControlDetailsDto>();

                foreach (var control in engagementControls)
                {
                    var controlDetail = controlDetails.FirstOrDefault(e => e.ControlId == control.ControlId);

                    var engagementIucIds = engagementIucs.Where(e => e.CtrlId == control.ControlId).Select(e => e.Iucid).ToList();

                    var iucDetailsForControl = new List<EngIUCDetailDto>();

                    foreach (var engagementIucId in engagementIucIds)
                    {
                        var iucDetail = iucDetails.FirstOrDefault(i => i.Iucid == engagementIucId);

                        if (iucDetail != null)
                        {
                            var iucDto = new EngIUCDetailDto
                            {
                                iucId = iucDetail.Iucid,
                                iucDescription = iucDetail.Iucdescription,
                                iucSource = iucDetail.Iucsource,
                                //status = iucDetail.Status,
                                status = engagementIucs.FirstOrDefault(x => x.Iucid == iucDetail.Iucid && x.CtrlId == control.ControlId)?.Status,
                                isEditable = (controlDetails == null || (control.ItemId == ItemId && control.ItemCategory.ToLower() == ItemCategory.ToLower())) ? true : false
                            };

                            iucDetailsForControl.Add(iucDto);
                        }
                        else
                        {
                            var iuc = _adatDBContext.EngagementIucs.FirstOrDefault(x => x.EngCode == EngCode && x.Iucid == engagementIucId);
                            if (iuc != null)
                                iucDetailsForControl.Add(new EngIUCDetailDto { iucId = iuc.Iucid, iucDescription = masterIucs.FirstOrDefault(c => c.IucId == iuc.Iucid)?.IucDescription });
                        }
                    }

                    var ControlFrequency = EngControlFrequency.Where(k => k.Id == controlDetail?.ControlFrequency).Select(i => new MasterControlFrequencyDto
                    {
                        Id = i.Id,
                        Name = i.Name,
                    }).ToList();

                    var branchDetailForControl = branchDetail.Where(e => e.CtrlId == control.ControlId).Select(b => new EngagementMappingCtrlBranchdto { BranchId = b.BranchId }).ToList();

                    var engcontroldetails = new EngagementControlDetailsDto
                    {
                        Id = controlDetail?.Id,
                        EngCode = control.EngCode,
                        RiskId = controlDetail?.RiskId,
                        ControlId = control.ControlId,
                        ControlDescription = controlDetail?.ControlDescription,
                        ControlOwner = controlDetail?.ControlOwner,
                        NatureControl = controlDetail?.NatureControl,
                        Itsystem = controlDetail?.Itsystem,
                        ControlFrequency = (ControlFrequency == null || ControlFrequency.Count() == 0) ? null : ControlFrequency.First(),
                        Status = control.Status == null ? Constants.NotStarted : control.Status,
                        Attachment = controlDetail?.Attachment,
                        branchDetail = branchDetailForControl,
                        iucDetails = iucDetailsForControl,
                        isEditableByItem = controlDetail == null ? true : ((controlDetail.ItemId == ItemId && controlDetail.ItemCategory.ToLower() == ItemCategory.ToLower())) ? true : false,

                    };

                    bool allIUCComplete = true;
                    if (iucDetailsForControl != null && iucDetailsForControl.Count > 0)
                    {
                        foreach (var iuc in iucDetailsForControl)
                        {
                            if (iuc.status != Constants.NotApplicable || iuc.status != Constants.Assign)
                            {
                                allIUCComplete = false;
                                break;
                            }
                        }
                    }
                    engcontroldetails.EnableAssign = (controlDetail?.ControlDescription != null && controlDetail?.ControlOwner != null && controlDetail?.NatureControl != null && controlDetail?.Itsystem != null && allIUCComplete == true) ? true : false;
                    result.Add(engcontroldetails);

                }
                Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                Apiresponse.Result = result;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return Apiresponse;
        }
        public DIExcelDto GetDIExcel(string EngCode, string ItemId, string ItemCategory, string ControlId)
        {
            var EngDI = _adatDBContext.EngagementDis.FirstOrDefault(x => x.EngCode == EngCode && x.CtrlId == ControlId);
            var EngControls = _adatDBContext.EngagementControls.Where(k => k.EngCode == EngCode &&
            k.ItemId == ItemId && k.ItemCategory.ToLower() == ItemCategory.ToLower() && k.ControlId == ControlId);
            var EngControlDetails = _adatDBContext.EngagementControlDetails.FirstOrDefault(k => k.EngCode == EngCode &&
            k.ItemId == ItemId && k.ItemCategory.ToLower() == ItemCategory.ToLower() && k.ControlId == ControlId);
            var RiskIds = EngControls.Select(k => k.RiskId).ToList();
            var RiskDetails = _adatDBContext.EngagementRiskDetails.Where(d => d.EngCode == EngCode && d.ItemCategory.ToLower() == ItemCategory.ToLower() && RiskIds.Contains(d.RiskId)).ToList();
            var FSLevelAssignedToSections = _adatDBContext.EngagementRisks.Where(k => k.EngCode == EngCode && k.ItemCategory.ToLower() == ItemCategory.ToLower() && RiskIds.Contains(k.RiskId)).ToList();
            var EngAssertionMapping = _adatDBContext.EngagementAssertionMappings.Where(am => RiskIds.Contains(am.RiskId ?? "") && am.EngCode == EngCode && am.ItemCategory.ToLower() == ItemCategory.ToLower() && am.ItemId == ItemId).ToList();
            var MasterAssertions = _adatDBContext.MasterAssertions.ToList();
            var MasterClassifications = _adatDBContext.MasterClassifications.ToList();
            DIExcelDto diExcelDto = new DIExcelDto
            {
                ControlId = ControlId,
                ControlDescription = EngControlDetails?.ControlDescription,
                NatureOfControl = EngControlDetails?.NatureControl,
                DesignOfControlConclusion = EngDI.DesTestingConc == true ? Constants.Effective : Constants.NotEffective,
                ImplementationOfControlConclusion = EngDI.ImplTestingConc == true ? Constants.Effective : Constants.NotEffective,
                ImplementationProcedure = _adatDBContext.MasterDesignAndImplProcedures.FirstOrDefault(k => k.Id == EngDI.DiimplementationProcedure)?.Type,
                DIRiskDetails = new List<DIRiskDetails>()
            };
            foreach (var control in EngControls)
            {
                var RiskDetail = RiskDetails.Where(k => k.RiskId == control?.RiskId).FirstOrDefault();
                diExcelDto.DIRiskDetails.Add(new DIRiskDetails
                {
                    RiskId = control?.RiskId,
                    RommDescription = RiskDetail != null ? RiskDetail.RiskDescription : "",
                    IsRiskFraud = RiskDetail != null ? RiskDetail.IsRiskFraud : null,
                    FsLevelAssignedSectionDtos = FSLevelAssignedToSections.Where(k => k.RiskId == control?.RiskId).Select(k =>
                                         new FsLevelAssignedSectionDto { ItemId = k.ItemId, ItemName = k.ItemName }).ToList(),
                    EngRiskAssertionsDtos = EngAssertionMapping.Where(a => a.RiskId == control?.RiskId).Select(a => new EngRiskAssertionsDto
                    {
                        AssertionId = a.AssertionId,
                        AssertionName = MasterAssertions.Where(ma => ma.AssertionId == a.AssertionId).FirstOrDefault()?.AssertionName,
                        ClassificationName = MasterClassifications.Where(k => k.Id == a.ClassificationId).FirstOrDefault()?.Classification,
                    }).ToList()
                });
            }

            return diExcelDto;

        }

        public OEExcelDto GetOEExcel(string EngCode, string ItemId, string ItemCategory, string ControlId)
        {
            var EngDI = _adatDBContext.EngagementDis.FirstOrDefault(x => x.EngCode == EngCode && x.CtrlId == ControlId);
            var EngControls = _adatDBContext.EngagementControls.Where(k => k.EngCode == EngCode &&
            k.ItemId == ItemId && k.ItemCategory.ToLower() == ItemCategory.ToLower() && k.ControlId == ControlId);
            var EngControlDetails = _adatDBContext.EngagementControlDetails.FirstOrDefault(k => k.EngCode == EngCode &&
            k.ItemId == ItemId && k.ItemCategory.ToLower() == ItemCategory.ToLower() && k.ControlId == ControlId);
            var EngApOeDetails = _adatDBContext.EngagementApOeDetails.FirstOrDefault(k => k.EngCode == EngCode &&
            k.ItemId == ItemId && k.ItemCategory.ToLower() == ItemCategory.ToLower() && k.ControlId == ControlId);
            var EngOeDetails = _adatDBContext.EngagementOetDetails.FirstOrDefault(k => k.EngCode == EngCode &&
              k.ItemId == ItemId && k.ItemCategory.ToLower() == ItemCategory.ToLower() && k.ControlId == ControlId);
            var RiskIds = EngControls.Select(k => k.RiskId).ToList();
            var RiskDetails = _adatDBContext.EngagementRiskDetails.Where(d => d.EngCode == EngCode && d.ItemCategory.ToLower() == ItemCategory.ToLower() && RiskIds.Contains(d.RiskId)).ToList();
            var FSLevelAssignedToSections = _adatDBContext.EngagementRisks.Where(k => k.EngCode == EngCode && k.ItemCategory.ToLower() == ItemCategory.ToLower() && RiskIds.Contains(k.RiskId)).ToList();
            var EngAssertionMapping = _adatDBContext.EngagementAssertionMappings.Where(am => RiskIds.Contains(am.RiskId ?? "") && am.EngCode == EngCode && am.ItemCategory.ToLower() == ItemCategory.ToLower() && am.ItemId == ItemId).ToList();
            var MasterAssertions = _adatDBContext.MasterAssertions.ToList();
            var MasterClassifications = _adatDBContext.MasterClassifications.ToList();
            var MasterNature = _adatDBContext.MasterNatures.ToList();
            OEExcelDto OEExcelDto = new OEExcelDto();

            if (EngDI?.DesTestingConc == true && EngDI?.ImplTestingConc == true)
            {
                OEExcelDto.ControlId = ControlId;
                OEExcelDto.ControlDescription = EngControlDetails?.ControlDescription;
                OEExcelDto.DesignOfControlConclusion = Constants.Effective;
                OEExcelDto.ImplementationOfControlConclusion = Constants.Effective;
                OEExcelDto.ImplementationProcedure = EngDI != null ?
                _adatDBContext.MasterDesignAndImplProcedures.FirstOrDefault(k => k.Id == EngDI.DiimplementationProcedure)?.Type ?? "" : "";
                OEExcelDto.Nature = EngApOeDetails != null ?
                MasterNature.Where(x => x.Id == EngApOeDetails.Nature).FirstOrDefault()?.Name ?? "" : "";
                OEExcelDto.Timing = EngApOeDetails != null ? EngApOeDetails.Timing : "";
                OEExcelDto.Extent = EngApOeDetails != null ? EngApOeDetails.Extent : "";
                OEExcelDto.ConclusionOfTestOE = EngOeDetails?.Conclusion == true ? Constants.Effective : Constants.NotEffective;
                OEExcelDto.DIRiskDetails = new List<DIRiskDetails>();

                foreach (var control in EngControls)
                {
                    var RiskDetail = RiskDetails.Where(k => k.RiskId == EngDI?.RiskId).FirstOrDefault();
                    OEExcelDto.DIRiskDetails.Add(new DIRiskDetails
                    {
                        RiskId = control?.RiskId,
                        RommDescription = RiskDetail != null ? RiskDetail.RiskDescription : "",
                        IsRiskFraud = RiskDetail != null ? RiskDetail.IsRiskFraud : null,
                        FsLevelAssignedSectionDtos = FSLevelAssignedToSections.Where(k => k.RiskId == EngDI?.RiskId).Select(k =>
                                             new FsLevelAssignedSectionDto { ItemId = k.ItemId, ItemName = k.ItemName }).ToList(),
                        EngRiskAssertionsDtos = EngAssertionMapping.Where(a => a.RiskId == EngDI?.RiskId).Select(a => new EngRiskAssertionsDto
                        {
                            AssertionId = a.AssertionId,
                            AssertionName = MasterAssertions.Where(ma => ma.AssertionId == a.AssertionId).FirstOrDefault()?.AssertionName,
                            ClassificationName = MasterClassifications.Where(k => k.Id == a.ClassificationId).FirstOrDefault()?.Classification,
                        }).ToList()
                    });
                }
            }
            return OEExcelDto;

        }

        public APIResponseDTO<List<ProcessDto>> GetProcessByItemId(string ItemId)
        {
            var Apiresponse = new APIResponseDTO<List<ProcessDto>>();
            try
            {
                List<ProcessDto> ProcessDetails = new List<ProcessDto>();
                var MasterMappingQuestions = _adatDBContext.MasterMappingQuestions.Where(x => x.ItemId == ItemId).ToList();
                if (MasterMappingQuestions != null && MasterMappingQuestions.Count > 0)
                {
                    var masterProcess = _adatDBContext.MasterProcesses.ToList();
                    foreach (var masterMappingQuestion in MasterMappingQuestions)
                    {
                        if (!ProcessDetails.Any(k => k.ProcessId == masterMappingQuestion.ProcessId))
                        {
                            ProcessDetails.Add(new ProcessDto
                            {
                                ProcessId = masterMappingQuestion.ProcessId,
                                ProcessName = masterProcess.Where(x => x.ProcessId == masterMappingQuestion.ProcessId).FirstOrDefault()?.ProcessName
                            });
                        }
                    }
                }
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                Apiresponse.Result = ProcessDetails;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return Apiresponse;
        }


        public APIResponseDTO<List<ProcessDto>> GetProcessByItemIdAndQuestionId(string ItemId, string QuestionId)
        {
            var Apiresponse = new APIResponseDTO<List<ProcessDto>>();
            try
            {
                List<ProcessDto> ProcessDetails = new List<ProcessDto>();
                var MasterMappingQuestions = _adatDBContext.MasterMappingQuestions.Where(x => x.ItemId == ItemId && x.QuestionId == QuestionId).ToList();
                if (MasterMappingQuestions != null && MasterMappingQuestions.Count > 0)
                {
                    var masterProcess = _adatDBContext.MasterProcesses.ToList();
                    foreach (var masterMappingQuestion in MasterMappingQuestions)
                    {
                        if (!ProcessDetails.Any(k => k.ProcessId == masterMappingQuestion.ProcessId))
                        {
                            ProcessDetails.Add(new ProcessDto
                            {
                                ProcessId = masterMappingQuestion.ProcessId,
                                ProcessName = masterProcess.Where(x => x.ProcessId == masterMappingQuestion.ProcessId).FirstOrDefault()?.ProcessName
                            });
                        }
                    }
                }
                Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                Apiresponse.Result = ProcessDetails;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return Apiresponse;
        }

        private bool GetEngRiskStatusDetailForSubmition(string EngCode, string ItemId, string ItemCategory, string EngRiskStatus)
        {
            var engRiskStatus = _adatDBContext.EngagementRiskStatuses.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && x.ItemCategory == ItemCategory && x.RiskProcess == EngRiskStatus).FirstOrDefault();
            if (engRiskStatus.IsCompletedOnce == true)
                return true;
            else
                return false;
        }
        public APIResponseDTO<EngUCRiskDetaisResponse> GetEngUCRiskDetails(RiskRequestDto requestDto)
        {
            var apiresponse = new APIResponseDTO<EngUCRiskDetaisResponse>();
            try
            {
                EngUCRiskDetaisResponse response = new EngUCRiskDetaisResponse();
                RiskPermissionDto riskPermissionDto = CheckEngRolewithStatus(requestDto.EngCode, requestDto.ItemId, requestDto.ItemCategory, requestDto.userId, requestDto.RiskProcess);
                response.canView = riskPermissionDto.canView;
                response.canEdit = riskPermissionDto.canEdit;
                response.canEditReview = riskPermissionDto.canEditReview;
                response.roleId = riskPermissionDto.role;
                response.IsLastReviewer = riskPermissionDto.isLastReviewer;
                response.EngCode = requestDto.EngCode;
                response.ItemId = requestDto.ItemId;
                response.ItemCategory = requestDto.ItemCategory;
                response.canSubmit = (GetEngRiskStatusDetailForSubmition(requestDto.EngCode, requestDto.ItemId, requestDto.ItemCategory, Constants.UAB) && GetEngRiskStatusDetailForSubmition(requestDto.EngCode, requestDto.ItemId, requestDto.ItemCategory, Constants.UP));
                var engagementRisks = _adatDBContext.EngagementRisks.Where(p => p.EngCode == requestDto.EngCode && p.ItemId == requestDto.ItemId && p.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower() && p.Rommflag.HasValue && p.Rommflag.Value).ToList();
                var riskIds = engagementRisks.Select(r => r.RiskId).ToList();
                //var riskDetails = _adatDBContext.EngagementRiskDetails.Where(d => d.EngCode == requestDto.EngCode && d.Rommflag == true && riskIds.Contains(d.RiskId)).ToList();
                response.EngUCRiskDetailsDtos = new List<EngUCRiskDetailsDto>();

                if (engagementRisks != null)
                {
                    var assertionMapping = _adatDBContext.EngagementAssertionMappings.Where(am => riskIds.Contains(am.RiskId ?? "") && am.EngCode == requestDto.EngCode && am.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower() && am.ItemId == requestDto.ItemId).ToList();
                    var engRisksForFSLevelAssigned = _adatDBContext.EngagementRisks.Where(x => x.EngCode == requestDto.EngCode && riskIds.Contains(x.RiskId)).ToList();
                    var engagementMappingRiskBranches = _adatDBContext.EngagementMappingRiskBranches.Where(x => x.EngCode == requestDto.EngCode && riskIds.Contains(x.RiskId)).ToList();
                    var masterProcess = _adatDBContext.MasterProcesses.ToList();
                    var engagementBranchDetails = _adatDBContext.EngagementBranchDetails.Where(k => k.EngagementCode == requestDto.EngCode);
                    var engagementUabUps = _adatDBContext.EngagementUabUps.Where(u => u.EngCode == requestDto.EngCode && u.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower() && u.ItemId == requestDto.ItemId).ToList();
                    var masterAssertions = _adatDBContext.MasterAssertions.ToList();
                    var masterClassifications = _adatDBContext.MasterClassifications.ToList();
                    var engagementRiskDetails = _adatDBContext.EngagementRiskDetails.Where(c => c.EngCode == requestDto.EngCode && c.ItemId == requestDto.ItemId && c.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower()).ToList();

                    foreach (var risk in engagementRisks)
                    {
                        var riskBranchIds = engagementMappingRiskBranches.Where(e => e.RiskId == risk.RiskId).Select(e => e.BranchId).ToList();
                        var engUCRiskDetailsDto = new EngUCRiskDetailsDto
                        {
                            processId = risk.ProcessId,
                            processName = masterProcess.FirstOrDefault(u => u.ProcessId == risk.ProcessId) == null ? engagementUabUps.FirstOrDefault(x => x.ProcessId == risk.ProcessId)?.ProcessName : masterProcess.FirstOrDefault(u => u.ProcessId == risk.ProcessId)?.ProcessName,
                            riskId = risk.RiskId,
                            riskDescription = risk.RiskDescription,
                            riskCategory = risk.RiskCategory,
                            fsLevelAssignedSectionDtos = engRisksForFSLevelAssigned.Where(am => am.RiskId == risk.RiskId).Select(i => new FsLevelAssignedSectionDto
                            {
                                ItemId = i.ItemId,
                                ItemName = i.ItemName
                            }).ToList(),
                            isRiskFraud = engagementRiskDetails.FirstOrDefault(c => c.RiskId == risk.RiskId)?.IsRiskFraud ?? false,
                            engRiskAssertions = assertionMapping.Where(a => a.RiskId == risk.RiskId).Select(a => new EngRiskAssertionsDto
                            {
                                Id = a.Id,
                                ClassificationId = a.ClassificationId,
                                ClassificationName = masterClassifications.FirstOrDefault(k => k.Id == a.ClassificationId)?.Classification,
                                AssertionId = a.AssertionId,
                                AssertionName = masterAssertions.FirstOrDefault(ma => ma.AssertionId == a.AssertionId)?.AssertionName
                            }).ToList(),
                            engagementBranches = engagementBranchDetails.Where(a => riskBranchIds.Contains(a.Id)).Select(b => new EngBranchDto
                            {
                                BranchId = b.Id,
                                BranchLocation = b.BranchLocation
                            }).ToList(),
                            isBranchAll = engagementRiskDetails.FirstOrDefault(c => c.RiskId == risk.RiskId)?.IsBranchAll ?? false,
                            status = GetEngUCRiskStatusbyControlDetails(requestDto.EngCode, requestDto.ItemId, requestDto.ItemCategory, risk.RiskId)
                            // need to add IsEditable flag for risk based on item
                        };
                        response.EngUCRiskDetailsDtos.Add(engUCRiskDetailsDto);
                    }
                    response.IsComplete = true;
                    if (response.EngUCRiskDetailsDtos.Any(x => x.status != Constants.Completed))
                        response.IsComplete = false;
                    var engRiskStatus = _adatDBContext.EngagementRiskStatuses.FirstOrDefault(x => x.EngCode == requestDto.EngCode && x.ItemId == requestDto.ItemId && x.ItemCategory == requestDto.ItemCategory && x.RiskProcess == Constants.UC)?.RiskProcess;
                    response.OverAllStatus = GetEngRiskStatus(requestDto.EngCode, requestDto.ItemId, requestDto.ItemCategory, engRiskStatus);
                }
                apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.SuccessCode, null, null);
                apiresponse.Result = response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return apiresponse;
        }

        public int? GetEngRiskStatus(string EngCode, string ItemId, string ItemCategory, string EngRiskStatus)
        {
            try
            {

                var engRiskStatus = _adatDBContext.EngagementRiskStatuses.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && x.ItemCategory == ItemCategory && x.RiskProcess == EngRiskStatus).Select(x => x.Status).FirstOrDefault();

                return engRiskStatus;


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        //public int? GetEngUCRiskStatusbyControlDetails(string EngCode, string ItemId, string ItemCategory, string RiskId)
        //{
        //    try
        //    {
        //        var EngControlIds = _adatDBContext.EngagementControls
        //            .Where(k => k.EngCode == EngCode && k.RiskId == RiskId)
        //            .Select(k => k.ControlId)
        //            .ToList();

        //        List<int?> controlStatus = new List<int?>();
        //        foreach (var controlid in EngControlIds)
        //        {
        //            if (EngControlIds != null && EngControlIds.Count > 0)
        //            {
        //                var EngControlDetails = _adatDBContext.EngagementControls
        //                    .Where(k => k.EngCode == EngCode && k.RiskId == RiskId && k.ItemCategory == ItemCategory && k.ItemId == ItemId && k.ControlId == controlid)
        //                    .ToList();
        //                EngUCControlDetails engUCControlDetails = new EngUCControlDetails();

        //                foreach (var controlId in EngControlIds)
        //                {
        //                    var EngControlDetail = EngControlDetails
        //                        .Where(k => k.ControlId == controlId)
        //                        .FirstOrDefault();

        //                    if (EngControlDetail != null)
        //                    {
        //                        if (EngControlDetail.Status == Constants.NotApplicable || EngControlDetail.Status == Constants.Assign)
        //                        {
        //                            engUCControlDetails.Status = Constants.Completed;
        //                        }
        //                        else
        //                        {
        //                            engUCControlDetails.Status = Constants.Inprogress;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        engUCControlDetails.Status = Constants.NotStarted;
        //                    }

        //                    controlStatus.Add(engUCControlDetails.Status);
        //                }


        //            }
        //        }

        //        var EngUCRiskStatus = new EngUCControlDetails();

        //        if (controlStatus.Any(x => x.Value != Constants.Completed && x.Value != null && x.Value != Constants.NotStarted))
        //        {
        //            EngUCRiskStatus.Status = Constants.Inprogress;

        //        }
        //        else if (controlStatus.All(x => x.Value == Constants.Completed))
        //        {
        //            EngUCRiskStatus.Status = Constants.Completed;
        //        }
        //        else if (controlStatus.All(x => x.Value == Constants.NotStarted || x.Value == null))
        //        {
        //            EngUCRiskStatus.Status = Constants.NotStarted;
        //        }

        //        return EngUCRiskStatus.Status;



        //    }
        //    catch (Exception ex)
        //    {
        //        _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
        //        throw;
        //    }
        //}

        public int? GetEngUCRiskStatusbyControlDetails(string EngCode, string ItemId, string ItemCategory, string RiskId)
        {
            try
            {
                // Item Id is added in EngagementControls to maintain applicable / not applocable status Itemwise.
                var EngControls = _adatDBContext.EngagementControls.Where(k => k.EngCode == EngCode && k.RiskId == RiskId && k.ItemId == ItemId && k.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();
                bool isControlBranchesAssigned = IsUcBranchesAssignedForRisk(EngCode, RiskId, ItemId, EngControls);

                if (EngControls.All(x => x.Status == Constants.NotStarted || x.Status == null))
                    return Constants.NotStarted;
                else if (EngControls.All(x => x.Status == Constants.Assign || x.Status == Constants.NotApplicable) && EngControls.Any(x => x.Status == Constants.Assign) && isControlBranchesAssigned)
                    return Constants.Completed;
                else
                    return Constants.Inprogress;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        private bool IsUcBranchesAssignedForRisk(string engCode, string riskId, string itemId, List<EngagementControl> controls)
        {
            var branchIdsByRisk = GetBranchesMappedToRisk(riskId, engCode);
            var controlIdsByRisk = controls.Where(x => x.Status == Constants.Assign).Select(ec => ec.ControlId).ToList();
            var branchIdsByControls = GetBranchesMappedToControls(riskId, engCode, controlIdsByRisk);
            bool isAllBranchAssigned = branchIdsByRisk.All(b => branchIdsByControls.Contains(b)) ? true : false;
            return isAllBranchAssigned;
        }
        

        public APIResponseDTO<UCControlsWithIUCResponse> GetEngIUCDetailsByControl(string engCode, string itemId, string itemCategory, string riskId, string controlId)
        {
            var apiresponse = new APIResponseDTO<UCControlsWithIUCResponse>();
            try
            {
                UCControlsWithIUCResponse response = new UCControlsWithIUCResponse();

                var engagementControlDetails = (from engagementControl in _adatDBContext.EngagementControls
                                                join engagementControlDetail in _adatDBContext.EngagementControlDetails
                                                on new { engagementControl.EngCode, engagementControl.RiskId, engagementControl.ControlId }
                                                equals new { engagementControlDetail.EngCode, engagementControlDetail.RiskId, engagementControlDetail.ControlId } into engagementControlDetailGroup
                                                from engagementControlDetail in engagementControlDetailGroup.DefaultIfEmpty() //Some time -After movement controls are not present in the controldetails until entry made by manual
                                                join controlFrequency in _adatDBContext.MasterControlFrequencies
                                                on engagementControlDetail.ControlFrequency equals controlFrequency.Id into controlFrequencyGroup
                                                from controlFrequency in controlFrequencyGroup.DefaultIfEmpty() //If control is not present then ControlFrequency also not present
                                                join masterControl in _adatDBContext.MasterControls
                                                on engagementControl.ControlId equals masterControl.ControlId into masterControlGroup
                                                from masterControl in masterControlGroup.DefaultIfEmpty() // Left join for MasterControls - custom controls (e.g., PPE-C-1-C) may not be in the master table
                                                where engagementControl.EngCode == engCode
                                                      && engagementControl.ItemId == itemId
                                                      && engagementControl.ItemCategory.ToLower() == itemCategory.ToLower()
                                                      && engagementControl.RiskId == riskId
                                                      && engagementControl.ControlId == controlId
                                                select new
                                                {
                                                    engagementControl.ControlId,
                                                    engagementControl.ItemId,
                                                    engagementControl.ItemCategory,
                                                    engagementControl.RiskId,
                                                    ControlDescription = engagementControlDetail != null ? engagementControlDetail.ControlDescription : masterControl.ControlDescription,
                                                    engagementControlDetail.NatureControl,
                                                    engagementControlDetail.ControlOwner,
                                                    engagementControlDetail.Status,
                                                    engagementControlDetail.Itsystem,
                                                    engagementControlDetail.Attachment,
                                                    ControlFrequency = controlFrequency != null ? new MasterControlFrequencyDto { Id = controlFrequency.Id, Name = controlFrequency.Name } : null,
                                                    IsEditable = engagementControlDetail != null && engagementControlDetail.ItemId == itemId && engagementControlDetail.ItemCategory.ToLower() == itemCategory.ToLower()
                                                }).FirstOrDefault();




                if (engagementControlDetails != null)
                {
                    response.UCControlsWithIUCDto = new UCControlsWithIUCDto
                    {
                        EngCode = engCode,
                        ItemId = itemId,
                        ItemCategory = itemCategory,
                        RiskId = riskId,
                        ControlId = engagementControlDetails.ControlId,
                        ControlDescription = engagementControlDetails.ControlDescription,
                        NatureControl = engagementControlDetails.NatureControl,
                        ControlOwner = engagementControlDetails.ControlOwner,
                        Status = engagementControlDetails.Status,
                        ITSystem = engagementControlDetails.Itsystem,
                        Attachment = engagementControlDetails.Attachment,
                        EngControlBranchMapping = new List<EngBranchDto>(),
                        EngIUCDetailDtos = new List<EngIUCDetailDto>(),
                        IsEditable = engagementControlDetails.IsEditable,
                        ControlFrequency = engagementControlDetails.ControlFrequency
                    };

                    // Get Engagement branch details for controls
                    PopulateEngagementBranchDetailsForCtrlMapping(riskId, engCode, controlId, response);

                    // Get Engagement IUC details
                    PopulateEngagementIUCDetails(engCode, itemId, itemCategory, controlId, response);
                }

                apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.SuccessCode, null, null);
                apiresponse.Result = response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.InternalServerErrorCode, null, ex.Message);
            }

            return apiresponse;
        }

        private void PopulateEngagementBranchDetailsForCtrlMapping(string riskId, string engCode, string controlId, UCControlsWithIUCResponse response)
        {
            // Get the EngagementMappingCtrlBranches details 
            var engagementMappingCtrlBranchesIds = _adatDBContext.EngagementMappingCtrlBranches
                .Where(b => b.RiskId == riskId && b.EngCode == engCode && b.CtrlId == controlId)
                .Select(k => k.BranchId).ToList();

            if (engagementMappingCtrlBranchesIds != null && engagementMappingCtrlBranchesIds.Count > 0)
            {
                var branchDetails = _adatDBContext.EngagementBranchDetails
                    .Where(k => engagementMappingCtrlBranchesIds.Contains(k.Id))
                    .Select(k => new EngBranchDto
                    {
                        BranchId = k.Id,
                        BranchLocation = k.BranchLocation
                    }).ToList();

                response.UCControlsWithIUCDto.EngControlBranchMapping.AddRange(branchDetails);
            }
        }

        private void PopulateEngagementIUCDetails(string engCode, string itemId, string itemCategory, string controlId, UCControlsWithIUCResponse response)
        {
            var engIUCs = _adatDBContext.EngagementIucs.Where(k => k.EngCode == engCode && k.CtrlId == controlId).ToList();
            if (engIUCs != null && engIUCs.Count > 0)
            {
                var engIUCDetails = _adatDBContext.EngagementIucDetails.Where(k => k.EngCode == engCode).ToList();
                var masterIUC = _adatDBContext.MasterIucs.ToList();

                foreach (var iuc in engIUCs)
                {
                    var engIUCDetail = engIUCDetails.FirstOrDefault(k => k.Iucid == iuc.Iucid);
                    response.UCControlsWithIUCDto.EngIUCDetailDtos.Add(new EngIUCDetailDto
                    {
                        iucId = iuc.Iucid,
                        iucDescription = engIUCDetail != null ? engIUCDetail.Iucdescription : masterIUC.FirstOrDefault(k => k.IucId == iuc.Iucid)?.IucDescription,
                        iucSource = engIUCDetail?.Iucsource,
                        status = iuc.Status,
                        isEditable = engIUCDetail == null || (engIUCDetail.ItemId == itemId && engIUCDetail.ItemCategory.ToLower() == itemCategory.ToLower())
                    });
                }
            }
        }

        public APIResponseDTO<EngRiskBranchMappingResponse> GetEngRiskBranchMapping(string EngCode, string RiskId)
            {
            var Apiresponse = new APIResponseDTO<EngRiskBranchMappingResponse>();
            try
            {
                EngRiskBranchMappingResponse response = new EngRiskBranchMappingResponse();
                response.EngRiskBranchMappingDtos = new List<EngBranchDto>();
                var EngRiskBranchIds = _adatDBContext.EngagementMappingRiskBranches.Where(x => x.EngCode == EngCode && x.RiskId == RiskId).Select(k => k.BranchId).ToList();
                if (EngRiskBranchIds != null && EngRiskBranchIds.Count > 0)
                {
                    response.EngRiskBranchMappingDtos = _adatDBContext.EngagementBranchDetails.Where(k => k.EngagementCode == EngCode && EngRiskBranchIds.Contains(k.Id)).Select(k => new EngBranchDto
                    {
                        BranchId = k.Id,
                        BranchLocation = k.BranchLocation
                    }).ToList();

                }
                Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                Apiresponse.Result = response;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Apiresponse;
        }

        public APIResponseDTO<MasterITSystemResponse> GetMasterITSystem()
        {
            var Apiresponse = new APIResponseDTO<MasterITSystemResponse>();
            try
            {
                MasterITSystemResponse response = new MasterITSystemResponse();
                response.MasterItSystemDtos = AutoMapping.Mapper.Map<List<MasterItSystemDto>>(_adatDBContext.MasterItsystems.ToList());
                Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                Apiresponse.Result = response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
            return Apiresponse;
        }

        public APIResponseDTO<MasterControlFrequencyResponse> GetMasterControlFrequency()
        {
            var Apiresponse = new APIResponseDTO<MasterControlFrequencyResponse>();
            try
            {
                MasterControlFrequencyResponse response = new MasterControlFrequencyResponse();
                response.MasterControlFrequencyDtos = AutoMapping.Mapper.Map<List<MasterControlFrequencyDto>>(_adatDBContext.MasterControlFrequencies.ToList());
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

        public APIResponseDTO<UCControlsWithIUCResponse> CreateOrUpdateControlDetails(CreateOrUpdateControlAndIUCRequest request)
        { // Item Id is added in EngagementControls to maintain applicable / not applocable status Itemwise.

            var apiresponse = new APIResponseDTO<UCControlsWithIUCResponse>();
            try
            {
                if (request.createOrUpdateControlAndIUCDto != null)
                {
                    if (request.createOrUpdateControlAndIUCDto.controlId == null || request.createOrUpdateControlAndIUCDto.controlId == string.Empty)
                    {
                        CreateCustomFieldDto customFieldDto = new CreateCustomFieldDto
                        {
                            EngCode = request.createOrUpdateControlAndIUCDto.EngCode,
                            ItemId = request.createOrUpdateControlAndIUCDto.ItemId,
                            FieldName = Constants.ControlField,
                            ActionType = Constants.Save,
                            RiskId = request.createOrUpdateControlAndIUCDto.RiskId
                        };
                        CreateCustomFieldReqDto CustomFieldResponse = AddNewCustomFields(customFieldDto);
                        request.createOrUpdateControlAndIUCDto.controlId = CustomFieldResponse.FieldId;
                    }
                    var engControlDetail = _adatDBContext.EngagementControlDetails.FirstOrDefault(a => a.EngCode == request.createOrUpdateControlAndIUCDto.EngCode && a.RiskId == request.createOrUpdateControlAndIUCDto.RiskId
                    && a.ControlId == request.createOrUpdateControlAndIUCDto.controlId);

                    if (engControlDetail == null)
                    {
                        engControlDetail = AutoMapping.Mapper.Map<EngagementControlDetail>(request.createOrUpdateControlAndIUCDto);
                        engControlDetail.CreatedTimeStamp = DateTime.UtcNow;
                        engControlDetail.Origin = FindOrigin(request.createOrUpdateControlAndIUCDto.EngCode, engControlDetail.ControlId);
                        _adatDBContext.EngagementControlDetails.Add(engControlDetail);
                    }
                    else
                    {
                        engControlDetail.ControlDescription = request.createOrUpdateControlAndIUCDto.controlDescription;
                        engControlDetail.ControlOwner = request.createOrUpdateControlAndIUCDto.controlOwner;
                        engControlDetail.NatureControl = request.createOrUpdateControlAndIUCDto.natureControl;
                        engControlDetail.Itsystem = request.createOrUpdateControlAndIUCDto.itSystem;
                        engControlDetail.ControlFrequency = request.createOrUpdateControlAndIUCDto.controlFrequency;
                        engControlDetail.Attachment = request.createOrUpdateControlAndIUCDto.attachment;
                        engControlDetail.LatestModifiedUserId = request.createOrUpdateControlAndIUCDto.createdUserId;
                        engControlDetail.LatestModifiedTimestamp = DateTime.UtcNow;
                        _adatDBContext.EngagementControlDetails.Update(engControlDetail);  
                    }
                    bool isAllIUCCompleted = false;

                    if (request.createOrUpdateControlAndIUCDto.iucDetails != null && request.createOrUpdateControlAndIUCDto.iucDetails.Any())
                        isAllIUCCompleted = request.createOrUpdateControlAndIUCDto.iucDetails.Any(iuc => iuc.status != Constants.NotStarted) && request.createOrUpdateControlAndIUCDto.iucDetails.All(iuc => iuc.status != Constants.NotApplicable);

                    if (request.createOrUpdateControlAndIUCDto.controlOwner != null && request.createOrUpdateControlAndIUCDto.natureControl != null && request.createOrUpdateControlAndIUCDto.itSystem != null && request.createOrUpdateControlAndIUCDto.controlFrequency != null && isAllIUCCompleted)
                        engControlDetail.Status = Constants.Completed;
                    else
                        engControlDetail.Status = Constants.Inprogress;

                    //update control status as inprogress
                    var control = _adatDBContext.EngagementControls.FirstOrDefault(x => x.EngCode == request.createOrUpdateControlAndIUCDto.EngCode && x.ItemId == request.createOrUpdateControlAndIUCDto.ItemId && x.RiskId == request.createOrUpdateControlAndIUCDto.RiskId && x.ControlId == request.createOrUpdateControlAndIUCDto.controlId && x.ItemCategory.ToLower() == request.createOrUpdateControlAndIUCDto.ItemCategory.ToLower());
                    control.Status = Constants.Inprogress;
                    _adatDBContext.EngagementControls.Update(control);
                    _adatDBContext.SaveChanges();

                    if (request.createOrUpdateControlAndIUCDto.iucDetails != null && request.createOrUpdateControlAndIUCDto.iucDetails.Any())
                        UpsertEngagementIUCDetails(request.createOrUpdateControlAndIUCDto.EngCode, request.createOrUpdateControlAndIUCDto.controlId , request.createOrUpdateControlAndIUCDto.ItemId, request.createOrUpdateControlAndIUCDto.ItemCategory, request.createOrUpdateControlAndIUCDto.iucDetails);

                    if (request.createOrUpdateControlAndIUCDto.engagementMappingCtrlBranchDtos != null && request.createOrUpdateControlAndIUCDto.engagementMappingCtrlBranchDtos.Any())
                        UpdateOrRemoveEngagementControlBranchMapping(request.createOrUpdateControlAndIUCDto.EngCode, request.createOrUpdateControlAndIUCDto.RiskId, request.createOrUpdateControlAndIUCDto.controlId, request.createOrUpdateControlAndIUCDto.engagementMappingCtrlBranchDtos);

                    setOverAllStatus(request.createOrUpdateControlAndIUCDto.EngCode, request.createOrUpdateControlAndIUCDto.createdUserId,
                        request.createOrUpdateControlAndIUCDto.ItemId, request.createOrUpdateControlAndIUCDto.ItemCategory, Constants.UC, Constants.UIInProgress);

                    apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.SuccessCode, null, null);

                    apiresponse =  GetEngIUCDetailsByControl(request.createOrUpdateControlAndIUCDto.EngCode, request.createOrUpdateControlAndIUCDto.ItemId, request.createOrUpdateControlAndIUCDto.ItemCategory,
                        request.createOrUpdateControlAndIUCDto.RiskId, request.createOrUpdateControlAndIUCDto.controlId);
                }
                else
                    return this._commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.SuccessCode, null, Constants.EngRisk_Cre_Upd_CtrlDet_Fail);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
            return apiresponse;
        }
        private List<int?> GetBranchesMappedToRisk(string riskId, string engCode)
        {
            return _adatDBContext.EngagementMappingRiskBranches
                .Where(e => e.RiskId == riskId && e.EngCode == engCode)
                .Select(e => e.BranchId)
                .ToList();
        }

        private List<int?> GetBranchesMappedToControls(string riskId, string engCode, List<string> controlIds)
        {
            return _adatDBContext.EngagementMappingCtrlBranches
    .Where(e => e.RiskId == riskId && e.EngCode == engCode && controlIds.Contains(e.CtrlId))
    .Select(e => e.BranchId)
    .ToList();
        }

        private List<EngBranchDto> GetAllBranchesMappedToRisk(string riskId, string engCode)
        {
            List<EngBranchDto> _eMappedBranch = new List<EngBranchDto>();
            try
            {

                _eMappedBranch = (from engMappedBranch in _adatDBContext.EngagementMappingRiskBranches

                                  join engBranchDetails in _adatDBContext.EngagementBranchDetails
                                  on engMappedBranch.BranchId equals engBranchDetails.Id

                                  where engMappedBranch.RiskId == riskId && engMappedBranch.EngCode == engCode
                                  select new EngBranchDto
                                  {
                                      BranchId = engBranchDetails.Id,
                                      BranchLocation = engBranchDetails.BranchLocation
                                  }).ToList();

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
            return _eMappedBranch;
        }

        private List<EngRiskAssertionsDto> GetEngagementMappedAssertion(string riskId, string engCode, string ItemId, string ItemCategory)
        {
            List<EngRiskAssertionsDto> _eRiskAssertions = new List<EngRiskAssertionsDto>();
            try
            {
                _eRiskAssertions = (from engAssertions in _adatDBContext.EngagementAssertionMappings

                                    join masterAssertion in _adatDBContext.MasterAssertions
                                    on engAssertions.AssertionId equals masterAssertion.AssertionId

                                    join masterClassififcation in _adatDBContext.MasterClassifications
                                    on engAssertions.ClassificationId equals masterClassififcation.Id

                                    where engAssertions.EngCode == engCode && engAssertions.ItemId == ItemId && engAssertions.ItemCategory.ToLower() == ItemCategory.ToLower() && engAssertions.RiskId == riskId
                                    select new EngRiskAssertionsDto
                                    {
                                        AssertionId = engAssertions.AssertionId,
                                        AssertionName = masterAssertion.AssertionName,
                                        ClassificationId = engAssertions.ClassificationId,
                                        ClassificationName = masterClassififcation.Classification
                                    }).ToList();

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
            return _eRiskAssertions;
        }

        private void UpsertEngagementIUCDetails(string engCode, string controlID , string itemId, string userId, List<EngIUCDetailDto>? iucDetails)
        {
            var engIUC = _adatDBContext.EngagementIucs.Where(k => k.EngCode == engCode && k.CtrlId == controlID).ToList();
            var engIUCDetails = _adatDBContext.EngagementIucDetails.Where(k => k.EngCode == engCode).ToList();
            List<EngagementIuc> engagementIucs = new List<EngagementIuc>();
            List<EngagementIucDetail> engagementIucDetails = new List<EngagementIucDetail>();

            foreach (var iucDetail in iucDetails)
            {
                var _engIUC = engIUC.FirstOrDefault(x => x.Iucid == iucDetail.iucId);
                if (_engIUC != null)
                    _engIUC.Status = iucDetail.status;
                engagementIucs.Add(_engIUC);

                var engIUCDetail = engIUCDetails.FirstOrDefault(k => k.Iucid == iucDetail.iucId);
                if (engIUCDetail == null)
                {
                    engIUCDetail = AutoMapping.Mapper.Map<EngagementIucDetail>(iucDetail);
                    engIUCDetail.EngCode = engCode;
                    engIUCDetail.ItemId = itemId;
                    engIUCDetail.ItemCategory = Constants.Section;
                    engIUCDetail.CreatedUserId = userId;
                    engIUCDetail.Origin = FindOrigin(engCode, engIUCDetail.Iucid);
                    engagementIucDetails.Add(engIUCDetail);
                }
                else
                {
                    engIUCDetail.Iucdescription = iucDetail.iucDescription;
                    engIUCDetail.Iucsource = iucDetail.iucSource;
                    //engIUCDetail.Status = iucDetail.status;
                    engIUCDetail.LastModifiedUserId = userId;
                    engIUCDetail.LastModifiedTieStamp = DateTime.UtcNow;
                    engagementIucDetails.Add(engIUCDetail);
                }
            }
            _adatDBContext.EngagementIucDetails.AddRange(engagementIucDetails.Where(k => k.Id == 0).ToList());
            _adatDBContext.EngagementIucDetails.UpdateRange(engagementIucDetails.Where(k => k.Id != 0).ToList());
            _adatDBContext.EngagementIucs.UpdateRange(engagementIucs);
            _adatDBContext.SaveChanges();
        }

        private void UpdateOrRemoveEngagementControlBranchMapping(string engCode, string riskId, string? controlId, List<EngBranchDto>? engagementMappingCtrlBranchDtos)
        {
            if (engagementMappingCtrlBranchDtos != null && engagementMappingCtrlBranchDtos.Any())
            {
                var existingMappings = _adatDBContext.EngagementMappingCtrlBranches
                                                 .Where(k => k.EngCode == engCode && k.RiskId == riskId && k.CtrlId == controlId)
                                                 .ToList();

                List<EngagementMappingCtrlBranch> newMappings = new List<EngagementMappingCtrlBranch>();

                foreach (var branchDto in engagementMappingCtrlBranchDtos)
                {
                    if (!existingMappings.Any(e => e.BranchId == branchDto.BranchId))
                    {
                        newMappings.Add(new EngagementMappingCtrlBranch
                        {
                            EngCode = engCode,
                            RiskId = riskId,
                            CtrlId = controlId,
                            BranchId = branchDto.BranchId
                        });
                    }
                }

                if (newMappings.Any())
                {
                    _adatDBContext.EngagementMappingCtrlBranches.AddRange(newMappings);
                    _adatDBContext.SaveChanges();
                }

                var removeMappingBranchIds = engagementMappingCtrlBranchDtos.Where(x => x.IsDelete.HasValue && x.IsDelete.Value)
                                            .Select(v => v.BranchId)
                                            .ToList();

                var removeMappingIds = existingMappings.Where(m => removeMappingBranchIds.Contains(m.BranchId.Value))
                                       .ToList();

                if (removeMappingIds.Any())
                {
                    _adatDBContext.EngagementMappingCtrlBranches.RemoveRange(removeMappingIds);
                    _adatDBContext.SaveChanges();
                }
            }

        }


        public APIResponseDTO<string> CreateEngIUC(CreateEngIUCRequest request)
        {
            var Apiresponse = new APIResponseDTO<string>();
            try
            {
                if (request.CreateIUCDto != null)
                {
                    EngagementIucDetail engagementIucDetail = AutoMapping.Mapper.Map<EngagementIucDetail>(request.CreateIUCDto);
                    engagementIucDetail.CreatedTimeStamp = DateTime.UtcNow;
                    engagementIucDetail.Origin = FindOrigin(request.CreateIUCDto.EngCode, engagementIucDetail.Iucid);
                    _adatDBContext.EngagementIucDetails.Add(engagementIucDetail);
                    _adatDBContext.SaveChanges();
                    Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, Constants.EngRisk_Cre_IUC_Succ);
                }
                else

                    Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, Constants.EngRisk_Cre_IUC_Fail);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, ex.Message);
            }
            return Apiresponse;
        }

        public APIResponseDTO<string> CreateEngIPE(CreateEngIPERequest request)
        {
            var Apiresponse = new APIResponseDTO<string>();
            try
            {
                if (request.CreateIPEDto != null)
                {
                    EngagementApIpedetail engagementIpeDetail = new EngagementApIpedetail();
                    engagementIpeDetail.Ipeid = request.CreateIPEDto.IPEId;
                    engagementIpeDetail.Ipedescription = request.CreateIPEDto.IPEDescription;
                    engagementIpeDetail.EngCode = request.CreateIPEDto.EngCode;
                    engagementIpeDetail.ItemId = request.CreateIPEDto.ItemId;
                    engagementIpeDetail.ItemCategory = request.CreateIPEDto.ItemCategory;
                    engagementIpeDetail.CreatedTimeStamp = DateTime.UtcNow;
                    engagementIpeDetail.Origin = FindOrigin(request.CreateIPEDto.EngCode, request.CreateIPEDto.IPEId);
                    _adatDBContext.EngagementApIpedetails.Add(engagementIpeDetail);
                    _adatDBContext.SaveChanges();
                    Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, Constants.EngRisk_Cre_IPE_Succ, null);

                }
                else
                {
                    //return "Creation failed";
                    Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, Constants.EngRisk_Cre_IPE_Fail, null);

                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, ex.Message);

            }
            return Apiresponse;
        }
        public APIResponseDTO<string> UpdateUCControlsStatus(UpdateUcControlsStatusRequest request)
        {
            var response = new APIResponseDTO<string>();
            try
            {
                if (request.ucControlStatusDto != null && request.ucControlStatusDto.Any())
                {
                    var engControl = _adatDBContext.EngagementControls.Where(a => a.EngCode == request.EngCode && a.RiskId == request.RiskId && a.ItemId == request.ItemId && a.ItemCategory.ToLower() == request.ItemCategory.ToLower()).ToList();
                    List<EngagementControl> engagementControls = new List<EngagementControl>();

                    foreach (var control in request.ucControlStatusDto)
                    {
                        if (control.status != null && control.status != 0)
                        {
                            EngagementControl existingCtrl = engControl.FirstOrDefault(k => k.ControlId == control.controlId);
                            existingCtrl.Status = control.status;
                            existingCtrl.LastModifiedUserId = request.userId;
                            existingCtrl.LastModifiedTimeStamp = DateTime.UtcNow;
                            engagementControls.Add(existingCtrl);
                        }
                    }
                    _adatDBContext.EngagementControls.UpdateRange(engagementControls);
                    _adatDBContext.SaveChanges();
                    bool isControlBranchesAssigned = IsUcBranchesAssignedForRisk(request.EngCode, request.RiskId, request.ItemId, engControl);
                    response.ResponseHeaderMessage = isControlBranchesAssigned ? "" : RiskConstants.Risk_Ctr_All_Assign;
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, Constants.EngRisk_Upd_UC_CtrlStatus_Succ);
                }

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
            return response;

        }

        public APIResponseDTO<string> SubmitUC(SubmitUCrequest request)
        {
            try
            {
                var response = new APIResponseDTO<string>();

                setOverAllStatus(request.Engcode, request.UserId, request.ItemId, request.ItemCategory, request.RiskStatus, request.currentstatus);//current status can be submit /sendback
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.EngRisk_SubmitUC_Succ, null);

                return response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }

        public void MoveToDI(string engCode, string itemId, string itemCategory, string userId)
        {
            try
            {
                var ctrldetails = _adatDBContext.EngagementControlDetails.Where(x => x.EngCode == engCode && x.ItemId == itemId && x.ItemCategory == itemCategory).ToList();
                var ctrlDetailIds = ctrldetails.Select(x => x.ControlId).ToList();
                var existingCrtlIdforDI = _adatDBContext.EngagementDis.Where(x => x.EngCode == engCode && x.ItemId == itemId && x.ItemCategory == itemCategory).ToList();
                var ctrlIds = _adatDBContext.EngagementControls.Where(x => x.EngCode == engCode && x.ItemId == itemId && x.ItemCategory == itemCategory && x.Status == Constants.Assign).Select(x => x.ControlId).ToList();
                var moveToDIs = new List<EngagementDi>();

                foreach (var ctrlDetailId in ctrlDetailIds)
                {
                    if (ctrlIds.Contains(ctrlDetailId))
                    {
                        var ctrlIdForDI = existingCrtlIdforDI.Where(x => x.CtrlId == ctrlDetailId).FirstOrDefault();
                        if (ctrlIdForDI == null)
                        {
                            moveToDIs.Add(new EngagementDi
                            {
                                EngCode = engCode,
                                ItemId = itemId,
                                ItemCategory = itemCategory,
                                CtrlId = ctrlDetailId,
                                CreatedUserId = userId,
                                CreatedTimestamp = DateTime.Now,
                                Status = Constants.NotStarted
                            });
                        }
                    }
                }

                _adatDBContext.EngagementDis.AddRange(moveToDIs);
                _adatDBContext.SaveChanges();

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public void MoveToAPOE(string engCode, string itemId, string itemCategory, string userId)
        {
            try
            {
                var isApaOeNotApplicable = _adatDBContext.EngagementRiskStatuses.FirstOrDefault(c => c.EngCode == engCode && c.ItemId == itemId && c.ItemCategory.ToLower() == itemCategory.ToLower() && c.RiskProcess.ToLower() == Constants.APAOE.ToLower() && c.Status == Constants.NotApplicable);
                if (isApaOeNotApplicable == null)
                {
                    var ctrlDetails = _adatDBContext.EngagementControlDetails.Where(x => x.EngCode == engCode && x.ItemId == itemId && x.ItemCategory == itemCategory).ToList();
                    var ctrlIds = ctrlDetails.Select(x => x.ControlId).ToList();
                    //RECHECK
                    if (ctrlIds != null && ctrlIds.Any())
                    {
                        var existingCrtlIdforAPOE = _adatDBContext.EngagementApOeDetails.Where(x => x.EngCode == engCode && x.ItemId == itemId && x.ItemCategory == itemCategory).ToList();
                        var mappingOEs = _adatDBContext.MasterMappingOets.ToList();
                        var moveToAPOEs = new List<EngagementApOeDetail>();

                        foreach (var ctrlId in ctrlIds)
                        {
                            var ctrlIdForAPOE = existingCrtlIdforAPOE.FirstOrDefault(x => x.ControlId == ctrlId);
                            var controlIdsInCurrentList = moveToAPOEs.Any(x => x.ControlId == ctrlId);
                            if (ctrlIdForAPOE == null && !controlIdsInCurrentList)
                            {
                                string oeId = findOeIdByControl(ctrlId, mappingOEs);
                                if (!string.IsNullOrEmpty(oeId))
                                {
                                    moveToAPOEs.Add(new EngagementApOeDetail
                                    {
                                        EngCode = engCode,
                                        ControlId = ctrlId,
                                        ItemId = itemId,
                                        ItemCategory = itemCategory,
                                        CreatedUserId = userId,
                                        CreatedTimeStamp = DateTime.Now,
                                        Oeid = oeId,
                                        Status = Constants.NotStarted
                                    });
                                }
                            }
                        }
                        _adatDBContext.EngagementApOeDetails.AddRange(moveToAPOEs);
                        _adatDBContext.SaveChanges();
                    }
                }
            }

            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        private string findOeIdByControl(string? ctrlId, List<MasterMappingOet> mappingOEs)
        {
            if (ctrlId.EndsWith(CustomFieldEndName.Control))
                return mappingOEs.First()?.OeId;
            else
                return mappingOEs.FirstOrDefault(x => x.ControlId == ctrlId)?.OeId;
        }

        public void MoveToOE(string engCode, string itemId, string itemCategory, string userId)
        {
            try
            {
                var isOeNotApplicable = _adatDBContext.EngagementRiskStatuses.FirstOrDefault(c => c.EngCode == engCode && c.ItemId == itemId && c.ItemCategory.ToLower() == itemCategory.ToLower() && c.RiskProcess.ToLower() == Constants.OET.ToLower() && c.Status == Constants.NotApplicable);
                if (isOeNotApplicable == null)
                {
                    var ctrldetails = _adatDBContext.EngagementDis.Where(x => x.EngCode == engCode && x.ItemId == itemId && x.ItemCategory == itemCategory && x.DesTestingConc == true && x.ImplTestingConc == true).ToList();
                    var ctrlIds = ctrldetails.Select(x => x.CtrlId).ToList();
                    var existingCrtlIdforOE = _adatDBContext.EngagementOetDetails.Where(x => x.EngCode == engCode && x.ItemId == itemId && x.ItemCategory == itemCategory).ToList();
                    var mappingOEs = _adatDBContext.MasterMappingOets.ToList();
                    var moveToOEs = new List<EngagementOetDetail>();

                    foreach (var ctrlId in ctrlIds)
                    {
                        var ctrlIdForOE = existingCrtlIdforOE.FirstOrDefault(x => x.ControlId == ctrlId);
                        var controlIdsInCurrentList = moveToOEs.Any(x => x.ControlId == ctrlId);

                        if (ctrlIdForOE == null && ! controlIdsInCurrentList)
                        {
                            var oeId = findOeIdByControl(ctrlId, mappingOEs);
                            if (!string.IsNullOrEmpty(oeId))
                            {
                                moveToOEs.Add(new EngagementOetDetail
                                {
                                    EngCode = engCode,
                                    ControlId = ctrlId,
                                    ItemId = itemId,
                                    ItemCategory = itemCategory,
                                    CreatedUserId = userId,
                                    CreatedTimestamp = DateTime.UtcNow,
                                    OeId = oeId,
                                    Status = Constants.NotStarted
                                });
                            }
                        }
                    }
                    _adatDBContext.EngagementOetDetails.AddRange(moveToOEs);
                    _adatDBContext.SaveChanges();
                }


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public void MoveToST(string engCode, string itemId, string itemCategory, string userId)
        {
            try
            {
                var isStNotApplicable = _adatDBContext.EngagementRiskStatuses.FirstOrDefault(c => c.EngCode == engCode && c.ItemId == itemId && c.ItemCategory.ToLower() == itemCategory.ToLower() && c.RiskProcess.ToLower() == Constants.STA.ToLower() && c.Status == Constants.NotApplicable);
                if (isStNotApplicable == null)
                {
                    var riskdetails = _adatDBContext.EngagementApStDetails.Where(x => x.EngCode == engCode && x.ItemId == itemId && x.ItemCategory == itemCategory).ToList();
                    var existingSts = _adatDBContext.EngagementStdetails.Where(x => x.EngCode == engCode && x.ItemId == itemId && x.ItemCategory == itemCategory).ToList();
                    var moveToSTs = new List<EngagementStdetail>();

                    foreach (var risk in riskdetails)
                    {
                        var st = existingSts.FirstOrDefault(x => x.RiskId == risk.RiskId);
                        var stsInCurrentList = moveToSTs.Any(x => x.RiskId == risk.RiskId);

                        if (st == null && !stsInCurrentList)
                        {
                            moveToSTs.Add(new EngagementStdetail
                            {
                                EngCode = engCode,
                                RiskId = risk.RiskId,
                                ItemId = risk.ItemId,
                                ItemCategory = risk.ItemCategory,
                                Stid = risk.Stid,
                                Status = Constants.NotStarted,
                                CreatedUserId = userId,
                                CreatedTimeStamp = DateTime.UtcNow,
                                Stdescription = risk.Stdescription
                                //created user id will be filled 1st time when OE conclusion is filled.
                            });
                        } 
                    }

                    _adatDBContext.EngagementStdetails.AddRange(moveToSTs);
                    _adatDBContext.SaveChanges();
                }

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public void MoveToAPST(string engCode, string itemId, string itemCategory, string userId)
        {
            try
            {
                var isApaStNotApplicable = _adatDBContext.EngagementRiskStatuses.FirstOrDefault(c => c.EngCode == engCode && c.ItemId == itemId && c.ItemCategory.ToLower() == itemCategory.ToLower() && c.RiskProcess.ToLower() == Constants.APAST.ToLower() && c.Status == Constants.NotApplicable);
                if (isApaStNotApplicable == null)
                {
                    var riskIds = _adatDBContext.EngagementRisks.Where(x => x.EngCode == engCode && x.ItemId == itemId && x.ItemCategory == itemCategory && x.Rommflag.HasValue && x.Rommflag.Value).Select(x => x.RiskId).ToList();
                    var existingST = _adatDBContext.EngagementApSts.Where(x => x.EngCode == engCode && x.ItemId == itemId && x.ItemCategory == itemCategory && riskIds.Contains(x.RiskId)).ToList();
                    var existingIPE = _adatDBContext.EngagementApIpes.Where(k => k.EngCode == engCode);
                    var mappingSTs = _adatDBContext.MasterMappingSts.ToList();
                    var mappingIPEs = _adatDBContext.MasterMappingIpes.ToList();
                    var masterSts = _adatDBContext.MasterSts.ToList();
                    var moveToAPSTs = new List<EngagementApSt>();
                    var moveToAPIPEs = new List<EngagementApIpe>();

                    foreach (var riskId in riskIds)
                    {
                        var existingApSTByRiskId = existingST.Where(x => x.RiskId == riskId);
                        var mappingStByRiskId = mappingSTs.Where(k => k.RiskId == riskId);
                        foreach (var st in mappingStByRiskId)
                        {
                            if (!existingApSTByRiskId.Any(k => k.Stid == st.Stid))
                            {
                                moveToAPSTs.Add(new EngagementApSt
                                {
                                    EngCode = engCode,
                                    RiskId = riskId,
                                    ItemId = itemId,
                                    ItemCategory = itemCategory,
                                    CreatedUserId = userId,
                                    CreatedTimestamp = DateTime.UtcNow,
                                    Stid = st.Stid,
                                    Status = Constants.NotStarted
                                });
                            }
                            var mappingIpeBySTId = mappingIPEs.Where(k => k.Stid == st.Stid);
                            var ExistingApIpeByStId = existingIPE.Where(x => x.Stid == st.Stid);

                            foreach (var ipe in mappingIpeBySTId)
                            {
                                if (!ExistingApIpeByStId.Any(k => k.Ipeid == ipe.Ipeid))
                                {
                                    moveToAPIPEs.Add(new EngagementApIpe
                                    {
                                        EngCode = engCode,
                                        CreatedUserId = userId,
                                        CreatedTimeStamp = DateTime.Now,
                                        Stid = st.Stid,
                                        Ipeid = ipe.Ipeid,
                                        Status = Constants.NotStarted
                                    });
                                }
                            }
                        }
                    }

                    _adatDBContext.EngagementApSts.AddRange(moveToAPSTs);
                    _adatDBContext.EngagementApIpes.AddRange(moveToAPIPEs);
                    _adatDBContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }




        public APIResponseDTO<EngDiGetResponse> GetCtrlForDI(string EngCode, string ItemId, string ItemCategory, string RiskProcess, string UserId)
        {
            var Apiresponse = new APIResponseDTO<EngDiGetResponse>();
            try
            {
                EngDiGetResponse response = new EngDiGetResponse
                {
                    EngCode = EngCode,
                    ItemId = ItemId,
                    ItemCategory = ItemCategory,
                    ControlDetails = new List<EngUCControlDetail>(),
                    CtrlDIStatus = Constants.NotStarted,
                    Overallstatus = GetEngRiskStatus(EngCode, ItemId, ItemCategory, RiskProcess),
                    CanEnableSubmit = true
                };
                var EngagementRiskStatuses = _adatDBContext.EngagementRiskStatuses.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && x.ItemCategory.ToLower() == ItemCategory.ToLower() && x.RiskProcess.ToLower() == RiskProcess.ToLower()).FirstOrDefault();
                if (EngagementRiskStatuses != null)
                {
                    if (EngagementRiskStatuses.Status == Constants.IP || EngagementRiskStatuses.Status == Constants.IPAR)
                    {
                        response.TotalStatus = Constants.IP;
                    }
                    else
                    {
                        response.TotalStatus = EngagementRiskStatuses.Status;
                    }
                }

                RiskPermissionDto riskPermissionDto = CheckEngRolewithStatus(EngCode, ItemId, ItemCategory, UserId, RiskProcess);
                response.canView = riskPermissionDto.canView;
                response.canEdit = riskPermissionDto.canEdit;
                response.canEditReview = riskPermissionDto.canEditReview;
                response.roleId = riskPermissionDto.role;
                response.IsLastReviewer = riskPermissionDto.isLastReviewer;

                //get engagement control details with risk  
                response.ControlDetails = GetEngagementUCControlDetails(EngCode, ItemId, ItemCategory);

                if (response.ControlDetails.Any(x => x.DIStatus != Constants.Completed))
                {
                    response.CanEnableSubmit = false;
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
        public APIResponseDTO<EngDIbyCtrlDTO> GetDIDetailsbyCtrl(string Engcode, string ItemId, string ItemCategory, string CtrlId, string RiskId)
        {
            var Apiresponse = new APIResponseDTO<EngDIbyCtrlDTO>();
            try
            {
                var DIdetails = _adatDBContext.EngagementDis.Where(x => x.EngCode == Engcode && x.CtrlId == CtrlId).FirstOrDefault();
                var response = new EngDIbyCtrlDTO();
                if (DIdetails != null)
                {
                    response = AutoMapping.Mapper.Map<EngDIbyCtrlDTO>(DIdetails);
                    response.isOetAvailable = checkOetAvailable(Engcode, ItemId, ItemCategory, CtrlId);
                    response.IsEditable = DIdetails.RiskId == RiskId && DIdetails.ItemId == ItemId && DIdetails.ItemCategory.ToLower() == ItemCategory.ToLower();
                }
                else
                {
                    response.IsEditable = true;
                }

                var AssertionMapping = _adatDBContext.EngagementAssertionMappings.Where(k => k.RiskId == RiskId && k.EngCode == Engcode && k.ItemCategory.ToLower() == ItemCategory.ToLower() && k.ItemId == ItemId).ToList();
                var RiskBranchIds = _adatDBContext.EngagementMappingRiskBranches.Where(x => x.EngCode == Engcode && x.RiskId == x.RiskId).Select(k => k.BranchId).ToList();
                var EngagementBranchDetails = _adatDBContext.EngagementBranchDetails.Where(k => k.EngagementCode == Engcode);
                var MasterAssertions = _adatDBContext.MasterAssertions.ToList();
                var MasterClassifications = _adatDBContext.MasterClassifications.ToList();
                var riskDetails = _adatDBContext.EngagementRiskDetails.FirstOrDefault(k => k.EngCode == Engcode && k.RiskId == RiskId);

                if (riskDetails != null)
                {
                    response.RiskDetail = new EngUCRiskDetail
                    {
                        RiskId = riskDetails.RiskId,
                        RiskDescription = riskDetails.RiskDescription,
                        IsRiskFraud = riskDetails.IsRiskFraud,
                        IsEditable = DIdetails.RiskId == RiskId && DIdetails.ItemId == ItemId && DIdetails.ItemCategory.ToLower() == ItemCategory.ToLower(),
                        FsLevelAssignedSectionDtos = _adatDBContext.EngagementRisks.Where(x => x.EngCode == Engcode && x.RiskId == RiskId).Select(i => new FsLevelAssignedSectionDto
                        {
                            ItemId = i.ItemId,
                            ItemName = i.ItemName
                        }).ToList(),
                        EngRiskAssertionsDtos = AssertionMapping.Select(a => new EngRiskAssertionsDto
                        {
                            Id = a.Id,
                            ClassificationId = a.ClassificationId,
                            ClassificationName = MasterClassifications.Where(k => k.Id == a.ClassificationId).FirstOrDefault()?.Classification,
                            AssertionId = a.AssertionId,
                            AssertionName = MasterAssertions.Where(ma => ma.AssertionId == a.AssertionId).FirstOrDefault()?.AssertionName
                        }).ToList(),
                        EngagementBranchDetailDtos = EngagementBranchDetails.Where(a => RiskBranchIds.Contains(a.Id)).Select(b => new EngBranchDto
                        {
                            BranchId = b.Id,
                            BranchLocation = b.BranchLocation
                        }).ToList(),
                    };
                }
                response.IsWorkPaperExists = _adatDBContext.EngagementWorkPaperAttachments.Any(x => x.EngCode == Engcode && x.ControlId == CtrlId
                   && x.RiskProcess.ToLower() == Constants.DI.ToLower());

                Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                Apiresponse.Result = response;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
            return Apiresponse;
        }

        public APIResponseDTO<string> SubmitDI(string EngCode, string ItemId, string ItemCategory, string UserId, int Status)
        {
            var Apiresponse = new APIResponseDTO<string>();
            try
            {
                setOverAllStatus(EngCode, UserId, ItemId, ItemCategory, Constants.DI, Status);

                Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, Constants.EngRisk_SubmitDI_Succ, null);

            }
            catch (Exception Ex)
            {
                _aPIErrorHelper.CreateErrorLogs(Ex.Message, Ex.StackTrace);

                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, Ex.Message);

            }
            return Apiresponse;
        }


        public APIResponseDTO<EngDIDTO> CreateOrUpdateEngDI(CreateOrUpdateEngDIRequest engDIdto)
        {
            var Apiresponse = new APIResponseDTO<EngDIDTO>();
            EngDIDTO DIDetails = new EngDIDTO();
            try
            {
                var existingEngDI = _adatDBContext.EngagementDis
        .FirstOrDefault(e => e.EngCode == engDIdto.EngCode && e.CtrlId == engDIdto.CtrlId);
                if (engDIdto.DIImplementationProcedure != null && engDIdto.DesTestingConc != null && engDIdto.ImplTestingConc != null && engDIdto.RiskAssociateWithControl != null)
                {
                    engDIdto.Status = Constants.Completed;
                }
                else
                {
                    engDIdto.Status = Constants.Inprogress;
                }

                if (existingEngDI != null)
                {
                     existingEngDI.LastModifiedTimestamp = DateTime.UtcNow;
                    _adatDBContext.EngagementDis.Update(AutoMapping.Mapper.Map(engDIdto, existingEngDI)).Property(p => p.Id).IsModified = false;
                    _adatDBContext.SaveChanges();
                    setOverAllStatus(engDIdto.EngCode, engDIdto.CreatedUserId, engDIdto.ItemId, engDIdto.ItemCategory, Constants.DI, Constants.UIInProgress);
                    if (engDIdto.isOetAvailable && ((engDIdto.ImplTestingConc.HasValue && !engDIdto.ImplTestingConc.Value) || (engDIdto.DesTestingConc.HasValue && !engDIdto.DesTestingConc.Value)))
                    {
                        var oetDetail = _adatDBContext.EngagementOetDetails.FirstOrDefault(c => c.EngCode == engDIdto.EngCode && c.ItemId == engDIdto.ItemId && c.ItemCategory.ToLower() == engDIdto.ItemCategory.ToLower() && c.ControlId == engDIdto.CtrlId);
                        if (oetDetail != null)
                        {
                            _adatDBContext.EngagementOetDetails.Remove(oetDetail);
                            _adatDBContext.SaveChanges();
                        }
                    }
                    var updatedEngDI = AutoMapping.Mapper.Map<EngDIDTO>(existingEngDI);
                    Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, (engDIdto.Status == Constants.Inprogress ? Constants.EngRisk_Cre_Upd_EngDI_InProg_Success : Constants.EngRisk_Cre_Upd_EngDI_Complete_Success), null);
                    Apiresponse.ResponseMessage = Apiresponse.ResponseMessage.Replace("{ControlId}", engDIdto.CtrlId);
                    Apiresponse.Result = updatedEngDI;
                }
                else
                {
                    Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, Constants.EngRisk_Cre_Upd_EngDI_Fail, null);
                    Apiresponse.Result = DIDetails;
                }
            }
            catch (Exception Ex)
            {
                _aPIErrorHelper.CreateErrorLogs(Ex.Message, Ex.StackTrace);
                Apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.InternalServerErrorCode, null, Ex.Message);

            }
            return Apiresponse;
        }

        public UPAndUCExcelResponseDto GetEngUPUCExcel(string EngCode, string ItemId, string ItemCategory)
        {

            UPAndUCExcelResponseDto response = new UPAndUCExcelResponseDto
            {
                uPAndUCProcessDetailsDto = new List<UPAndUCProcessDetailsDto>()
            };

            try
            {
                var EngagementRisksByProcess = _adatDBContext.EngagementRisks.Where(p => p.EngCode == EngCode && p.ItemId == ItemId && p.ItemCategory.ToLower() == ItemCategory.ToLower()
                && p.ProcessId != null).GroupBy(k => k.ProcessId).ToList();

                var RiskIds = EngagementRisksByProcess.SelectMany(k => k.Select(r => r.RiskId));

                var RiskDetails = _adatDBContext.EngagementRiskDetails.Where(d => d.EngCode == EngCode && d.ItemCategory.ToLower() == ItemCategory.ToLower() && RiskIds.Contains(d.RiskId)).ToList();

                if (EngagementRisksByProcess != null && EngagementRisksByProcess.Count > 0 && RiskDetails != null && RiskDetails.Count > 0)
                {
                    var FSLevelAssignedToSections = _adatDBContext.EngagementRisks.Where(k => k.EngCode == EngCode && k.ItemCategory.ToLower() == ItemCategory.ToLower() && RiskIds.Contains(k.RiskId)).ToList();
                    var EngControls = _adatDBContext.EngagementControls.Where(k => k.EngCode == EngCode && k.ItemId == ItemId && k.ItemCategory.ToLower() == ItemCategory.ToLower() && RiskIds.Contains(k.RiskId)).ToList();
                    var EngControlDetails = _adatDBContext.EngagementControlDetails.Where(k => k.EngCode == EngCode && RiskIds.Contains(k.RiskId)).ToList();
                    var MasterControls = _adatDBContext.MasterControls.ToList();
                    var EngIUCs = _adatDBContext.EngagementIucs.Where(k => k.EngCode == EngCode).ToList();
                    var EngIUCDetails = _adatDBContext.EngagementIucDetails.Where(k => k.EngCode == EngCode).ToList();
                    var MasterIUCs = _adatDBContext.MasterIucs.ToList();
                    var EngAssertionMapping = _adatDBContext.EngagementAssertionMappings.Where(am => RiskIds.Contains(am.RiskId ?? "") && am.EngCode == EngCode && am.ItemCategory.ToLower() == ItemCategory.ToLower() && am.ItemId == ItemId).ToList();
                    var MasterAssertions = _adatDBContext.MasterAssertions.ToList();
                    var MasterClassifications = _adatDBContext.MasterClassifications.ToList();
                    var EngagementMappingRiskBranches = _adatDBContext.EngagementMappingRiskBranches.Where(x => x.EngCode == EngCode && RiskIds.Contains(x.RiskId)).ToList();
                    var EngagementBranchDetails = _adatDBContext.EngagementBranchDetails.Where(k => k.EngagementCode == EngCode);
                    var MasterITSystems = _adatDBContext.MasterItsystems.ToList();
                    var MasterControlFrequencies = _adatDBContext.MasterControlFrequencies.ToList();
                    var EngUabUp = _adatDBContext.EngagementUabUps.Where(k => k.EngCode == EngCode && k.ItemId == ItemId && k.ItemCategory.ToLower() == ItemCategory.ToLower())
                        .GroupBy(k => new { k.ProcessId, k.ProcessName })
                        .Select(group => new
                        {
                            ProcessId = group.Key.ProcessId,
                            ProcessName = group.Key.ProcessName,
                            Response = group.First().Response,
                            EngQuestionDto = group.Select(q => new UCQuestionDto { QuestionId = q.QuestionId, QuestionName = q.QuestionName }).ToList()
                        });


                    foreach (var item in EngagementRisksByProcess)
                    {

                        List<UCRiskDetailsDto> UCRiskDetailsDtos = new List<UCRiskDetailsDto>();
                        foreach (var Risk in item.Select(k => k))
                        {
                            var RiskDetail = RiskDetails.Where(k => k.RiskId == Risk.RiskId).FirstOrDefault();

                            var RiskBranchIds = EngagementMappingRiskBranches.Where(e => e.RiskId == Risk.RiskId).Select(e => e.BranchId).ToList();
                            UCRiskDetailsDto UCRiskDetailsDto = new UCRiskDetailsDto
                            {
                                RiskId = Risk.RiskId,
                                RiskDescription = Risk.RiskDescription,
                                Justification = RiskDetail != null ? RiskDetail.Justification : "",
                                IsRiskFraud = RiskDetail != null ? RiskDetail.IsRiskFraud : null,
                                RommFlag = RiskDetail != null ? Risk.Rommflag : null,
                                FsLevelAssignedSectionDtos = FSLevelAssignedToSections.Where(k => k.RiskId == Risk.RiskId).Select(k =>
                                new FsLevelAssignedSectionDto { ItemId = k.ItemId, ItemName = k.ItemName }).ToList(),
                                EngRiskAssertionsDtos = EngAssertionMapping.Where(a => a.RiskId == Risk.RiskId).Select(a => new EngRiskAssertionsDto
                                {
                                    AssertionId = a.AssertionId,
                                    AssertionName = MasterAssertions.Where(ma => ma.AssertionId == a.AssertionId).FirstOrDefault()?.AssertionName,
                                    ClassificationName = MasterClassifications.Where(k => k.Id == a.ClassificationId).FirstOrDefault()?.Classification,
                                }).ToList(),
                                EngagementBranches = EngagementBranchDetails.Where(a => RiskBranchIds.Contains(a.Id)).Select(b => new EngBranchDto
                                {
                                    BranchId = b.Id,
                                    BranchLocation = b.BranchLocation
                                }).ToList(),
                            };

                            //Controls
                            UCRiskDetailsDto.ControlDetailsDtos = new List<ControlDetailsDto>();
                            var EngControlsByRisk = EngControls.Where(k => k.RiskId == Risk.RiskId).ToList();
                            if (EngControlsByRisk != null && EngControlsByRisk.Count > 0)
                            {
                                foreach (var control in EngControlsByRisk)
                                {
                                    var EngControlDetail = EngControlDetails.Where(k => k.RiskId == Risk.RiskId && k.ControlId == control.ControlId).FirstOrDefault();
                                    ControlDetailsDto controlDetails = new ControlDetailsDto
                                    {
                                        ControlId = control.ControlId,
                                        ControlDescription = EngControlDetail != null ? EngControlDetail.ControlDescription : MasterControls.Where(k => k.ControlId == control.ControlId).FirstOrDefault()?.ControlDescription,
                                        NatureControl = EngControlDetail?.NatureControl,
                                        ITSystem = EngControlDetail?.Itsystem,
                                        ITSystemName = EngControlDetail == null ? "" : MasterITSystems.FirstOrDefault(k => k.Id == EngControlDetail?.Itsystem)?.Itsystem,
                                        ControlFrequency = EngControlDetail?.ControlFrequency,
                                        ControlFrequencyName = EngControlDetail == null ? "" : MasterControlFrequencies.FirstOrDefault(k => k.Id == EngControlDetail?.ControlFrequency)?.Name,
                                        ControlOwner = EngControlDetail?.ControlOwner,
                                        IUCDetails = new List<IUCDetails>()
                                    };

                                    //IUC
                                    var EngIUCByControls = EngIUCs.Where(k => k.CtrlId == control.ControlId).ToList();
                                    if (EngIUCByControls != null && EngIUCByControls.Count > 0)
                                    {
                                        foreach (var iuc in EngIUCByControls)
                                        {
                                            var EngIUCDetail = EngIUCDetails.Where(k => k.Iucid == iuc.Iucid).FirstOrDefault();
                                            controlDetails.IUCDetails.Add(new IUCDetails
                                            {
                                                IUCId = iuc.Iucid,
                                                IUCDescription = EngIUCDetail != null ? EngIUCDetail.Iucdescription : MasterIUCs.Where(k => k.IucId == iuc.Iucid).FirstOrDefault()?.IucDescription,
                                                IUCSource = EngIUCDetail?.Iucsource
                                            });
                                        }
                                    }
                                    UCRiskDetailsDto.ControlDetailsDtos.Add(controlDetails);
                                }
                            }

                            UCRiskDetailsDtos.Add(UCRiskDetailsDto);

                        }
                        if (UCRiskDetailsDtos.Any())
                        {
                            var EngUabUpByProcess = EngUabUp.FirstOrDefault(k => k.ProcessId == item.Key);
                            response.uPAndUCProcessDetailsDto.Add(new UPAndUCProcessDetailsDto
                            {
                                ProcessId = item.Key,
                                ProcessName = EngUabUpByProcess?.ProcessName,
                                Response=EngUabUpByProcess?.Response,
                                EngQuestionDto = EngUabUpByProcess?.EngQuestionDto,
                                UCRiskDetailsDto = UCRiskDetailsDtos
                            });
                        }

                    }

                }
                return response;
            }

            catch (Exception Ex)
            {
                throw Ex;
            }

        }

        public APIResponseDTO<string> UpdateSTStatus(UpdateStStatusRequest request)
        {
            try
            {
                var response = new APIResponseDTO<string>();

                if (request.stStatusDto != null && request.stStatusDto.Any())
                {
                    var engST = _adatDBContext.EngagementApSts.Where(a => a.EngCode == request.EngCode && a.RiskId == request.RiskId && a.ItemId == request.ItemId && a.ItemCategory.ToLower() == request.ItemCategory.ToLower()).ToList();
                    List<EngagementApSt> engagementSTs = new List<EngagementApSt>();

                    foreach (var st in request.stStatusDto)
                    {
                        if (st.status != null && st.status != 0)
                        {
                            EngagementApSt existingCtrl = engST.FirstOrDefault(k => k.Stid == st.stId);
                            existingCtrl.Status = st.status;
                            existingCtrl.LastModifiedUserId = request.userId;
                            existingCtrl.LastModifiedTimeStamp = DateTime.UtcNow;
                            engagementSTs.Add(existingCtrl);
                        }
                    }
                    _adatDBContext.EngagementApSts.UpdateRange(engagementSTs);
                    _adatDBContext.SaveChanges();
                    return _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, Constants.EngRisk_Upd_APST_Success);
                }
                else
                    return _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.BadRequestCode, null, StConstants.EngRisk_ST_Not_Found);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }

        }


        public string FindOrigin(string EngCode, string FieldId)
        {
            if (FieldId.EndsWith("-C"))
            {
                return FindOriginByEngCode(EngCode);
            }
            else
            {
                return Constants.ADAT;
            }
        }
        private List<EngReviewCommentResponseDto> GetReviewCommentResponse(List<EngagementReviewCommentResponse> EngReviewCommentResponses, int ReviewReqId)
        {
            List<EngReviewCommentResponseDto> engReviewCommentResponsesDto = AutoMapping.Mapper.Map<List<EngReviewCommentResponseDto>>(EngReviewCommentResponses.Where(x => x.ReviewReqId == ReviewReqId).ToList());
            foreach (var commentResponse in engReviewCommentResponsesDto)
            {
                commentResponse.UserName = GetUserNameByMailId(commentResponse.UserId);
            }
            return engReviewCommentResponsesDto;
        }

        public APIResponseDTO<EngReviewCommentsForControlResponseDto> GetEngReviewComments(EngReviewCommentDto RequestDto)
        {
            var apiresponse = new APIResponseDTO<EngReviewCommentsForControlResponseDto>();
            try
            {
                EngReviewCommentsForControlResponseDto response = new EngReviewCommentsForControlResponseDto();
                if (RequestDto.ItemCategory == Constants.CHECKLIST)
                {
                    // RiskPermissionDto riskPermissionDto = CheckEngRolewithStatus(RequestDto.Engcode, RequestDto.ItemId, RequestDto.ItemCategory, RequestDto.UserId, RequestDto.RiskStepCategeory);
                    response.canView = true;
                    response.canEdit = true;
                    //response.role = riskPermissionDto.role;
                    response.canEditReview = true;
                }
                else
                {
                    RiskPermissionDto riskPermissionDto = CheckEngRolewithStatus(RequestDto.Engcode, RequestDto.ItemId, RequestDto.ItemCategory, RequestDto.UserId, RequestDto.RiskStepCategeory);
                    response.canView = riskPermissionDto.canView;
                    response.canEdit = riskPermissionDto.canEdit;
                    response.role = riskPermissionDto.role;
                    response.canEditReview = riskPermissionDto.canEditReview;

                }
                List<EngagementAfSectionAllocation> sectionAllocation = new List<EngagementAfSectionAllocation>();

                // Check if ItemCategory is ITPR and ItemId is 1800000
                if (RequestDto.ItemCategory == Constants.ITPR)
                    sectionAllocation = GetEngAFSectionAllocationDtls(RequestDto.Engcode, Constants.ITPRItemId); // Assuming you only change the ItemId
                else
                    sectionAllocation = GetEngAFSectionAllocationDtls(RequestDto.Engcode, RequestDto.ItemId);


                switch (RequestDto.RiskStepCategeory.ToUpper())
                {
                    case Constants.UC:
                        response.MainModuleKey = ReviewCommentsModuleKey.Controls;
                        response.MainModuleName = ReviewCommentsModuleKey.ControlsModuleName;
                        response.SubModuleKey = ReviewCommentsModuleKey.IUC;
                        response.SubModuleName = ReviewCommentsModuleKey.IUCModuleName;
                        response.EngReviewCommentMainModuleDtos = GetEngReviewCommentsForControl(RequestDto.Engcode, RequestDto.ItemId, RequestDto.ItemCategory, sectionAllocation);
                        break;

                    case Constants.UAB:
                        response.MainModuleKey = ReviewCommentsModuleKey.AB;
                        response.MainModuleName = ReviewCommentsModuleKey.ABModuleName;
                        response.SubModuleKey = ReviewCommentsModuleKey.RiskAB;
                        response.SubModuleName = ReviewCommentsModuleKey.RiskName;
                        response.EngReviewCommentMainModuleDtos = GetEngReviewCommentsForUab(RequestDto.Engcode, RequestDto.ItemId, RequestDto.ItemCategory, sectionAllocation);
                        break;

                    case Constants.UP:
                        response.MainModuleKey = Constants.Process;
                        response.MainModuleName = ReviewCommentsModuleKey.ProcessModuleName;
                        response.SubModuleKey = ReviewCommentsModuleKey.RiskProcess;
                        response.SubModuleName = ReviewCommentsModuleKey.RiskName;
                        response.EngReviewCommentMainModuleDtos = GetEngReviewCommentsForUp(RequestDto.Engcode, RequestDto.ItemId, RequestDto.ItemCategory, sectionAllocation);
                        break;

                    case Constants.DI:
                        response.MainModuleKey = ReviewCommentsModuleKey.DI;
                        response.MainModuleName = ReviewCommentsModuleKey.ControlsModuleName;
                        response.EngReviewCommentMainModuleDtos = GetEngReviewCommentsForDI(RequestDto.Engcode, RequestDto.ItemId, RequestDto.ItemCategory, sectionAllocation);
                        break;

                    case Constants.APAOE:
                        response.MainModuleKey = ReviewCommentsModuleKey.APAOE;
                        response.MainModuleName = ReviewCommentsModuleKey.ControlsModuleName;
                        response.EngReviewCommentMainModuleDtos = GetEngReviewCommentsForAPAOE(RequestDto.Engcode, RequestDto.ItemId, RequestDto.ItemCategory, sectionAllocation);
                        break;

                    case Constants.APAST:
                        response.MainModuleKey = ReviewCommentsModuleKey.APAST;
                        response.MainModuleName = ReviewCommentsModuleKey.STPModuleName;
                        response.SubModuleKey = ReviewCommentsModuleKey.IPE;
                        response.SubModuleName = ReviewCommentsModuleKey.IPESubModuleName;
                        response.EngReviewCommentMainModuleDtos = GetEngReviewCommentsForAPAST(RequestDto.Engcode, RequestDto.ItemId, RequestDto.ItemCategory, sectionAllocation);
                        break;

                    case Constants.OET:
                        response.MainModuleKey = ReviewCommentsModuleKey.OE;
                        response.MainModuleName = ReviewCommentsModuleKey.ControlsModuleName;
                        response.EngReviewCommentMainModuleDtos = GetEngReviewCommentsForOET(RequestDto.Engcode, RequestDto.ItemId, RequestDto.ItemCategory, sectionAllocation);
                        break;

                    case Constants.STA:
                        response.MainModuleKey = ReviewCommentsModuleKey.ST;
                        response.MainModuleName = ReviewCommentsModuleKey.STPModuleName;
                        response.EngReviewCommentMainModuleDtos = GetEngReviewCommentsForST(RequestDto.Engcode, RequestDto.ItemId, RequestDto.ItemCategory, sectionAllocation);
                        break;

                    case Constants.UAU:
                        response.MainModuleKey = Constants.ITPRUAUAField;
                        response.EngReviewCommentMainModuleDtos = GetEngReviewCommentsForUAU(RequestDto.Engcode, sectionAllocation);
                        break;

                    case Constants.IKFA:
                        response.MainModuleKey = Constants.ITPRIKFAField;
                        response.EngReviewCommentMainModuleDtos = GetEngReviewCommentsForIKFA(RequestDto.Engcode, sectionAllocation);
                        break;

                    case Constants.RAIT:
                        response.MainModuleKey = Constants.ITPRRAITField;
                        response.EngReviewCommentMainModuleDtos = GetEngReviewCommentsForRAIT(RequestDto.Engcode, sectionAllocation);
                        break;

                    case Constants.CHECKLIST:
                        response.MainModuleKey = Constants.CHECKLIST;
                        response.EngReviewCommentMainModuleDtos = GetEngReviewCommentsForChecklist(RequestDto.Engcode, RequestDto.ChecklistId, RequestDto.ItemId, RequestDto.ItemCategory, sectionAllocation);
                        break;

                    default:
                        break;

                }

                //response.EngReviewCommentMainModuleDtos = response.EngReviewCommentMainModuleDtos
                //    .Where(m => m != null).GroupBy(m => m.MainModuleId).Select(g => g.First()).ToList();

                if (response.EngReviewCommentMainModuleDtos != null && response.EngReviewCommentMainModuleDtos.Any())
                {
                    response.EngReviewCommentSubModuleDtos = response.EngReviewCommentMainModuleDtos
                                                            .SelectMany(k => k.EngReviewCommentSubModuleDtos)
                                                            .ToList();
                }
                else
                {
                    response.EngReviewCommentMainModuleDtos = new List<EngReviewCommentMainModule>();
                    response.EngReviewCommentSubModuleDtos = new List<EngReviewCommentSubModuleDto>();
                }

                apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.SuccessCode, null, null);
                apiresponse.Result = response;


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.InternalServerErrorCode, null, ex.Message);

            }
            return apiresponse;
        }



        private List<EngReviewCommentMainModule> GetEngReviewCommentsForChecklist(String Engcode, string Checklist_Id, string ItemId, string ItemCategory, List<EngagementAfSectionAllocation> sectionAllocation)
        {
            List<EngReviewCommentMainModule> engReviewCommentMainModuleDtos = new List<EngReviewCommentMainModule>();

            var engagementDetails = _adatDBContext.EngagementDetails.FirstOrDefault(x => x.EngagementCode == Engcode);
            var engchecklist = _adatDBContext.EngagementChecklistStatuses.FirstOrDefault(x => x.ChecklistId == Checklist_Id);

            if(engchecklist != null)
            {
                // Retrieve review comments related to the checklist 
                var engReviewCommentRequests = _adatDBContext.EngagementReviewCommentRequests.Where(x => x.IsDeleted == false && x.RiskStepCategory == Constants.Checklist && x.RiskStepId == engchecklist.Id).ToList();
                var engReviewCommentRequestIds = engReviewCommentRequests.Select(k => k.Id);
                var engReviewCommentResponses = _adatDBContext.EngagementReviewCommentResponses.Where(k => k.IsDeleted == false && k.EngCode == engagementDetails.EngagementCode && engReviewCommentRequestIds.Contains((int)k.ReviewReqId)).ToList();

                // Process each checklist detail and map the review comments
                if (engReviewCommentRequests.Count > 0)
                {

                    EngReviewCommentMainModule engReviewCommentMainModuleDto = new EngReviewCommentMainModule
                    {
                        // MainModuleRiskStepId = engchecklist.Id,
                        MainModuleReviewComments = AutoMapping.Mapper.Map<List<EngReviewCommentRequestDto>>(engReviewCommentRequests.Where(k => k.RiskStepId == engchecklist.Id)),
                        EngReviewCommentSubModuleDtos = new List<EngReviewCommentSubModuleDto>()
                    };


                    foreach (var review in engReviewCommentMainModuleDto.MainModuleReviewComments)
                    {
                        //review.ParentId = engReviewCommentMainModuleDto.MainModuleId;
                        review.LastRoleId = GetLastRoleIdByModifiedUserId(sectionAllocation, review.ModifiedUserId);
                        review.UserName = GetUserNameByMailId(review.CreatedUserId);
                        review.engReviewCommentResponses = GetReviewCommentResponse(engReviewCommentResponses, review.Id);


                    }

                    engReviewCommentMainModuleDtos.Add(engReviewCommentMainModuleDto);
                }



            
            }


            return engReviewCommentMainModuleDtos;
        }

        private List<EngReviewCommentMainModule> GetEngReviewCommentsForAPAOE(string engCode, string itemId, string itemCode, List<EngagementAfSectionAllocation> sectionAllocation)
        {
            List<EngReviewCommentMainModule> engReviewCommentMainModuleDtos = new List<EngReviewCommentMainModule>();

            var engagementAPAOE = _adatDBContext.EngagementApOeDetails.Where(k => k.EngCode == engCode && k.ItemId == itemId && k.ItemCategory == itemCode).ToList();

            var engReviewCommentRequest = _adatDBContext.EngagementReviewCommentRequests.Where(k => k.EngCode == engCode && k.IsDeleted == false
                                && k.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.APAOE.ToLower()).ToList();

            var reviewRequestIds = engReviewCommentRequest.Select(k => k.Id);
            var engReviewCommentResponses = _adatDBContext.EngagementReviewCommentResponses.Where(k => k.IsDeleted == false && k.EngCode == engCode
                            && reviewRequestIds.Contains((int)k.ReviewReqId)).ToList();

            foreach (var aPAOE in engagementAPAOE)
            {
                EngReviewCommentMainModule engReviewCommentMainModuleDto = new EngReviewCommentMainModule();
                engReviewCommentMainModuleDto.MainModuleRiskStepId = (int)aPAOE.Id;
                engReviewCommentMainModuleDto.MainModuleId = aPAOE.ControlId;
                engReviewCommentMainModuleDto.MainModuleReviewComments = AutoMapping.Mapper
                    .Map<List<EngReviewCommentRequestDto>>(engReviewCommentRequest.Where(k => k.RiskStepId == aPAOE.Id));
                engReviewCommentMainModuleDto.EngReviewCommentSubModuleDtos = new List<EngReviewCommentSubModuleDto>();
                foreach (var review in engReviewCommentMainModuleDto.MainModuleReviewComments)
                {
                    review.ParentId = engReviewCommentMainModuleDto.MainModuleId;
                    review.LastRoleId = GetLastRoleIdByModifiedUserId(sectionAllocation, review.ModifiedUserId);
                    review.UserName = GetUserNameByMailId(review.CreatedUserId);
                    review.engReviewCommentResponses = GetReviewCommentResponse(engReviewCommentResponses, review.Id);
                }

                engReviewCommentMainModuleDtos.Add(engReviewCommentMainModuleDto);
            }
            return engReviewCommentMainModuleDtos;

        }


        private List<EngReviewCommentMainModule> GetEngReviewCommentsForAPAST(string engCode, string itemId, string itemCategory, List<EngagementAfSectionAllocation> sectionAllocation)
        {
            List<EngReviewCommentMainModule> engReviewCommentMainModuleDtos = new List<EngReviewCommentMainModule>();

            var engagementApSts = _adatDBContext.EngagementApSts.Where(x => x.EngCode == engCode &&
                                  x.ItemId == itemId && x.ItemCategory.ToLower() == itemCategory.ToLower())
                                  .GroupBy(s => s.Stid).Select(g => g.First()).ToList();

            var engReviewCommentRequestForApSt = _adatDBContext.EngagementReviewCommentRequests
                                               .Where(k => k.EngCode == engCode && k.IsDeleted == false
                                               && (k.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.APAST.ToLower()
                                               || k.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.IPE.ToLower()))
                                               .ToList();

            var engReviewCommentRequestIdsForApSt = engReviewCommentRequestForApSt.Select(k => k.Id);

            var engReviewCommentResponses = _adatDBContext.EngagementReviewCommentResponses
                                            .Where(k => k.IsDeleted == false && k.EngCode == engCode
                                            && engReviewCommentRequestIdsForApSt.Contains(k.ReviewReqId.Value)).ToList();

            var engReviewCommentResponsesForApSt = _adatDBContext.EngagementReviewCommentResponses
                                                    .Where(k => k.IsDeleted == false && k.EngCode == engCode
                                                    && engReviewCommentRequestIdsForApSt.Contains(k.ReviewReqId.Value)).ToList();

            var engagementIpeDetails = _adatDBContext.EngagementApIpes.Where(x => x.EngCode == engCode)
                                       .ToList();

            foreach (var apSt in engagementApSts)
            {
                EngReviewCommentMainModule engReviewCommentMainModuleDto = new EngReviewCommentMainModule();
                engReviewCommentMainModuleDto.MainModuleRiskStepId = apSt.Id;
                engReviewCommentMainModuleDto.MainModuleId = apSt.Stid;
                engReviewCommentMainModuleDto.MainModuleReviewComments = AutoMapping.Mapper.Map<List<EngReviewCommentRequestDto>>(engReviewCommentRequestForApSt
                                                                        .Where(k => k.RiskStepId == apSt.Id));
                engReviewCommentMainModuleDto.EngReviewCommentSubModuleDtos = new List<EngReviewCommentSubModuleDto>();
                foreach (var apstReview in engReviewCommentMainModuleDto.MainModuleReviewComments)
                {
                    apstReview.ParentId = engReviewCommentMainModuleDto.MainModuleId;
                    apstReview.LastRoleId = GetLastRoleIdByModifiedUserId(sectionAllocation, apstReview.ModifiedUserId);
                    apstReview.UserName = GetUserNameByMailId(apstReview.CreatedUserId);
                    apstReview.engReviewCommentResponses = GetReviewCommentResponse(engReviewCommentResponses, apstReview.Id);
                }


                var engagementIpe = engagementIpeDetails
                    .Where(x => x.Stid == apSt.Stid)
                    .ToList();

                var engIpeIds = engagementIpe
                    .Select(x => x.Id)
                    .ToList();

                if (engagementIpe.Any())
                {
                    foreach (var item in engIpeIds)
                    {
                        var engReviewCommentRequestIpe = engReviewCommentRequestForApSt
                            .Where(x => x.RiskStepId == item)
                            .ToList();

                        var engReviewCommentRequestIpeId = engReviewCommentRequestIpe
                            .Select(x => x.Id)
                            .ToList();

                        var engReviewCommentResponsesIuc = _adatDBContext.EngagementReviewCommentResponses
                            .Where(k => k.IsDeleted == false && k.EngCode == engCode && engReviewCommentRequestIpeId.Contains(k.Id))
                             .ToList();

                        EngReviewCommentSubModuleDto engReviewCommentSubModuleDto = new EngReviewCommentSubModuleDto();
                        engReviewCommentSubModuleDto.SubModuleRiskStepId = item;
                        engReviewCommentSubModuleDto.SubModuleModuleId = engagementIpe.FirstOrDefault(x => x.Id == item)?.Ipeid;

                        engReviewCommentSubModuleDto.SubModuleReviewComments = AutoMapping.Mapper.Map<List<EngReviewCommentRequestDto>>(engReviewCommentRequestIpe);

                        foreach (var ipeReview in engReviewCommentSubModuleDto.SubModuleReviewComments)
                        {
                            ipeReview.ParentId = engReviewCommentSubModuleDto.SubModuleModuleId;
                            ipeReview.LastRoleId = GetLastRoleIdByModifiedUserId(sectionAllocation, ipeReview.ModifiedUserId);
                            ipeReview.UserName = GetUserNameByMailId(ipeReview.CreatedUserId);
                            ipeReview.engReviewCommentResponses = GetReviewCommentResponse(engReviewCommentResponsesIuc, ipeReview.Id);
                        }
                        engReviewCommentMainModuleDto.EngReviewCommentSubModuleDtos.Add(engReviewCommentSubModuleDto);
                    }
                }

                engReviewCommentMainModuleDtos.Add(engReviewCommentMainModuleDto);
            }
            return engReviewCommentMainModuleDtos;


        }


        public List<EngReviewCommentMainModule> GetEngReviewCommentsForControl(string engCode, string itemId, string itemCategory, List<EngagementAfSectionAllocation> sectionAllocation)
        {
            List<EngReviewCommentMainModule> engReviewCommentMainModuleDtos = new List<EngReviewCommentMainModule>();

            var engagementControls = _adatDBContext.EngagementControls.Where(c => c.EngCode == engCode &&
                                     c.ItemId == itemId && c.ItemCategory.ToLower() == itemCategory.ToLower())
                                    .GroupBy(x => x.ControlId).Select(g => g.First()).ToList();


            var engReviewCommentRequest = _adatDBContext.EngagementReviewCommentRequests.Where(c => c.EngCode == engCode && c.ItemId == itemId &&
                                          c.ItemCategory.ToLower() == itemCategory.ToLower() && c.IsDeleted == false
                                          && (c.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.Controls.ToLower()
                                          || c.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.IUC.ToLower())).ToList();

            var reviewRequestIds = engReviewCommentRequest.Select(k => k.Id);

            var engReviewCommentResponses = _adatDBContext.EngagementReviewCommentResponses
                                            .Where(k => k.IsDeleted == false && k.EngCode == engCode
                                            && reviewRequestIds.Contains((int)k.ReviewReqId)).ToList();

            var engagementIucDetails = _adatDBContext.EngagementIucs.Where(x => x.EngCode == engCode)
                                        .ToList();

            foreach (var uc in engagementControls)
            {
                EngReviewCommentMainModule engReviewCommentMainModuleDto = new EngReviewCommentMainModule();
                engReviewCommentMainModuleDto.MainModuleRiskStepId = (int)uc.Id;
                engReviewCommentMainModuleDto.MainModuleId = uc.ControlId;
                engReviewCommentMainModuleDto.MainModuleReviewComments = AutoMapping.Mapper.Map<List<EngReviewCommentRequestDto>>(engReviewCommentRequest
                                                                        .Where(k => k.RiskStepId == uc.Id));
                engReviewCommentMainModuleDto.EngReviewCommentSubModuleDtos = new List<EngReviewCommentSubModuleDto>();
                foreach (var review in engReviewCommentMainModuleDto.MainModuleReviewComments)
                {
                    review.ParentId = engReviewCommentMainModuleDto.MainModuleId;
                    review.LastRoleId = GetLastRoleIdByModifiedUserId(sectionAllocation, review.ModifiedUserId);
                    review.UserName = GetUserNameByMailId(review.CreatedUserId);
                    review.engReviewCommentResponses = GetReviewCommentResponse(engReviewCommentResponses, review.Id);
                }


                var engagementIuc = engagementIucDetails
                    .Where(x => x.CtrlId == uc.ControlId)
                    .ToList();

                var engIucIds = engagementIuc
                    .Select(x => x.Id)
                    .ToList();

                if (engagementIuc.Any())
                {
                    foreach (var item in engIucIds)
                    {
                        var engReviewCommentRequestIuc = engReviewCommentRequest
                            .Where(x => x.RiskStepId == item)
                            .ToList();

                        var engReviewCommentRequestIUCId = engReviewCommentRequestIuc
                            .Select(x => x.Id)
                            .ToList();

                        var engReviewCommentResponsesIuc = _adatDBContext.EngagementReviewCommentResponses
                            .Where(k => k.IsDeleted == false && k.EngCode == engCode && engReviewCommentRequestIUCId.Contains(k.Id))
                             .ToList();

                        EngReviewCommentSubModuleDto engReviewCommentSubModuleDto = new EngReviewCommentSubModuleDto();
                        engReviewCommentSubModuleDto.SubModuleRiskStepId = item;
                        engReviewCommentSubModuleDto.SubModuleModuleId = engagementIuc.FirstOrDefault(x => x.Id == item)?.Iucid;

                        engReviewCommentSubModuleDto.SubModuleReviewComments = AutoMapping.Mapper.Map<List<EngReviewCommentRequestDto>>(engReviewCommentRequestIuc);

                        foreach (var iucReview in engReviewCommentSubModuleDto.SubModuleReviewComments)
                        {
                            iucReview.ParentId = engReviewCommentSubModuleDto.SubModuleModuleId;
                            iucReview.LastRoleId = GetLastRoleIdByModifiedUserId(sectionAllocation, iucReview.ModifiedUserId);
                            iucReview.UserName = GetUserNameByMailId(iucReview.CreatedUserId);
                            iucReview.engReviewCommentResponses = GetReviewCommentResponse(engReviewCommentResponsesIuc, iucReview.Id);
                        }
                        engReviewCommentMainModuleDto.EngReviewCommentSubModuleDtos.Add(engReviewCommentSubModuleDto);
                    }
                }

                engReviewCommentMainModuleDtos.Add(engReviewCommentMainModuleDto);
            }
            return engReviewCommentMainModuleDtos;
        }

        private List<EngReviewCommentMainModule> GetEngReviewCommentsForUab(string engCode, string itemId, string itemCategory, List<EngagementAfSectionAllocation> sectionAllocation)
        {
            List<EngReviewCommentMainModule> engReviewCommentMainModuleDtos = new List<EngReviewCommentMainModule>();

            var engagementUab = _adatDBContext.EngagementUabUps.Where(c => c.EngCode == engCode &&
                                     c.ItemId == itemId && c.ItemCategory.ToLower() == itemCategory.ToLower()
                                     && c.QuestionCategory.ToLower() == ReviewCommentsModuleKey.AB.ToLower()).GroupBy(x => x.QuestionId).Select(g => g.First()).ToList();

            var engReviewCommentRequestForUab = _adatDBContext.EngagementReviewCommentRequests
                                                .Where(k => k.EngCode == engCode && k.IsDeleted == false
                                                && (k.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.AB.ToLower()
                                                || k.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.RiskAB.ToLower()))
                                                .ToList();

            var engReviewCommentRequestIdsForUab = engReviewCommentRequestForUab.Select(k => k.Id);

            var engReviewCommentResponsesForUab = _adatDBContext.EngagementReviewCommentResponses
                                            .Where(k => k.IsDeleted == false && k.EngCode == engCode
                                            && engReviewCommentRequestIdsForUab.Contains((int)k.ReviewReqId)).ToList();

            var engagementRiskForUab = _adatDBContext.EngagementRisks.Where(x => x.EngCode == engCode && x.ItemId == itemId
                                        && x.ItemCategory.ToLower() == itemCategory.ToLower())
                                       .ToList();

            foreach (var uab in engagementUab)
            {
                EngReviewCommentMainModule engReviewCommentMainModuleDto = new EngReviewCommentMainModule();
                engReviewCommentMainModuleDto.MainModuleRiskStepId = (int)uab.Id;
                engReviewCommentMainModuleDto.MainModuleId = uab.QuestionId;
                engReviewCommentMainModuleDto.MainModuleReviewComments = AutoMapping.Mapper.Map<List<EngReviewCommentRequestDto>>(engReviewCommentRequestForUab
                                                                        .Where(k => k.RiskStepId == uab.Id));
                engReviewCommentMainModuleDto.EngReviewCommentSubModuleDtos = new List<EngReviewCommentSubModuleDto>();
                foreach (var uabReview in engReviewCommentMainModuleDto.MainModuleReviewComments)
                {
                    uabReview.ParentId = engReviewCommentMainModuleDto.MainModuleId;
                    uabReview.LastRoleId = GetLastRoleIdByModifiedUserId(sectionAllocation, uabReview.ModifiedUserId);
                    uabReview.UserName = GetUserNameByMailId(uabReview.CreatedUserId);
                    uabReview.engReviewCommentResponses = GetReviewCommentResponse(engReviewCommentResponsesForUab, uabReview.Id);
                }

                var engagementRiskDetails = engagementRiskForUab.Where(x => x.RiskCategory.ToLower() == ReviewCommentsModuleKey.AB.ToLower()
                                            && x.QuestionId == engReviewCommentMainModuleDto.MainModuleId).ToList();


                var engagementRiskDetailsId = engagementRiskDetails.Select(x => x.Id).ToList();

                if (engagementRiskDetails.Any())
                {
                    foreach (var item in engagementRiskDetailsId)
                    {
                        var engReviewCommentRequestFroRisk = engReviewCommentRequestForUab
                            .Where(x => x.RiskStepId == item)
                            .ToList();

                        var engReviewCommentRequestUabForRiskId = engReviewCommentRequestFroRisk
                            .Select(x => x.Id)
                            .ToList();

                        var engReviewCommentResponsesForUabRisk = _adatDBContext.EngagementReviewCommentResponses
                            .Where(k => k.IsDeleted == false && k.EngCode == engCode && engReviewCommentRequestUabForRiskId.Contains((int)k.ReviewReqId))
                             .ToList();

                        EngReviewCommentSubModuleDto engReviewCommentSubModuleDto = new EngReviewCommentSubModuleDto();
                        engReviewCommentSubModuleDto.SubModuleRiskStepId = item;
                        engReviewCommentSubModuleDto.SubModuleModuleId = engagementRiskDetails.FirstOrDefault(x => x.Id == item)?.RiskId;

                        engReviewCommentSubModuleDto.SubModuleReviewComments = AutoMapping.Mapper.Map<List<EngReviewCommentRequestDto>>(engReviewCommentRequestFroRisk);

                        foreach (var riskReview in engReviewCommentSubModuleDto.SubModuleReviewComments)
                        {
                            riskReview.ParentId = engReviewCommentSubModuleDto.SubModuleModuleId;
                            riskReview.LastRoleId = GetLastRoleIdByModifiedUserId(sectionAllocation, riskReview.ModifiedUserId);
                            riskReview.UserName = GetUserNameByMailId(riskReview.CreatedUserId);
                            riskReview.engReviewCommentResponses = GetReviewCommentResponse(engReviewCommentResponsesForUabRisk, riskReview.Id);
                        }
                        engReviewCommentMainModuleDto.EngReviewCommentSubModuleDtos.Add(engReviewCommentSubModuleDto);
                    }
                }

                engReviewCommentMainModuleDtos.Add(engReviewCommentMainModuleDto);
            }
            return engReviewCommentMainModuleDtos;

        }

        private List<EngReviewCommentMainModule> GetEngReviewCommentsForUp(string engCode, string itemId, string itemCategory, List<EngagementAfSectionAllocation> sectionAllocation)
        {
            List<EngReviewCommentMainModule> engReviewCommentMainModuleDtos = new List<EngReviewCommentMainModule>();

            var engagementUp = _adatDBContext.EngagementUabUps.Where(c => c.EngCode == engCode &&
                                     c.ItemId == itemId && c.ItemCategory.ToLower() == itemCategory.ToLower()
                                     && c.QuestionCategory.ToLower() == ReviewCommentsModuleKey.Process.ToLower()).GroupBy(x => x.ProcessId).Select(g => g.First()).ToList();

            var engReviewCommentRequestForUp = _adatDBContext.EngagementReviewCommentRequests
                                               .Where(k => k.EngCode == engCode && k.IsDeleted == false
                                               && (k.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.Process.ToLower()
                                               || k.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.RiskProcess.ToLower()))
                                               .ToList();


            var engReviewCommentRequestIdsForUp = engReviewCommentRequestForUp.Select(k => k.Id);

            var engReviewCommentResponsesForUp = _adatDBContext.EngagementReviewCommentResponses
                                            .Where(k => k.IsDeleted == false && k.EngCode == engCode
                                            && engReviewCommentRequestIdsForUp.Contains((int)k.ReviewReqId)).ToList();

            var engagementRiskForUp = _adatDBContext.EngagementRisks.Where(x => x.EngCode == engCode && x.ItemId == itemId
                                        && x.ItemCategory.ToLower() == itemCategory.ToLower())
                                       .ToList();

            foreach (var up in engagementUp)
            {
                EngReviewCommentMainModule engReviewCommentMainModuleDto = new EngReviewCommentMainModule();
                engReviewCommentMainModuleDto.MainModuleRiskStepId = (int)up.Id;
                engReviewCommentMainModuleDto.MainModuleId = up.ProcessId;
                engReviewCommentMainModuleDto.MainModuleReviewComments = AutoMapping.Mapper.Map<List<EngReviewCommentRequestDto>>(engReviewCommentRequestForUp
                                                                        .Where(k => k.RiskStepId == up.Id));
                engReviewCommentMainModuleDto.EngReviewCommentSubModuleDtos = new List<EngReviewCommentSubModuleDto>();
                foreach (var upReview in engReviewCommentMainModuleDto.MainModuleReviewComments)
                {
                    upReview.ParentId = engReviewCommentMainModuleDto.MainModuleId;
                    upReview.LastRoleId = GetLastRoleIdByModifiedUserId(sectionAllocation, upReview.ModifiedUserId);
                    upReview.UserName = GetUserNameByMailId(upReview.CreatedUserId);
                    upReview.engReviewCommentResponses = GetReviewCommentResponse(engReviewCommentResponsesForUp, upReview.Id);
                }

                var engagementRiskDetails = engagementRiskForUp.Where(x => x.RiskCategory.ToLower() == ReviewCommentsModuleKey.Process.ToLower()
                                            && x.ProcessId == engReviewCommentMainModuleDto.MainModuleId).ToList();

                var engagementRiskDetailsId = engagementRiskDetails.Select(x => x.Id).ToList();

                if (engagementRiskDetails.Any())
                {
                    foreach (var item in engagementRiskDetailsId)
                    {
                        var engReviewCommentRequestFroRisk = engReviewCommentRequestForUp
                            .Where(x => x.RiskStepId == item)
                            .ToList();

                        var engReviewCommentRequestUpForRiskId = engReviewCommentRequestFroRisk
                            .Select(x => x.Id)
                            .ToList();

                        var engReviewCommentResponsesForUabRisk = _adatDBContext.EngagementReviewCommentResponses
                            .Where(k => k.IsDeleted == false && k.EngCode == engCode && engReviewCommentRequestUpForRiskId.Contains((int)k.ReviewReqId))
                            .ToList();

                        EngReviewCommentSubModuleDto engReviewCommentSubModuleDto = new EngReviewCommentSubModuleDto();
                        engReviewCommentSubModuleDto.SubModuleRiskStepId = item;
                        engReviewCommentSubModuleDto.SubModuleModuleId = engagementRiskDetails.FirstOrDefault(x => x.Id == item)?.RiskId;

                        engReviewCommentSubModuleDto.SubModuleReviewComments = AutoMapping.Mapper.Map<List<EngReviewCommentRequestDto>>(engReviewCommentRequestFroRisk);

                        foreach (var upRiskReview in engReviewCommentSubModuleDto.SubModuleReviewComments)
                        {
                            upRiskReview.ParentId = engReviewCommentSubModuleDto.SubModuleModuleId;
                            upRiskReview.LastRoleId = GetLastRoleIdByModifiedUserId(sectionAllocation, upRiskReview.ModifiedUserId);
                            upRiskReview.UserName = GetUserNameByMailId(upRiskReview.CreatedUserId);
                            upRiskReview.engReviewCommentResponses = GetReviewCommentResponse(engReviewCommentResponsesForUabRisk, upRiskReview.Id);
                        }
                        engReviewCommentMainModuleDto.EngReviewCommentSubModuleDtos.Add(engReviewCommentSubModuleDto);
                    }
                }

                engReviewCommentMainModuleDtos.Add(engReviewCommentMainModuleDto);
            }
            return engReviewCommentMainModuleDtos;

        }

        private List<EngReviewCommentMainModule> GetEngReviewCommentsForUabUpAndRiskforComment1(string EngCode, string ItemId, string ItemCategory, string RiskStepCategory, List<EngagementAfSectionAllocation> sectionAllocation)
        {
            List<EngReviewCommentMainModule> EngReviewCommentMainModuleDtos = new List<EngReviewCommentMainModule>();

            var EngReviewCommentRequest = _adatDBContext.EngagementReviewCommentRequests.Where(k => k.EngCode == EngCode
           && k.ItemId == ItemId && k.ItemCategory.ToLower() == ItemCategory.ToLower() && k.IsDeleted == false
           && (k.RiskStepCategory.ToLower() == RiskStepCategory.ToLower() || k.RiskStepCategory.ToLower() == Constants.Risk.ToLower())).ToList();

            var EngReviewCommentRequestByRisk = EngReviewCommentRequest.Where(k => k.RiskStepCategory.ToLower() == Constants.Risk.ToLower()).GroupBy(k => k.RiskStepId).ToList();

            var EngReviewCommentRequestByRiskStepCategory = EngReviewCommentRequest.Where(k => k.RiskStepCategory.ToLower() == RiskStepCategory.ToLower()).GroupBy(k => k.RiskStepId).ToList();

            if (EngReviewCommentRequestByRiskStepCategory.Any())
            {
                var UabUpIds = EngReviewCommentRequestByRiskStepCategory.Select(k => k.Key);
                var RiskDetailIds = EngReviewCommentRequestByRisk.Select(k => k.Key);
                var EngagementUABUP = _adatDBContext.EngagementUabUps.Where(k => UabUpIds.Contains(k.Id)).ToList();
                var EngagementRisks = _adatDBContext.EngagementRisks.Where(k => k.EngCode == EngCode && k.ItemId == ItemId && k.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();
                var EngagementRiskDetails = _adatDBContext.EngagementRiskDetails.Where(k => RiskDetailIds.Contains(k.Id)).ToList();
                var ReviewRequestIds = EngReviewCommentRequest.Select(k => k.Id).ToList();
                var EngReviewCommentResponses = _adatDBContext.EngagementReviewCommentResponses.Where(k => k.IsDeleted == false && k.EngCode == EngCode
                                                && ReviewRequestIds.Contains((int)k.ReviewReqId)).ToList();

                foreach (var uabUp in EngReviewCommentRequestByRiskStepCategory)
                {

                    EngReviewCommentMainModule engReviewCommentMainModuleDto = new EngReviewCommentMainModule();
                    var EngUabUpById = EngagementUABUP.FirstOrDefault(k => k.Id == uabUp.Key);
                    if (RiskStepCategory.ToLower() == Constants.AB.ToLower())
                    {
                        engReviewCommentMainModuleDto.MainModuleId = EngUabUpById?.QuestionId;
                    }
                    else if (RiskStepCategory.ToLower() == Constants.Process.ToLower())
                    {
                        engReviewCommentMainModuleDto.MainModuleId = EngUabUpById?.ProcessId;
                    }
                    engReviewCommentMainModuleDto.MainModuleRiskStepId = (int)uabUp.Key;
                    engReviewCommentMainModuleDto.MainModuleReviewComments = AutoMapping.Mapper.Map<List<EngReviewCommentRequestDto>>(uabUp.Select(k => k));
                    engReviewCommentMainModuleDto.EngReviewCommentSubModuleDtos = new List<EngReviewCommentSubModuleDto>();
                    foreach (var uabUpReview in engReviewCommentMainModuleDto.MainModuleReviewComments)
                    {
                        uabUpReview.ParentId = engReviewCommentMainModuleDto.MainModuleId;
                        uabUpReview.LastRoleId = GetLastRoleIdByModifiedUserId(sectionAllocation, uabUpReview.ModifiedUserId);
                        uabUpReview.UserName = GetUserNameByMailId(uabUpReview.CreatedUserId);
                        uabUpReview.engReviewCommentResponses = GetReviewCommentResponse(EngReviewCommentResponses, uabUpReview.Id);
                    }

                    List<string> EnRiskIdsByUabOrUp = new List<string>();

                    if (RiskStepCategory.ToLower() == Constants.AB.ToLower() && engReviewCommentMainModuleDto.MainModuleId.EndsWith("-C"))
                    {
                        EnRiskIdsByUabOrUp = EngagementRisks.Where(k => k.RiskCategory.ToLower() == RiskStepCategory.ToLower() && k.QuestionId == engReviewCommentMainModuleDto.MainModuleId).Select(r => r.RiskId).ToList();
                    }
                    else if (RiskStepCategory.ToLower() == Constants.Process.ToLower() && engReviewCommentMainModuleDto.MainModuleId.EndsWith("-C"))
                    {
                        EnRiskIdsByUabOrUp = EngagementRisks.Where(k => k.RiskCategory.ToLower() == RiskStepCategory.ToLower() && k.ProcessId == engReviewCommentMainModuleDto.MainModuleId).Select(r => r.RiskId).ToList();
                    }
                    else
                    {
                        EnRiskIdsByUabOrUp = EngagementRisks.Where(k => k.ProcessId == EngUabUpById.ProcessId).Select(r => r.RiskId).ToList();
                    }


                    if (EnRiskIdsByUabOrUp.Any())
                    {
                        var EnRiskDetailsIdsByUabOrUp = EngagementRiskDetails.Where(k => EnRiskIdsByUabOrUp.Contains(k.RiskId)).Select(r => r.Id).ToList();
                        var EngReviewCommentsByRisks = EngReviewCommentRequestByRisk.Where(k => EnRiskDetailsIdsByUabOrUp.Contains((int)k.Key));
                        foreach (var risk in EngReviewCommentsByRisks)
                        {
                            EngReviewCommentSubModuleDto engReviewCommentSubModuleDto = new EngReviewCommentSubModuleDto();
                            engReviewCommentSubModuleDto.SubModuleRiskStepId = (int)risk.Key;
                            engReviewCommentSubModuleDto.SubModuleModuleId = EngagementRiskDetails.FirstOrDefault(k => k.Id == risk.Key)?.RiskId;
                            engReviewCommentSubModuleDto.SubModuleReviewComments = AutoMapping.Mapper.Map<List<EngReviewCommentRequestDto>>(risk.Select(k => k));
                            foreach (var riskReview in engReviewCommentSubModuleDto.SubModuleReviewComments)
                            {
                                riskReview.ParentId = engReviewCommentSubModuleDto.SubModuleModuleId;
                                riskReview.LastRoleId = GetLastRoleIdByModifiedUserId(sectionAllocation, riskReview.ModifiedUserId);
                                riskReview.UserName = GetUserNameByMailId(riskReview.CreatedUserId);
                                riskReview.engReviewCommentResponses = GetReviewCommentResponse(EngReviewCommentResponses, riskReview.Id);
                            }
                            engReviewCommentMainModuleDto.EngReviewCommentSubModuleDtos.Add(engReviewCommentSubModuleDto);
                        }
                    }


                    EngReviewCommentMainModuleDtos.Add(engReviewCommentMainModuleDto);
                }
            }
            return EngReviewCommentMainModuleDtos;
        }

        private List<EngReviewCommentMainModule> GetEngReviewCommentsForDI(string engCode, string itemId, string itemCategory, List<EngagementAfSectionAllocation> sectionAllocation)
        {
            List<EngReviewCommentMainModule> engReviewCommentMainModuleDtos = new List<EngReviewCommentMainModule>();

            var engagementDI = _adatDBContext.EngagementDis.Where(k => k.EngCode == engCode && k.ItemId == itemId && k.ItemCategory == itemCategory).ToList();

            var engReviewCommentRequest = _adatDBContext.EngagementReviewCommentRequests.Where(k => k.EngCode == engCode && k.IsDeleted == false
                                           && k.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.DI.ToLower()).ToList();

            var reviewRequestIds = engReviewCommentRequest.Select(k => k.Id);

            var engReviewCommentResponses = _adatDBContext.EngagementReviewCommentResponses.Where(k => k.IsDeleted == false && k.EngCode == engCode
                            && reviewRequestIds.Contains((int)k.ReviewReqId)).ToList();

            foreach (var di in engagementDI)
            {
                EngReviewCommentMainModule engReviewCommentMainModuleDto = new EngReviewCommentMainModule();
                engReviewCommentMainModuleDto.MainModuleRiskStepId = (int)di.Id;
                engReviewCommentMainModuleDto.MainModuleId = di.CtrlId;
                engReviewCommentMainModuleDto.MainModuleReviewComments = AutoMapping.Mapper.Map<List<EngReviewCommentRequestDto>>(engReviewCommentRequest
                                                                        .Where(k => k.RiskStepId == di.Id));
                engReviewCommentMainModuleDto.EngReviewCommentSubModuleDtos = new List<EngReviewCommentSubModuleDto>();
                foreach (var diReview in engReviewCommentMainModuleDto.MainModuleReviewComments)
                {
                    diReview.ParentId = engReviewCommentMainModuleDto.MainModuleId;
                    diReview.LastRoleId = GetLastRoleIdByModifiedUserId(sectionAllocation, diReview.ModifiedUserId);
                    diReview.UserName = GetUserNameByMailId(diReview.CreatedUserId);
                    diReview.engReviewCommentResponses = GetReviewCommentResponse(engReviewCommentResponses, diReview.Id);
                }

                engReviewCommentMainModuleDtos.Add(engReviewCommentMainModuleDto);
            }
            return engReviewCommentMainModuleDtos;

        }

        private List<EngReviewCommentMainModule> GetEngReviewCommentsForOET(string engCode, string itemId, string itemCategory, List<EngagementAfSectionAllocation> sectionAllocation)
        {
            List<EngReviewCommentMainModule> engReviewCommentMainModuleDtos = new List<EngReviewCommentMainModule>();

            var engagementOET = _adatDBContext.EngagementOetDetails.Where(k => k.EngCode == engCode && k.ItemId == itemId && k.ItemCategory == itemCategory).ToList();
            var engReviewCommentRequest = _adatDBContext.EngagementReviewCommentRequests.Where(k => k.EngCode == engCode && k.IsDeleted == false
                                && k.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.OE.ToLower()).ToList();

            var reviewRequestIds = engReviewCommentRequest.Select(k => k.Id);
            var engReviewCommentResponses = _adatDBContext.EngagementReviewCommentResponses.Where(k => k.IsDeleted == false && k.EngCode == engCode
                            && reviewRequestIds.Contains((int)k.ReviewReqId)).ToList();

            foreach (var oet in engagementOET)
            {
                EngReviewCommentMainModule engReviewCommentMainModuleDto = new EngReviewCommentMainModule();
                engReviewCommentMainModuleDto.MainModuleRiskStepId = (int)oet.Id;
                engReviewCommentMainModuleDto.MainModuleId = oet.ControlId;
                engReviewCommentMainModuleDto.MainModuleReviewComments = AutoMapping.Mapper.Map<List<EngReviewCommentRequestDto>>(engReviewCommentRequest
                                                                        .Where(k => k.RiskStepId == oet.Id));
                engReviewCommentMainModuleDto.EngReviewCommentSubModuleDtos = new List<EngReviewCommentSubModuleDto>();
                foreach (var oeReview in engReviewCommentMainModuleDto.MainModuleReviewComments)
                {
                    oeReview.ParentId = engReviewCommentMainModuleDto.MainModuleId;
                    oeReview.LastRoleId = GetLastRoleIdByModifiedUserId(sectionAllocation, oeReview.ModifiedUserId);
                    oeReview.UserName = GetUserNameByMailId(oeReview.CreatedUserId);
                    oeReview.engReviewCommentResponses = GetReviewCommentResponse(engReviewCommentResponses, oeReview.Id);
                }

                engReviewCommentMainModuleDtos.Add(engReviewCommentMainModuleDto);
            }
            return engReviewCommentMainModuleDtos;

        }

        private List<EngReviewCommentMainModule> GetEngReviewCommentsForST(string engCode, string itemId, string itemCategory, List<EngagementAfSectionAllocation> sectionAllocation)
        {
            List<EngReviewCommentMainModule> engReviewCommentMainModuleDtos = new List<EngReviewCommentMainModule>();

            var engagementST = _adatDBContext.EngagementStdetails.Where(k => k.EngCode == engCode && k.ItemId == itemId && k.ItemCategory == itemCategory).ToList();
            var engReviewCommentRequest = _adatDBContext.EngagementReviewCommentRequests.Where(k => k.EngCode == engCode && k.IsDeleted == false
                                && k.RiskStepCategory.ToLower() == ReviewCommentsModuleKey.ST.ToLower()).ToList();

            var reviewRequestIds = engReviewCommentRequest.Select(k => k.Id);
            var engReviewCommentResponses = _adatDBContext.EngagementReviewCommentResponses.Where(k => k.IsDeleted == false && k.EngCode == engCode
                            && reviewRequestIds.Contains((int)k.ReviewReqId)).ToList();

            foreach (var st in engagementST)
            {
                EngReviewCommentMainModule engReviewCommentMainModuleDto = new EngReviewCommentMainModule();
                engReviewCommentMainModuleDto.MainModuleRiskStepId = (int)st.Id;
                engReviewCommentMainModuleDto.MainModuleId = st.Stid;
                engReviewCommentMainModuleDto.MainModuleReviewComments = AutoMapping.Mapper.Map<List<EngReviewCommentRequestDto>>(engReviewCommentRequest
                                                                        .Where(k => k.RiskStepId == st.Id));
                engReviewCommentMainModuleDto.EngReviewCommentSubModuleDtos = new List<EngReviewCommentSubModuleDto>();
                foreach (var stReview in engReviewCommentMainModuleDto.MainModuleReviewComments)
                {
                    stReview.ParentId = engReviewCommentMainModuleDto.MainModuleId;
                    stReview.LastRoleId = GetLastRoleIdByModifiedUserId(sectionAllocation, stReview.ModifiedUserId);
                    stReview.UserName = GetUserNameByMailId(stReview.CreatedUserId);
                    stReview.engReviewCommentResponses = GetReviewCommentResponse(engReviewCommentResponses, stReview.Id);
                }

                engReviewCommentMainModuleDtos.Add(engReviewCommentMainModuleDto);
            }
            return engReviewCommentMainModuleDtos;
        }

        private void updateEngControl_ByRiskId(EngagementRiskDetailsDto riskDetail)
        {
            var EngagementControlDetails = _adatDBContext.EngagementControlDetails.Where(k => k.EngCode == riskDetail.EngCode
                                 && k.RiskId == riskDetail.RiskId).ToList();
            if (EngagementControlDetails.Any())
            {
                var AllEngControls = _adatDBContext.EngagementControls.Where(x => x.EngCode == riskDetail.EngCode).ToList();
                var EngControlDetailsToUpdate = new List<EngagementControlDetail>();
                var EngControlDetailsToDelete = new List<EngagementControlDetail>();

                foreach (var controldetail in EngagementControlDetails)
                {
                    var UpdateRisk = AllEngControls.Where(x => x.ControlId == controldetail.ControlId && x.RiskId != riskDetail.RiskId && !string.IsNullOrEmpty(x.RiskId)).OrderBy(x => x.Id).FirstOrDefault();
                    if (UpdateRisk == null)
                    {
                        EngControlDetailsToDelete.Add(controldetail);
                    }
                    else
                    {
                        controldetail.RiskId = UpdateRisk.RiskId;
                        EngControlDetailsToUpdate.Add(controldetail);
                    }
                }
                if (EngControlDetailsToUpdate.Any() && EngControlDetailsToUpdate.Count > 0)
                {
                    _adatDBContext.EngagementControlDetails.UpdateRange(EngControlDetailsToUpdate);
                    _adatDBContext.SaveChanges();
                }
                if (EngControlDetailsToDelete.Any() && EngControlDetailsToDelete.Count > 0)
                {
                    _adatDBContext.EngagementControlDetails.RemoveRange(EngControlDetailsToDelete);
                    _adatDBContext.SaveChanges();
                }
            }
        }


        //Review Comments for UAU
        private List<EngReviewCommentMainModule> GetEngReviewCommentsForUAU(string engCode, List<EngagementAfSectionAllocation> sectionAllocation)
        {
            List<EngReviewCommentMainModule> engReviewCommentMainModuleDtos = new List<EngReviewCommentMainModule>();

            var engagementRiskUAU = _adatDBContext.EngagementRiskUaus.Where(k => k.EngCode == engCode).ToList();
            var engReviewCommentRequest = _adatDBContext.EngagementReviewCommentRequests.Where(k => k.EngCode == engCode && k.IsDeleted == false
                                && k.RiskStepCategory.ToLower() == Constants.UAU.ToLower()).ToList();

            var reviewRequestIds = engReviewCommentRequest.Select(k => k.Id);
            var engReviewCommentResponses = _adatDBContext.EngagementReviewCommentResponses.Where(k => k.IsDeleted == false && k.EngCode == engCode
                            && reviewRequestIds.Contains((int)k.ReviewReqId)).ToList();

            foreach (var uau in engagementRiskUAU)
            {
                EngReviewCommentMainModule engReviewCommentMainModuleDto = new EngReviewCommentMainModule();
                engReviewCommentMainModuleDto.MainModuleRiskStepId = uau.Id;
                engReviewCommentMainModuleDto.MainModuleId = uau.AppDb;//RECHECk APPId to mapp to the MainModuleId
                engReviewCommentMainModuleDto.MainModuleReviewComments = AutoMapping.Mapper.Map<List<EngReviewCommentRequestDto>>(engReviewCommentRequest
                                                                        .Where(k => k.RiskStepId == uau.Id));
                engReviewCommentMainModuleDto.EngReviewCommentSubModuleDtos = new List<EngReviewCommentSubModuleDto>();
                foreach (var uauReview in engReviewCommentMainModuleDto.MainModuleReviewComments)
                {
                    uauReview.ParentId = engReviewCommentMainModuleDto.MainModuleId;
                    uauReview.LastRoleId = GetLastRoleIdByModifiedUserId(sectionAllocation, uauReview.ModifiedUserId);
                    uauReview.UserName = GetUserNameByMailId(uauReview.CreatedUserId);
                    uauReview.engReviewCommentResponses = GetReviewCommentResponse(engReviewCommentResponses, uauReview.Id);
                }

                engReviewCommentMainModuleDtos.Add(engReviewCommentMainModuleDto);
            }
            return engReviewCommentMainModuleDtos;

        }

        //Review Comments for IKFA
        private List<EngReviewCommentMainModule> GetEngReviewCommentsForIKFA(string engCode, List<EngagementAfSectionAllocation> sectionAllocation)
        {
            List<EngReviewCommentMainModule> engReviewCommentMainModuleDtos = new List<EngReviewCommentMainModule>();

            var engagementRiskIKFA = _adatDBContext.EngagementIkfas.Where(k => k.EngCode == engCode).ToList();
            var engReviewCommentRequest = _adatDBContext.EngagementReviewCommentRequests.Where(k => k.EngCode == engCode && k.IsDeleted == false
                                && k.RiskStepCategory.ToLower() == Constants.IKFA.ToLower()).ToList();

            var reviewRequestIds = engReviewCommentRequest.Select(k => k.Id);
            var engReviewCommentResponses = _adatDBContext.EngagementReviewCommentResponses.Where(k => k.IsDeleted == false && k.EngCode == engCode
                            && reviewRequestIds.Contains((int)k.ReviewReqId)).ToList();

            var uauprop = _adatDBContext.EngagementRiskUaus.ToList();

            foreach (var ikfa in engagementRiskIKFA)
            {
                EngReviewCommentMainModule engReviewCommentMainModuleDto = new EngReviewCommentMainModule();

                var uau = uauprop.FirstOrDefault(x => x.Id == ikfa.UauappId);
                engReviewCommentMainModuleDto.MainModuleRiskStepId = ikfa.Id;
                engReviewCommentMainModuleDto.MainModuleId = uau.AppDb;
                engReviewCommentMainModuleDto.MainModuleReviewComments = AutoMapping.Mapper.Map<List<EngReviewCommentRequestDto>>(engReviewCommentRequest
                                                                        .Where(k => k.RiskStepId == ikfa.Id));
                engReviewCommentMainModuleDto.EngReviewCommentSubModuleDtos = new List<EngReviewCommentSubModuleDto>();
                foreach (var ikafReview in engReviewCommentMainModuleDto.MainModuleReviewComments)
                {
                    ikafReview.ParentId = engReviewCommentMainModuleDto.MainModuleId;
                    ikafReview.LastRoleId = GetLastRoleIdByModifiedUserId(sectionAllocation, ikafReview.ModifiedUserId);
                    ikafReview.UserName = GetUserNameByMailId(ikafReview.CreatedUserId);
                    ikafReview.engReviewCommentResponses = GetReviewCommentResponse(engReviewCommentResponses, ikafReview.Id);
                }

                engReviewCommentMainModuleDtos.Add(engReviewCommentMainModuleDto);
            }
            return engReviewCommentMainModuleDtos;

        }

        //Review Comments for RAIT
        private List<EngReviewCommentMainModule> GetEngReviewCommentsForRAIT(string engCode, List<EngagementAfSectionAllocation> sectionAllocation)
        {
            List<EngReviewCommentMainModule> engReviewCommentMainModuleDtos = new List<EngReviewCommentMainModule>();


            var engagementRiskRAIT = _adatDBContext.EngagementRaits.Where(k => k.EngCode == engCode).ToList();
            var engReviewCommentRequest = _adatDBContext.EngagementReviewCommentRequests.Where(k => k.EngCode == engCode && k.IsDeleted == false
                                && k.RiskStepCategory.ToLower() == Constants.RAIT.ToLower()).ToList();

            var reviewRequestIds = engReviewCommentRequest.Select(k => k.Id);
            var engReviewCommentResponses = _adatDBContext.EngagementReviewCommentResponses.Where(k => k.IsDeleted == false && k.EngCode == engCode
                            && reviewRequestIds.Contains((int)k.ReviewReqId)).ToList();

            var uauprop = _adatDBContext.EngagementRiskUaus.ToList();

            foreach (var rait in engagementRiskRAIT)
            {
                EngReviewCommentMainModule engReviewCommentMainModuleDto = new EngReviewCommentMainModule();
                var uau = uauprop.FirstOrDefault(x => x.Id == rait.UauappId);
                engReviewCommentMainModuleDto.MainModuleRiskStepId = rait.Id;
                engReviewCommentMainModuleDto.MainModuleId = uau.AppDb;
                engReviewCommentMainModuleDto.MainModuleReviewComments = AutoMapping.Mapper.Map<List<EngReviewCommentRequestDto>>(engReviewCommentRequest
                                                                        .Where(k => k.RiskStepId == rait.Id));
                engReviewCommentMainModuleDto.EngReviewCommentSubModuleDtos = new List<EngReviewCommentSubModuleDto>();
                foreach (var raitReview in engReviewCommentMainModuleDto.MainModuleReviewComments)
                {
                    raitReview.ParentId = engReviewCommentMainModuleDto.MainModuleId;
                    raitReview.LastRoleId = GetLastRoleIdByModifiedUserId(sectionAllocation, raitReview.ModifiedUserId);
                    raitReview.UserName = GetUserNameByMailId(raitReview.CreatedUserId);
                    raitReview.engReviewCommentResponses = GetReviewCommentResponse(engReviewCommentResponses, raitReview.Id);
                }

                engReviewCommentMainModuleDtos.Add(engReviewCommentMainModuleDto);
            }
            return engReviewCommentMainModuleDtos;

        }
        public APIResponseDTO<CreateOrUpdateEngRiskDetailsResponseDto> UpdateRommFlagToNo(CreateOrUpdateRiskDetails createOrUpdateRiskDetails)
        {
            //For DI workpaper, When we set Rommflag to no, Either they have to update the workpaper or we need to trigger the update workpaper api.
            //DI might also be removed.
            //Aft UC if DI is also done and if that control is nt shared by any other risk .
            var apiResponse = new APIResponseDTO<CreateOrUpdateEngRiskDetailsResponseDto>();
            try
            {
                var EngagementControlDetails = _adatDBContext.EngagementControlDetails.Where(k => k.EngCode == createOrUpdateRiskDetails.engagementRiskDetailsDto.EngCode
                && k.RiskId == createOrUpdateRiskDetails.engagementRiskDetailsDto.RiskId).ToList();
                if (EngagementControlDetails.Any())
                {
                    var AllEngControls = _adatDBContext.EngagementControls.Where(x => x.EngCode == createOrUpdateRiskDetails.engagementRiskDetailsDto.EngCode).ToList();
                    var EngControlDetailsToUpdate = new List<EngagementControlDetail>();
                    var EngControlDetailsToDelete = new List<EngagementControlDetail>();

                    foreach (var controldetail in EngagementControlDetails)
                    {
                        var UpdateRisk = AllEngControls.Where(x => x.ControlId == controldetail.ControlId && x.RiskId != createOrUpdateRiskDetails.engagementRiskDetailsDto.RiskId && !string.IsNullOrEmpty(x.RiskId)).OrderBy(x => x.Id).FirstOrDefault();
                        if (UpdateRisk == null)
                        {
                            EngControlDetailsToDelete.Add(controldetail);
                        }
                        else
                        {
                            controldetail.RiskId = UpdateRisk.RiskId;
                            EngControlDetailsToUpdate.Add(controldetail);
                        }
                    }
                    if (EngControlDetailsToUpdate.Any() && EngControlDetailsToUpdate.Count > 0)
                    {
                        _adatDBContext.EngagementControlDetails.UpdateRange(EngControlDetailsToUpdate);
                        _adatDBContext.SaveChanges();
                    }
                    if (EngControlDetailsToDelete.Any() && EngControlDetailsToDelete.Count > 0)
                    {
                        _adatDBContext.EngagementControlDetails.RemoveRange(EngControlDetailsToDelete);
                        _adatDBContext.SaveChanges();
                    }
                    apiResponse = CreateOrUpdateRiskDetails(createOrUpdateRiskDetails);
                }
            }
            catch (Exception Ex)
            {
                _aPIErrorHelper.CreateErrorLogs(Ex.Message, Ex.StackTrace);
                apiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiResponse, Constants.InternalServerErrorCode, null, Ex.Message);
            }
            return apiResponse;
        }

        public APIResponseDTO<EngagementApOeResponseDto> GetEngagementAPOEs(GetCommonEngAPADto requestDto)
        {
            var apiresponse = new APIResponseDTO<EngagementApOeResponseDto>();
            var engApOeResp = new EngagementApOeResponseDto();
            engApOeResp.EngCode = requestDto.engCode;
            engApOeResp.ItemId = requestDto.itemId;
            engApOeResp.ItemCategory = requestDto.itemCategory;
            engApOeResp.Overallstatus = GetEngRiskStatus(requestDto.engCode, requestDto.itemId, requestDto.itemCategory, requestDto.riskProcess);
            engApOeResp.IsWorkPaperExists = _adatDBContext.EngagementWorkPaperAttachments.Any(x => x.EngCode == requestDto.engCode
   && x.RiskProcess.ToLower() == Constants.APA.ToLower());
            engApOeResp.CanEnableSubmit = APASubmitValidation(requestDto);
            engApOeResp.EngagementApOeDtos = new List<EngApOeResponseDto>();
            var Controls = _adatDBContext.MasterControls.ToList();
            var EngagementControlDetails = _adatDBContext.EngagementControlDetails.Where(x => x.ItemId == requestDto.itemId && x.ItemCategory == requestDto.itemCategory && x.EngCode == requestDto.engCode).ToList();
            var Oes = _adatDBContext.MasterOes.ToList();
            try
            {
                var EngagementRiskStatuses = _adatDBContext.EngagementRiskStatuses.FirstOrDefault(x => x.EngCode == requestDto.engCode && x.ItemId == requestDto.itemId && x.ItemCategory.ToLower() == requestDto.itemCategory.ToLower() && x.RiskProcess.ToLower() == requestDto.riskProcess.ToLower());
                if (EngagementRiskStatuses != null)
                    if (EngagementRiskStatuses.Status == Constants.IP || EngagementRiskStatuses.Status == Constants.IPAR)
                        engApOeResp.TotalStatus = Constants.IP;
                    else
                        engApOeResp.TotalStatus = EngagementRiskStatuses.Status;

                RiskPermissionDto riskPermissionDto = CheckEngRolewithStatus(requestDto.engCode, requestDto.itemId, requestDto.itemCategory, requestDto.userId, requestDto.riskProcess);
                engApOeResp.canView = riskPermissionDto.canView;
                engApOeResp.canEdit = riskPermissionDto.canEdit;
                engApOeResp.canEditReview = riskPermissionDto.canEditReview;
                engApOeResp.roleId = riskPermissionDto.role;
                engApOeResp.IsLastReviewer = riskPermissionDto.isLastReviewer;
                engApOeResp.EngagementApOeDtos = _adatDBContext.EngagementApOeDetails.Where(c => c.ItemId == requestDto.itemId && c.ItemCategory == requestDto.itemCategory && c.EngCode == requestDto.engCode).Select(x => new EngApOeResponseDto
                {
                    ControlId = x.ControlId,
                    OeId = x.Oeid,
                    Status = x.Status,
                    Id = x.Id

                }).ToList();
                foreach (var Apoe in engApOeResp.EngagementApOeDtos)
                {
                    Apoe.ControlDescription = Apoe.ControlId.EndsWith("C") ? EngagementControlDetails.FirstOrDefault(k => k.ControlId == Apoe.ControlId).ControlDescription
                    :
                    Controls.FirstOrDefault(c => c.ControlId == Apoe.ControlId).ControlDescription;
                    Apoe.OeDescription = Oes.FirstOrDefault(c => c.OeId == Apoe.OeId).OeDescription;
                }

                apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.SuccessCode, null, null);
                apiresponse.Result = engApOeResp;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return apiresponse;
        }

        public APIResponseDTO<EngagementApOeDetailsByCtrl> GetEngApOeDetailsByControl(GetEngagementAPOEDetailsReqDto ReqDto)
        {
            var Response = new APIResponseDTO<EngagementApOeDetailsByCtrl>();
            var EngApOeDetailsByCtrl = new EngagementApOeDetailsByCtrl();
            var MasterAssertions = _adatDBContext.MasterAssertions.ToList();
            var MasterClassifications = _adatDBContext.MasterClassifications.ToList();
            var EngagementBranchDetails = _adatDBContext.EngagementBranchDetails.Where(k => k.EngagementCode == ReqDto.EngCode);
            var MasterNature = _adatDBContext.MasterNatures.ToList();
            var MasterRiskAssociateCtrls = _adatDBContext.MasterRiskAssociationWithControls.ToList();
            try
            {
                var ControlDetails = _adatDBContext.EngagementControlDetails.Where(x => x.EngCode == ReqDto.EngCode && x.ItemId == ReqDto.ItemId && x.ItemCategory.ToLower() == ReqDto.ItemCategory.ToLower() && x.ControlId == ReqDto.ControlId).FirstOrDefault();
                if (ControlDetails != null)
                {
                    var FSLevelAssignedToSections = _adatDBContext.EngagementRisks.Where(k => k.EngCode == ReqDto.EngCode && k.ItemCategory.ToLower() == ReqDto.ItemCategory.ToLower() && k.RiskId == ControlDetails.RiskId).ToList();
                    var EngAssertionMapping = _adatDBContext.EngagementAssertionMappings.Where(am => am.RiskId == ControlDetails.RiskId && am.EngCode == ReqDto.EngCode && am.ItemCategory.ToLower() == ReqDto.ItemCategory.ToLower() && am.ItemId == ReqDto.ItemId).ToList();
                    var EngagementMappingRiskBranches = _adatDBContext.EngagementMappingRiskBranches.Where(x => x.EngCode == ReqDto.EngCode && x.RiskId == ControlDetails.RiskId).ToList();
                    EngApOeDetailsByCtrl.EngCode = ReqDto.EngCode;
                    EngApOeDetailsByCtrl.ItemId = ReqDto.ItemId;
                    EngApOeDetailsByCtrl.ItemCategory = ReqDto.ItemCategory;
                    EngApOeDetailsByCtrl.ControlID = ControlDetails.ControlId;
                    EngApOeDetailsByCtrl.ControlDescription = ControlDetails.ControlDescription;
                    EngApOeDetailsByCtrl.ITSystem = ControlDetails.Itsystem;
                    EngApOeDetailsByCtrl.ControlOwner = ControlDetails.ControlOwner;
                    EngApOeDetailsByCtrl.ControlFrequency = ControlDetails.ControlFrequency;
                    var RiskDetails = _adatDBContext.EngagementRiskDetails.FirstOrDefault(x => x.RiskId == ControlDetails.RiskId && x.ItemCategory == ReqDto.ItemCategory && x.EngCode == ReqDto.EngCode);
                    if (RiskDetails != null)
                    {
                        EngApOeDetailsByCtrl.RiskId = RiskDetails.RiskId;
                        EngApOeDetailsByCtrl.RiskDescription = RiskDetails.RiskDescription;
                        EngApOeDetailsByCtrl.IsRiskFraud = RiskDetails.IsRiskFraud;
                        var RiskBranchIds = EngagementMappingRiskBranches.Where(e => e.RiskId == ControlDetails.RiskId).Select(e => e.BranchId).ToList();
                        EngApOeDetailsByCtrl.FsLevelAssignedSectionDtos = FSLevelAssignedToSections.Where(k => k.RiskId == ControlDetails.RiskId).Select(k =>
                                                new FsLevelAssignedSectionDto { ItemId = k.ItemId, ItemName = k.ItemName }).ToList();
                        EngApOeDetailsByCtrl.EngRiskAssertionsDtos = EngAssertionMapping.Where(a => a.RiskId == ControlDetails.RiskId).Select(a => new EngRiskAssertionsDto
                        {
                            Id = a.Id,
                            ClassificationId = a.ClassificationId,
                            AssertionId = a.AssertionId,
                            AssertionName = MasterAssertions.FirstOrDefault(ma => ma.AssertionId == a.AssertionId)?.AssertionName,
                            ClassificationName = MasterClassifications.FirstOrDefault(k => k.Id == a.ClassificationId)?.Classification,
                        }).ToList();
                        EngApOeDetailsByCtrl.EngRiskBranchMappingDtos = EngagementBranchDetails.Where(a => RiskBranchIds.Contains(a.Id)).Select(b => new EngBranchDto
                        {
                            BranchId = b.Id,
                            BranchLocation = b.BranchLocation
                        }).ToList();
                        
                        var DiDetails = _adatDBContext.EngagementDis.FirstOrDefault(x => x.RiskId == RiskDetails.RiskId && x.CtrlId == ReqDto.ControlId && x.ItemId == ReqDto.ItemId && x.ItemCategory == ReqDto.ItemCategory && x.EngCode == ReqDto.EngCode);
                        if (DiDetails != null)
                        {
                            EngApOeDetailsByCtrl.ImplementationTesting = DiDetails.ImplTestingConc;
                            EngApOeDetailsByCtrl.DesignTesting = DiDetails.DesTestingConc;
                            EngApOeDetailsByCtrl.RiskAssociateWithControl = DiDetails.RiskAssociateWithControl;
                            EngApOeDetailsByCtrl.RiskAssoicatedWithControlType = MasterRiskAssociateCtrls.FirstOrDefault(x => x.Id == DiDetails.RiskAssociateWithControl).Type ?? "";

                        }
                    }
                    var EngApOeDetails = _adatDBContext.EngagementApOeDetails.FirstOrDefault(x => x.EngCode == ReqDto.EngCode && x.ItemId == ReqDto.ItemId && x.ItemCategory.ToLower() == ReqDto.ItemCategory.ToLower() && x.ControlId == ReqDto.ControlId);
                    if (EngApOeDetails != null)
                    {
                        EngApOeDetailsByCtrl.OeDescription = EngApOeDetails.Oedescription;
                        EngApOeDetailsByCtrl.OeId = EngApOeDetails.Oeid;
                        EngApOeDetailsByCtrl.NatureId = EngApOeDetails.Nature;
                        if (EngApOeDetails.Nature != null)
                            EngApOeDetailsByCtrl.NatureName = MasterNature.FirstOrDefault(x => x.Id == EngApOeDetails.Nature).Name ?? "";
                        EngApOeDetailsByCtrl.Timing = EngApOeDetails.Timing;
                        EngApOeDetailsByCtrl.Extent = EngApOeDetails.Extent;
                        EngApOeDetailsByCtrl.EngApOeId = EngApOeDetails.Id;
                        EngApOeDetailsByCtrl.OeDescription = _adatDBContext.MasterOes.FirstOrDefault(x => x.OeId == ReqDto.OeId).OeDescription;
                        EngApOeDetailsByCtrl.IsOetAvailable = checkOetAvailable(ReqDto.EngCode, ReqDto.ItemId, ReqDto.ItemCategory, ReqDto.ControlId);
                    }

                }
                Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.SuccessCode, null, null);
                Response.Result = EngApOeDetailsByCtrl;

            }
            catch (Exception ex)
            {

                throw ex;
            }
            return Response;
        }

        public APIResponseDTO<UpdateEngApOeResponseDto> UpdateEngAPOE(UpdateEngApOeRequestDto request)
        {
            var Response = new APIResponseDTO<UpdateEngApOeResponseDto>();
            try
            {
                if (request.Id != 0)
                {
                    var EngApOeDetail = _adatDBContext.EngagementApOeDetails.FirstOrDefault(x => x.Id == request.Id);
                    if (EngApOeDetail != null)
                    {
                        int ApOEStatus = Constants.Inprogress;
                        if (!string.IsNullOrEmpty(request.Extent) && request.Nature != null && !string.IsNullOrEmpty(request.Timing))
                        {
                            ApOEStatus = Constants.Completed;
                        }
                        else
                        {
                            ApOEStatus = Constants.Inprogress;
                        }
                        EngApOeDetail.LatestModifiedUserId = request.UserId;
                        EngApOeDetail.LatestModifiedTimestamp = DateTime.Now;
                        EngApOeDetail.Status = ApOEStatus;
                        EngApOeDetail.Nature = request.Nature;
                        EngApOeDetail.Timing = request.Timing;
                        EngApOeDetail.Extent = request.Extent;
                        _adatDBContext.EngagementApOeDetails.Update(EngApOeDetail);
                        _adatDBContext.SaveChanges();

                        var EngAPOEDto = AutoMapping.Mapper.Map<UpdateEngApOeResponseDto>(EngApOeDetail);
                        setOverAllStatus(EngApOeDetail.EngCode, request.UserId,
                        EngApOeDetail.ItemId, EngApOeDetail.ItemCategory, Constants.APA, Constants.UIInProgress);
                        setOverAllStatus(EngApOeDetail.EngCode, request.UserId,
                        EngApOeDetail.ItemId, EngApOeDetail.ItemCategory, Constants.APAOE, Constants.UIInProgress);

                        Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.SuccessCode, Constants.EngRisk_Upd_APOE_Success, null);
                        Response.Result = EngAPOEDto;
                    }
                    else
                    {
                        Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.SuccessCode, Constants.EngRisk_Upd_APOE_Fail, null);
                    }
                }
                else
                {
                    Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.SuccessCode, Constants.EngRisk_Upd_APOE_Fail, null);
                }

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.InternalServerErrorCode, Constants.EngRisk_Upd_APOE_Fail, null);
            }
            return Response;
        }

        private bool APASubmitValidation(GetCommonEngAPADto RequestDto)
        {
            var EngagementAPOE = _adatDBContext.EngagementApOeDetails.Where(x => x.EngCode == RequestDto.engCode && x.ItemCategory.ToLower() == RequestDto.itemCategory.ToLower() && x.ItemId == RequestDto.itemId).ToList();
            var EngagementAPST = _adatDBContext.EngagementApSts.Where(x => x.EngCode == RequestDto.engCode && x.ItemCategory.ToLower() == RequestDto.itemCategory.ToLower() && x.ItemId == RequestDto.itemId).ToList();
            if (EngagementAPOE.All(x => x.Status == Constants.Completed) && EngagementAPST.All(x => x.Status == Constants.Completed))
                return true;
            else 
                return false;
        }

        public APIResponseDTO<ApaStRiskDto> GetEngAPASTRiskDetails(GetCommonEngAPADto RequestDto)
        {
            var response = new APIResponseDTO<ApaStRiskDto>();
            try
            {
                RiskPermissionDto riskPermissionDto = CheckEngRolewithStatus(RequestDto.engCode, RequestDto.itemId, RequestDto.itemCategory, RequestDto.userId, RequestDto.riskProcess);
                ApaStRiskDto stRiskDto = new ApaStRiskDto
                {
                    engCode = RequestDto.engCode,
                    itemId = RequestDto.itemId,
                    itemCategory = RequestDto.itemCategory,
                    stRiskDetails = new List<ApaStRiskDetails>(),
                    canView = riskPermissionDto.canView,
                    canEdit = riskPermissionDto.canEdit,
                    canEditReview = riskPermissionDto.canEditReview,
                    roleId = riskPermissionDto.role,
                    isLastReviewer = riskPermissionDto.isLastReviewer,
                    overallstatus = GetEngRiskStatus(RequestDto.engCode, RequestDto.itemId, RequestDto.itemCategory, RequestDto.riskProcess),
                    canEnableSubmit = APASubmitValidation(RequestDto),
                    isWorkPaperExists = _adatDBContext.EngagementWorkPaperAttachments.Any(x => x.EngCode == RequestDto.engCode
   && x.RiskProcess.ToLower() == Constants.APA.ToLower())
                };


                var EngagementRiskStatuses = _adatDBContext.EngagementRiskStatuses.FirstOrDefault(x => x.EngCode == RequestDto.engCode && x.ItemId == RequestDto.itemId && x.ItemCategory.ToLower() == RequestDto.itemCategory.ToLower() && x.RiskProcess.ToLower() == RequestDto.riskProcess.ToLower());

                if (EngagementRiskStatuses != null)
                    if (EngagementRiskStatuses.Status == Constants.IP || EngagementRiskStatuses.Status == Constants.IPAR)
                        stRiskDto.totalStatus = Constants.IP;
                    else
                        stRiskDto.totalStatus = EngagementRiskStatuses.Status;

                var EngagementRisk = _adatDBContext.EngagementRisks.Where(d => d.EngCode == RequestDto.engCode && d.Rommflag.HasValue && d.Rommflag.Value && d.ItemId == RequestDto.itemId && d.ItemCategory.ToLower() == RequestDto.itemCategory.ToLower()).ToList();
                var riskIds = EngagementRisk.Select(k => k.RiskId).ToList();
                var fsLevelAssignedToSections = _adatDBContext.EngagementRisks.Where(k => k.EngCode == RequestDto.engCode && k.ItemCategory.ToLower() == RequestDto.itemCategory.ToLower() && riskIds.Contains(k.RiskId)).ToList();
                var engAssertionMapping = _adatDBContext.EngagementAssertionMappings.Where(am => riskIds.Contains(am.RiskId ?? "") && am.EngCode == RequestDto.engCode && am.ItemCategory.ToLower() == RequestDto.itemCategory.ToLower() && am.ItemId == RequestDto.itemId).ToList();
                var masterAssertions = _adatDBContext.MasterAssertions.ToList();
                var masterClassifications = _adatDBContext.MasterClassifications.ToList();
                var engagementMappingRiskBranches = _adatDBContext.EngagementMappingRiskBranches.Where(x => x.EngCode == RequestDto.engCode && riskIds.Contains(x.RiskId)).ToList();
                var engagementBranchDetails = _adatDBContext.EngagementBranchDetails.Where(k => k.EngagementCode == RequestDto.engCode);
                var engagementApSt = _adatDBContext.EngagementApSts.Where(x => x.EngCode == RequestDto.engCode && x.ItemId == RequestDto.itemId && x.ItemCategory == RequestDto.itemCategory).ToList();
                int engSTRiskStatus = Constants.NotStarted;
                var engagementRiskDetails = _adatDBContext.EngagementRiskDetails.Where(x => x.EngCode == RequestDto.engCode && x.ItemId == RequestDto.itemId && x.ItemCategory.ToLower() == RequestDto.itemCategory.ToLower()).ToList();

                foreach (var risk in EngagementRisk)
                {
                    var RiskBranchIds = engagementMappingRiskBranches.Where(e => e.RiskId == risk.RiskId).Select(e => e.BranchId).ToList();
                    var ApStByRisk = engagementApSt.Where(x => x.RiskId == risk.RiskId).ToList();
                    if (ApStByRisk.All(x => x.Status == Constants.NotStarted || x.Status == null))
                        engSTRiskStatus= Constants.NotStarted;
                    else if (ApStByRisk.All(x => x.Status == Constants.Assign || x.Status == Constants.NotApplicable))
                        engSTRiskStatus= Constants.Completed;
                    else
                        engSTRiskStatus= Constants.Inprogress;

                    stRiskDto.stRiskDetails.Add(new ApaStRiskDetails
                    {
                        riskId = risk.RiskId,
                        riskDescription = risk.RiskDescription,
                        isRiskFraud = engagementRiskDetails.FirstOrDefault(c => c.RiskId == risk.RiskId)?.IsRiskFraud ?? false,
                        status = engSTRiskStatus,
                        fsLevelAssignedSectionDtos = fsLevelAssignedToSections.Where(k => k.RiskId == risk.RiskId).Select(k =>
                                             new FsLevelAssignedSectionDto { ItemId = k.ItemId, ItemName = k.ItemName }).ToList(),
                        engRiskAssertionsDtos = engAssertionMapping.Where(a => a.RiskId == risk.RiskId).Select(a => new EngRiskAssertionsDto
                        {
                            Id = a.Id,
                            ClassificationId = a.ClassificationId,
                            AssertionId = a.AssertionId,
                            AssertionName = masterAssertions.FirstOrDefault(ma => ma.AssertionId == a.AssertionId)?.AssertionName,
                            ClassificationName = masterClassifications.FirstOrDefault(k => k.Id == a.ClassificationId)?.Classification,
                        }).ToList(),
                        engRiskBranchMappingDtos = engagementBranchDetails.Where(a => RiskBranchIds.Contains(a.Id)).Select(b => new EngBranchDto
                        {
                            BranchId = b.Id,
                            BranchLocation = b.BranchLocation
                        }).ToList()
                    });
                }
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = stRiskDto;
            }
            catch (Exception Ex)
            {
                _aPIErrorHelper.CreateErrorLogs(Ex.Message, Ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, Ex.Message);
            }
            return response;
        }

        public APIResponseDTO<EngagementStDetailWithRiskResponseDto> CreateOrUpdateEngAPST(UpdateEngApSTRequest request)
        {
            var apiresponse = new APIResponseDTO<EngagementStDetailWithRiskResponseDto>();
            try
            {
                var engApStDetail = _adatDBContext.EngagementApStDetails.FirstOrDefault(a => a.EngCode == request.EngCode && a.RiskId == request.RiskId
                    && a.Stid == request.stId);
                if (engApStDetail == null)
                {
                    engApStDetail = new EngagementApStDetail();
                    engApStDetail.Stdescription = request.stDescription;
                    engApStDetail.ItemId = request.ItemId;
                    engApStDetail.ItemCategory = request.ItemCategory;
                    engApStDetail.Stid = request.stId;
                    engApStDetail.RiskId = request.RiskId;
                    engApStDetail.EngCode = request.EngCode;
                    engApStDetail.CreatedTimeStamp = DateTime.UtcNow;
                    engApStDetail.CreatedUserId = request.userId;

                }
                else
                {
                    engApStDetail.Stdescription = request.stDescription;
                    engApStDetail.LastModifiedUserId = request.userId;
                    engApStDetail.LastModifiedTimeStamp = DateTime.UtcNow;
                }
                bool isAllIPECompleted = false;

                if (request.engAPIPERequests != null && request.engAPIPERequests.Any())
                    isAllIPECompleted = request.engAPIPERequests.Any(ipe => ipe.Status != Constants.NotStarted) && request.engAPIPERequests.All(iuc => iuc.Status != Constants.NotApplicable);
               
                if (_adatDBContext.EngagementApIpes.Where(k => k.EngCode == engApStDetail.EngCode && k.Stid == engApStDetail.Stid).ToList().All(x => (x.Status == Constants.NotApplicable || x.Status == Constants.Assign) && isAllIPECompleted))
                        engApStDetail.Status = Constants.Completed;
                else
                    engApStDetail.Status = Constants.Inprogress;
               
                engApStDetail.Origin = FindOrigin(engApStDetail.EngCode, engApStDetail.Stid);
                _adatDBContext.EngagementApStDetails.Update(engApStDetail).Property(p => p.Id).IsModified = false;
                _adatDBContext.SaveChanges();

                //update APST status as inprogress
                var apST = _adatDBContext.EngagementApSts.FirstOrDefault(x => x.EngCode == request.EngCode && x.ItemId == request.ItemId && x.RiskId == request.RiskId && x.Stid == request.stId && x.ItemCategory.ToLower() == request.ItemCategory.ToLower());
                if (apST != null)
                {
                    apST.Status = Constants.Inprogress;
                    _adatDBContext.EngagementApSts.Update(apST).Property(p => p.Id).IsModified = false;
                }
                var engIPEDetails = _adatDBContext.EngagementApIpedetails.Where(k => k.EngCode == engApStDetail.EngCode).ToList();
                var engIpE = _adatDBContext.EngagementApIpes.Where(x => x.EngCode == engApStDetail.EngCode).ToList();
                List<EngagementApIpedetail> engagementIpeDetailstoAdd = new List<EngagementApIpedetail>();
                List<EngagementApIpedetail> engagementIpeDetailstoUpdate = new List<EngagementApIpedetail>();
                List<EngagementApIpe> engagementApIps = new List<EngagementApIpe>();

                foreach (var ipeDetail in request.engAPIPERequests)
                {
                    var engApIPEDetailById = engIPEDetails.FirstOrDefault(k => k.Ipeid == ipeDetail.IPEId);

                    if (engApIPEDetailById == null)
                    {
                        engApIPEDetailById = AutoMapping.Mapper.Map<EngagementApIpedetail>(ipeDetail);
                        engApIPEDetailById.EngCode = engApStDetail.EngCode;
                        engApIPEDetailById.ItemId = engApStDetail.ItemId;
                        engApIPEDetailById.ItemCategory = engApStDetail.ItemCategory;
                        engApIPEDetailById.CreatedUserId = request.userId;
                        engApIPEDetailById.CreatedTimeStamp = DateTime.Now;
                        engApIPEDetailById.Origin = FindOrigin(engApStDetail.EngCode, ipeDetail.IPEId); engApIPEDetailById.Ipesource = ipeDetail.IPESource;
                        engApIPEDetailById.Ipedescription = ipeDetail.IPEDescription;
                        engagementIpeDetailstoAdd.Add(engApIPEDetailById);
                    }
                    else
                    {
                        engApIPEDetailById.Ipedescription = ipeDetail.IPEDescription;
                        engApIPEDetailById.Ipesource = ipeDetail.IPESource;
                        engApIPEDetailById.LastModifiedUserId = request.userId;
                        engApIPEDetailById.LastModifiedTimeStamp = DateTime.UtcNow;
                        var engagementApIpByIpId = engIpE.FirstOrDefault(x => x.Ipeid == ipeDetail.IPEId && x.Stid==request.stId);

                        if (engagementApIpByIpId != null)
                        {
                            engagementApIpByIpId.Status = ipeDetail.Status;
                            engagementApIpByIpId.LastModifiedUserId = request.userId;
                            engagementApIpByIpId.LastModifiedTimeStamp = DateTime.UtcNow;
                            engagementApIps.Add(engagementApIpByIpId);
                        }
                        engagementIpeDetailstoUpdate.Add(engApIPEDetailById);
                    }
                }
                _adatDBContext.EngagementApIpedetails.AddRange(engagementIpeDetailstoAdd);
                _adatDBContext.EngagementApIpedetails.UpdateRange(engagementIpeDetailstoUpdate);
                _adatDBContext.EngagementApIpes.UpdateRange(engagementApIps);
                _adatDBContext.SaveChanges();

                setOverAllStatus(engApStDetail.EngCode, request.userId,
                engApStDetail.ItemId, engApStDetail.ItemCategory, Constants.APA, Constants.UIInProgress);
                setOverAllStatus(engApStDetail.EngCode, request.userId,
                engApStDetail.ItemId, engApStDetail.ItemCategory, Constants.APAST, Constants.UIInProgress);


                apiresponse = GetEngagementApStWithIpeDetails(engApStDetail.EngCode, engApStDetail.ItemId, engApStDetail.ItemCategory, engApStDetail.RiskId);
                apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.SuccessCode, Constants.EngRisk_Upd_APST_Success, null);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                apiresponse = _commonService.FrameSuccessOrBadRequestAPIResponse(apiresponse, Constants.InternalServerErrorCode, null, ex.Message);

            }
            return apiresponse;
        }

        public APIResponseDTO<EngagementStDetailWithRiskResponseDto> GetEngagementApStWithIpeDetails(string EngCode, string ItemId, string ItemCategory, string RiskId)
        {
            var Response = new APIResponseDTO<EngagementStDetailWithRiskResponseDto>();
            try
            {
                var EngagementStDetailWithRiskResponse = new EngagementStDetailWithRiskResponseDto();
                EngagementStDetailWithRiskResponse.EngStDetailByRiskResponseDtos = new EngStDetailByRiskResponseDto();
                var RiskDetail = _adatDBContext.EngagementRiskDetails.FirstOrDefault(d => d.EngCode == EngCode && d.ItemCategory.ToLower() == ItemCategory.ToLower() && d.RiskId == RiskId);
                var FSLevelAssignedToSections = _adatDBContext.EngagementRisks.Where(k => k.EngCode == EngCode && k.ItemCategory.ToLower() == ItemCategory.ToLower() && k.RiskId == RiskId).ToList();
                var EngAssertionMapping = _adatDBContext.EngagementAssertionMappings.Where(am => am.RiskId == RiskId && am.EngCode == EngCode && am.ItemCategory.ToLower() == ItemCategory.ToLower() && am.ItemId == ItemId).ToList();
                var MasterAssertions = _adatDBContext.MasterAssertions.ToList();
                var MasterClassifications = _adatDBContext.MasterClassifications.ToList();
                var EngagementMappingRiskBranches = _adatDBContext.EngagementMappingRiskBranches.Where(x => x.EngCode == EngCode && x.RiskId == RiskId).ToList();
                var EngagementBranchDetails = _adatDBContext.EngagementBranchDetails.Where(k => k.EngagementCode == EngCode);
                var MasterSts = _adatDBContext.MasterSts.ToList();
                var MasterIps = _adatDBContext.MasterIpes.ToList();
                var RiskBranchId = EngagementMappingRiskBranches.Where(e => e.RiskId == RiskId).Select(e => e.BranchId).ToList();
                var FsLevelAssignedSectionDtos = FSLevelAssignedToSections.Where(k => k.RiskId == RiskId).Select(k =>
                                         new FsLevelAssignedSectionDto { ItemId = k.ItemId, ItemName = k.ItemName }).ToList();

                var EngRiskAssertionsDtos = EngAssertionMapping.Where(a => a.RiskId == RiskId).Select(a => new EngRiskAssertionsDto
                {
                    Id = a.Id,
                    ClassificationId = a.ClassificationId,
                    AssertionId = a.AssertionId,
                    AssertionName = MasterAssertions.FirstOrDefault(ma => ma.AssertionId == a.AssertionId)?.AssertionName,
                    ClassificationName = MasterClassifications.FirstOrDefault(k => k.Id == a.ClassificationId)?.Classification,
                }).ToList();
                var EngRiskBranchMappingDtos = EngagementBranchDetails.Where(a => RiskBranchId.Contains(a.Id)).Select(b => new EngBranchDto
                {
                    BranchId = b.Id,
                    BranchLocation = b.BranchLocation
                }).ToList();
                var EngApSts = _adatDBContext.EngagementApSts.Where(x => x.ItemId == ItemId && x.ItemCategory.ToLower() == ItemCategory.ToLower() && x.RiskId == RiskId && x.EngCode == EngCode).ToList();
                var EngApStDetails = _adatDBContext.EngagementApStDetails.Where(x => x.EngCode == EngCode && x.RiskId == RiskId).ToList();
                var Ipes = _adatDBContext.EngagementApIpes.Where(x => x.EngCode == EngCode).ToList();
                var IpeDetails = _adatDBContext.EngagementApIpedetails.Where(x => x.EngCode == EngCode && x.ItemCategory.ToLower() == ItemCategory.ToLower() && x.ItemId == ItemId).ToList();
                var EngApStResponseDtos = new List<EngApStResponseDto>();
                if (EngApSts != null)
                {
                    foreach (var StItem in EngApSts)
                    {
                        var NewApSt = new EngApStResponseDto();
                        NewApSt.Id = StItem.Id;
                        NewApSt.STId = StItem.Stid;
                        NewApSt.RiskId = RiskId;
                        NewApSt.Origin = EngApStDetails.FirstOrDefault(x => x.Stid == StItem.Stid)?.Origin;
                        NewApSt.status = EngApSts.FirstOrDefault(x => x.Stid == StItem.Stid)?.Status == null ? Constants.NotStarted : EngApSts.FirstOrDefault(x => x.Stid == StItem.Stid)?.Status;
                        NewApSt.STDescription = EngApStDetails.FirstOrDefault(x => x.Stid == StItem.Stid)?.Stdescription ?? MasterSts.FirstOrDefault(k => k.Stid == StItem.Stid)?.Stdescription ?? "";
                        var IPEDetailsByStid = Ipes.Where(k => k.Stid == StItem.Stid && k.EngCode == StItem.EngCode).ToList();
                        if (IPEDetailsByStid != null)
                        {
                            var IpeResponse = new List<EngApIpeResponseDto>();
                            foreach (var IPEItem in IPEDetailsByStid)
                            {
                                var NewIPE = new EngApIpeResponseDto();
                                NewIPE.IpeDescription = IpeDetails.FirstOrDefault(x => x.Ipeid == IPEItem.Ipeid)?.Ipedescription ?? MasterIps.FirstOrDefault(x => x.Ipeid == IPEItem.Ipeid)?.Ipedescription ?? "";
                                NewIPE.IpeSource = IpeDetails.FirstOrDefault(x => x.Ipeid == IPEItem.Ipeid)?.Ipesource;
                                NewIPE.Origin = IpeDetails.FirstOrDefault(x => x.Ipeid == IPEItem.Ipeid)?.Origin;
                                NewIPE.IsEditable = EngApSts.FirstOrDefault(x => x.Stid == StItem.Stid)?.Status == null ? true : ((EngApSts.FirstOrDefault(x => x.Stid == StItem.Stid)?.ItemId == ItemId && EngApSts.FirstOrDefault(x => x.Stid == StItem.Stid)?.ItemCategory.ToLower() == ItemCategory.ToLower())) ? true : false;
                                NewIPE.IpeId = IPEItem.Ipeid;
                                NewIPE.status = IPEItem.Status == null ? Constants.NotStarted : IPEItem.Status;
                                IpeResponse.Add(NewIPE);
                            }
                            NewApSt.EngApIpeResponseDtos = new List<EngApIpeResponseDto>();
                            NewApSt.EngApIpeResponseDtos.AddRange(IpeResponse);
                        }
                        bool allIpeComplete = true;
                        if (NewApSt.EngApIpeResponseDtos != null && NewApSt.EngApIpeResponseDtos.Count > 0)
                        {
                            foreach (var iuc in NewApSt.EngApIpeResponseDtos)
                            {
                                if (iuc.status != Constants.NotApplicable || iuc.status != Constants.Assign)
                                {
                                    allIpeComplete = false;
                                    break;
                                }
                            }
                        }
                        EngApStResponseDtos.Add(NewApSt);
                    }
                }
                EngagementStDetailWithRiskResponse.EngStDetailByRiskResponseDtos = new EngStDetailByRiskResponseDto();
                EngagementStDetailWithRiskResponse.EngStDetailByRiskResponseDtos.FsLevelAssignedSectionDtos = new List<FsLevelAssignedSectionDto>();
                EngagementStDetailWithRiskResponse.EngStDetailByRiskResponseDtos.FsLevelAssignedSectionDtos = FsLevelAssignedSectionDtos;
                EngagementStDetailWithRiskResponse.EngStDetailByRiskResponseDtos.EngRiskAssertionsDtos = new List<EngRiskAssertionsDto>();
                EngagementStDetailWithRiskResponse.EngStDetailByRiskResponseDtos.EngRiskAssertionsDtos = EngRiskAssertionsDtos;
                EngagementStDetailWithRiskResponse.EngStDetailByRiskResponseDtos.EngRiskBranchMappingDtos = new List<EngBranchDto>();
                EngagementStDetailWithRiskResponse.EngStDetailByRiskResponseDtos.EngRiskBranchMappingDtos = EngRiskBranchMappingDtos;
                EngagementStDetailWithRiskResponse.EngStDetailByRiskResponseDtos.RiskId = RiskDetail?.RiskId;
                EngagementStDetailWithRiskResponse.EngStDetailByRiskResponseDtos.RiskDescription = RiskDetail?.RiskDescription;
                EngagementStDetailWithRiskResponse.EngStDetailByRiskResponseDtos.IsRiskFraud = RiskDetail?.IsRiskFraud;

                //             EngagementStDetailWithRiskResponse.EngStDetailByRiskResponseDtos.IsWorkPaperExists = _adatDBContext.EngagementWorkPaperAttachments.Any(x => x.EngCode == Engcode && x.ControlId == CtrlId
                //&& x.RiskProcess.ToLower() == Constants.APA.ToLower());

                EngagementStDetailWithRiskResponse.EngStDetailByRiskResponseDtos.IsWorkPaperExists = _adatDBContext.EngagementWorkPaperAttachments.Any(x => x.EngCode == EngCode
   && x.RiskProcess.ToLower() == Constants.APA.ToLower());
                EngagementStDetailWithRiskResponse.EngStDetailByRiskResponseDtos.EngApStResponseDtos = new List<EngApStResponseDto>();
                EngagementStDetailWithRiskResponse.EngStDetailByRiskResponseDtos.EngApStResponseDtos = EngApStResponseDtos;
                Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.SuccessCode, null, null);
                Response.Result = EngagementStDetailWithRiskResponse;


            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Response = _commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.InternalServerErrorCode, null, ex.Message);

            }
            return Response;
        }
        public APIResponseDTO<StWithIPEResponse> GetEngIPEDetailsByST(string EngCode, string ItemId, string ItemCategory, string RiskId, string StID)
        {
            var ApiResponse = new APIResponseDTO<StWithIPEResponse>();
            try
            {
                StWithIPEResponse response = new StWithIPEResponse();
                var EngAPSt = _adatDBContext.EngagementApSts.FirstOrDefault(c => c.EngCode == EngCode && c.ItemId == ItemId &&
                c.ItemCategory.ToLower() == ItemCategory.ToLower() && c.RiskId == RiskId && c.Stid == StID);
                var EngAPStDetails = _adatDBContext.EngagementApStDetails.FirstOrDefault(c => c.EngCode == EngCode && c.ItemId == ItemId &&
                c.ItemCategory.ToLower() == ItemCategory.ToLower() && c.RiskId == RiskId && c.Stid == StID);
                if (EngAPSt != null)
                {
                    response.STWithIPEDto = new STWithIPEDto
                    {
                        EngCode = EngCode,
                        ItemId = ItemId,
                        ItemCategory = ItemCategory,
                        RiskId = RiskId,
                        STId = EngAPSt.Stid,
                        Id = EngAPSt.Id,
                        STDescription = EngAPStDetails?.Stdescription ?? _adatDBContext.MasterSts.Where(k => k.Stid == StID).FirstOrDefault()?.Stdescription ?? "",
                        Origin = EngAPStDetails?.Origin ?? "",
                        Status = EngAPSt.Status == null ? Constants.NotStarted : EngAPSt.Status,
                        EngApIpeResponseDtos = new List<EngApIpeResponseDto>(),
                        // IsEditable = EngApSTdetails == null ? true : ((EngApSTdetails?.ItemId == ItemId && EngApSTdetails?.ItemCategory.ToLower() == ItemCategory.ToLower())) ? true : false
                    };


                    var EngIpes = _adatDBContext.EngagementApIpes.Where(k => k.EngCode == EngCode && k.Stid == StID).ToList();
                    if (EngIpes != null && EngIpes.Count > 0)
                    {
                        var EngIPEDetails = _adatDBContext.EngagementApIpedetails.Where(k => k.EngCode == EngCode).ToList();
                        var MasterIPE = _adatDBContext.MasterIpes.ToList();
                        foreach (var ipe in EngIpes)
                        {
                            var EngIUCDetail = EngIPEDetails.Where(k => k.Ipeid == ipe.Ipeid).FirstOrDefault();
                            response.STWithIPEDto.EngApIpeResponseDtos.Add(new EngApIpeResponseDto
                            {
                                IpeId = ipe.Ipeid,
                                IpeDescription = EngIUCDetail != null ? EngIUCDetail.Ipedescription : MasterIPE.Where(k => k.Ipeid == ipe.Ipeid).FirstOrDefault()?.Ipedescription ?? "",
                                IpeSource = EngIUCDetail?.Ipesource,
                                Origin = EngIUCDetail?.Origin,
                                status = ipe.Status == null ? Constants.NotStarted : ipe.Status,
                                IsEditable = (EngIUCDetail == null || (EngIUCDetail.ItemId == ItemId && EngIUCDetail.ItemCategory.ToLower() == ItemCategory.ToLower())) ? true : false
                            });
                        }
                    }
                }

                ApiResponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(ApiResponse, Constants.SuccessCode, null, null);
                ApiResponse.Result = response;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                ApiResponse = _commonService.FrameSuccessOrBadRequestAPIResponse(ApiResponse, Constants.InternalServerErrorCode, null, ex.Message);


            }
            return ApiResponse;
        }

        public APIResponseDTO<string> SubmitAPA(string Engcode, string ItemId, string ItemCategory, string UserId, int Status)
        {
            var response = new APIResponseDTO<string>();
            try
            {
                setOverAllStatus(Engcode, UserId, ItemId, ItemCategory, Constants.APA, Status);//current status can be submit /sendback
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, Constants.EngRisk_SubmitAPA_Succ);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);

            }
            return response;

        }

        public APIResponseDTO<List<MasterDesignAndImplProcedure>> getMasterDesignAndImplProcedures()
        {
            var response = new APIResponseDTO<List<MasterDesignAndImplProcedure>>();

            try
            {
                List<MasterDesignAndImplProcedure> masterDesAndImplProcedures =
                    _adatDBContext.MasterDesignAndImplProcedures.ToList();

                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = masterDesAndImplProcedures;
            }
            catch (Exception Ex)
            {
                _aPIErrorHelper.CreateErrorLogs(Ex.Message, Ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, Ex.Message);
            }
            return response;
        }
        public APIResponseDTO<EngagementOeResponseDto> GetEngagementOEs(GetEngagementOEReqDto requestDto)
        {
            var Apiresponse = new APIResponseDTO<EngagementOeResponseDto>();
            var EngApOeResp = new EngagementOeResponseDto();
            EngApOeResp.Overallstatus = GetEngRiskStatus(requestDto.EngCode, requestDto.ItemId, requestDto.ItemCategory, requestDto.RiskProcess);
            EngApOeResp.CanEnableSubmit = _adatDBContext.EngagementOetDetails.Where(c => c.ItemId == requestDto.ItemId && c.ItemCategory == requestDto.ItemCategory && c.EngCode == requestDto.EngCode).All(x => x.Status == Constants.Completed); ;
            EngApOeResp.EngagementOeDtos = new List<EngOeResponseDto>();
            var Controls = _adatDBContext.MasterControls.ToList();
            var EngagementControlDetails = _adatDBContext.EngagementControlDetails.Where(x => x.ItemId == requestDto.ItemId && x.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower() && x.EngCode == requestDto.EngCode).ToList();
            var Oes = _adatDBContext.MasterOes.ToList();
            try
            {
                var EngagementRiskStatuses = _adatDBContext.EngagementRiskStatuses.Where(x => x.EngCode == requestDto.EngCode && x.ItemId == requestDto.ItemId && x.ItemCategory.ToLower() == requestDto.ItemCategory.ToLower() && x.RiskProcess.ToLower() == requestDto.RiskProcess.ToLower()).FirstOrDefault();
                if (EngagementRiskStatuses != null)
                {
                    if (EngagementRiskStatuses.Status == Constants.IP || EngagementRiskStatuses.Status == Constants.IPAR)
                    {
                        EngApOeResp.TotalStatus = Constants.IP;
                    }
                    else
                    {
                        EngApOeResp.TotalStatus = EngagementRiskStatuses.Status;
                    }
                }

                RiskPermissionDto riskPermissionDto = CheckEngRolewithStatus(requestDto.EngCode, requestDto.ItemId, requestDto.ItemCategory, requestDto.userId, requestDto.RiskProcess);
                EngApOeResp.canView = riskPermissionDto.canView;
                EngApOeResp.canEdit = riskPermissionDto.canEdit;
                EngApOeResp.canEditReview = riskPermissionDto.canEditReview;
                EngApOeResp.roleId = riskPermissionDto.role;
                EngApOeResp.IsLastReviewer = riskPermissionDto.isLastReviewer;

                EngApOeResp.EngagementOeDtos = _adatDBContext.EngagementOetDetails.Where(c => c.ItemId == requestDto.ItemId && c.ItemCategory == requestDto.ItemCategory && c.EngCode == requestDto.EngCode).Select(x => new EngOeResponseDto
                {
                    ControlId = x.ControlId,
                    OeId = x.OeId,
                    Status = x.Status,
                    Id = x.Id

                }).ToList();
                foreach (var Apoe in EngApOeResp.EngagementOeDtos)
                {
                    Apoe.ControlDescription = Apoe.ControlId.EndsWith("C") ? EngagementControlDetails.Where(k => k.ControlId == Apoe.ControlId).FirstOrDefault().ControlDescription
                    :
                    Controls.FirstOrDefault(c => c.ControlId == Apoe.ControlId).ControlDescription;
                    Apoe.OeDescription = Oes.Where(c => c.OeId == Apoe.OeId).FirstOrDefault().OeDescription;
                }

                Apiresponse = this._commonService.FrameSuccessOrBadRequestAPIResponse(Apiresponse, Constants.SuccessCode, null, null);
                Apiresponse.Result = EngApOeResp;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Apiresponse;
        }

        public APIResponseDTO<EngagementOeDetailsByCtrl> GetEngOeDetailsByControl(GetEngagementOEDetailsReqDto ReqDto)
        {
            var Response = new APIResponseDTO<EngagementOeDetailsByCtrl>();
            var EngApOeDetailsByCtrl = new EngagementOeDetailsByCtrl();
            var MasterAssertions = _adatDBContext.MasterAssertions.ToList();
            var MasterClassifications = _adatDBContext.MasterClassifications.ToList();
            var EngagementBranchDetails = _adatDBContext.EngagementBranchDetails.Where(k => k.EngagementCode == ReqDto.EngCode);

            try
            {
                var ControlDetails = _adatDBContext.EngagementControlDetails.Where(x => x.EngCode == ReqDto.EngCode && x.ItemId == ReqDto.ItemId && x.ItemCategory.ToLower() == ReqDto.ItemCategory.ToLower() && x.ControlId == ReqDto.ControlId).FirstOrDefault();
                if (ControlDetails != null)
                {
                    var FSLevelAssignedToSections = _adatDBContext.EngagementRisks.Where(k => k.EngCode == ReqDto.EngCode && k.ItemCategory.ToLower() == ReqDto.ItemCategory.ToLower() && k.RiskId == ControlDetails.RiskId).ToList();
                    var EngAssertionMapping = _adatDBContext.EngagementAssertionMappings.Where(am => am.RiskId == ControlDetails.RiskId && am.EngCode == ReqDto.EngCode && am.ItemCategory.ToLower() == ReqDto.ItemCategory.ToLower() && am.ItemId == ReqDto.ItemId).ToList();
                    var EngagementMappingRiskBranches = _adatDBContext.EngagementMappingRiskBranches.Where(x => x.EngCode == ReqDto.EngCode && x.RiskId == ControlDetails.RiskId).ToList();

                    EngApOeDetailsByCtrl.ControlID = ControlDetails.ControlId;
                    EngApOeDetailsByCtrl.ControlDescription = ControlDetails.ControlDescription;
                    EngApOeDetailsByCtrl.ITSystem = ControlDetails.Itsystem;
                    EngApOeDetailsByCtrl.ControlOwner = ControlDetails.ControlOwner;
                    EngApOeDetailsByCtrl.ControlFrequency = ControlDetails.ControlFrequency;
                    var RiskDetails = _adatDBContext.EngagementRiskDetails.Where(x => x.RiskId == ControlDetails.RiskId && x.ItemId == ReqDto.ItemId && x.ItemCategory == ReqDto.ItemCategory && x.EngCode == ReqDto.EngCode).FirstOrDefault();
                    if (RiskDetails != null)
                    {
                        EngApOeDetailsByCtrl.RiskId = RiskDetails.RiskId;
                        EngApOeDetailsByCtrl.RiskDescription = RiskDetails.RiskDescription;
                        EngApOeDetailsByCtrl.IsRiskFraud = RiskDetails.IsRiskFraud;
                        var RiskBranchIds = EngagementMappingRiskBranches.Where(e => e.RiskId == ControlDetails.RiskId).Select(e => e.BranchId).ToList();
                        EngApOeDetailsByCtrl.FsLevelAssignedSectionDtos = FSLevelAssignedToSections.Where(k => k.RiskId == ControlDetails.RiskId).Select(k =>
                                                new FsLevelAssignedSectionDto { ItemId = k.ItemId, ItemName = k.ItemName }).ToList();
                        EngApOeDetailsByCtrl.EngRiskAssertionsDtos = EngAssertionMapping.Where(a => a.RiskId == ControlDetails.RiskId).Select(a => new EngRiskAssertionsDto
                        {
                            Id = a.Id,
                            ClassificationId = a.ClassificationId,
                            AssertionId = a.AssertionId,
                            AssertionName = MasterAssertions.Where(ma => ma.AssertionId == a.AssertionId).FirstOrDefault()?.AssertionName,
                            ClassificationName = MasterClassifications.Where(k => k.Id == a.ClassificationId).FirstOrDefault()?.Classification,
                        }).ToList();
                        EngApOeDetailsByCtrl.EngRiskBranchMappingDtos = EngagementBranchDetails.Where(a => RiskBranchIds.Contains(a.Id)).Select(b => new EngBranchDto
                        {
                            BranchId = b.Id,
                            BranchLocation = b.BranchLocation
                        }).ToList();
                        var DiDetails = _adatDBContext.EngagementDis.Where(x => x.RiskId == RiskDetails.RiskId && x.CtrlId == ReqDto.ControlId && x.ItemId == ReqDto.ItemId && x.ItemCategory == ReqDto.ItemCategory && x.EngCode == ReqDto.EngCode).FirstOrDefault();
                        if (DiDetails != null)
                        {
                            EngApOeDetailsByCtrl.ImplementationTesting = DiDetails.ImplTestingConc;
                            EngApOeDetailsByCtrl.DesignTesting = DiDetails.DesTestingConc;
                            EngApOeDetailsByCtrl.RiskAssociateWithControl = DiDetails.RiskAssociateWithControl;

                        }
                        var EngOe = _adatDBContext.EngagementOetDetails.Where(x => x.EngCode == ReqDto.EngCode && x.ItemId == ReqDto.ItemId && x.ItemCategory.ToLower() == ReqDto.ItemCategory.ToLower() && x.ControlId == ReqDto.ControlId).FirstOrDefault();
                        if (EngOe != null)
                        {
                            EngApOeDetailsByCtrl.Status = EngOe.Status;
                            EngApOeDetailsByCtrl.EngOEId = EngOe.Id;
                            EngApOeDetailsByCtrl.Conclusion = EngOe?.Conclusion;
                            EngApOeDetailsByCtrl.Attachment = EngOe?.Attachment;
                        }
                        var EngApOeDetails = _adatDBContext.EngagementApOeDetails.Where(x => x.EngCode == ReqDto.EngCode && x.ItemId == ReqDto.ItemId && x.ItemCategory.ToLower() == ReqDto.ItemCategory.ToLower() && x.ControlId == ReqDto.ControlId).FirstOrDefault();
                        if (EngApOeDetails != null)
                        {
                            EngApOeDetailsByCtrl.OeDescription = EngApOeDetails.Oedescription;
                            EngApOeDetailsByCtrl.Nature = EngApOeDetails.Nature;
                            EngApOeDetailsByCtrl.Timing = EngApOeDetails.Timing;
                            EngApOeDetailsByCtrl.Extent = EngApOeDetails.Extent;
                            EngApOeDetailsByCtrl.Origin = EngApOeDetails.Origin;
                        }
                        EngApOeDetailsByCtrl.IsWorkPaperExists = _adatDBContext.EngagementWorkPaperAttachments.Any(x => x.EngCode == ReqDto.EngCode && x.ControlId == ReqDto.ControlId
   && x.RiskProcess.ToLower() == Constants.OET.ToLower());
                    }
                }
                Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.SuccessCode, null, null);
                Response.Result = EngApOeDetailsByCtrl;

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Response;
        }
        public APIResponseDTO<UpdateEngOEResponseDto> UpdateEngOE(UpdateEngOERequestDto request)
        {
            //Id should be EngOEId given in Get API
            var Response = new APIResponseDTO<UpdateEngOEResponseDto>();
            try
            {
                if (request.Conclusion != null || (request.attachment != null && request.attachment != string.Empty))
                {
                    var EngOet = _adatDBContext.EngagementOetDetails.Where(x => x.Id == request.Id).FirstOrDefault();
                    if (EngOet != null)
                    {
                        EngOet.LastModifiedUserId = request.userId;
                        EngOet.LastModifiedTimeStamp = DateTime.Now;
                        EngOet.Attachment = request.attachment;
                        EngOet.Conclusion = request.Conclusion;
                        _adatDBContext.EngagementOetDetails.Update(EngOet);
                        _adatDBContext.SaveChanges();

                        if (request.Conclusion != null)
                            EngOet.Status = Constants.Completed;

                        setOverAllStatus(EngOet.EngCode, request.userId,
                       EngOet.ItemId, EngOet.ItemCategory, Constants.OET, Constants.UIInProgress);

                        Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.SuccessCode, Constants.EngRisk_Upd_OE_Success, null);
                        Response.Result = AutoMapping.Mapper.Map<UpdateEngOEResponseDto>(EngOet);
                    }
                    else
                    {
                        Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.SuccessCode, Constants.EngRisk_Upd_OE_Success, null);
                    }
                }
                else
                {
                    Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.SuccessCode, Constants.EngRisk_Upd_OE_Fail, null);
                }

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.InternalServerErrorCode, Constants.EngRisk_Upd_OE_Fail, null);
            }
            return Response;
        }

        public APIResponseDTO<string> SubmitOE(string Engcode, string ItemId, string ItemCategory, string UserId, int Status)
        {
            var response = new APIResponseDTO<string>();
            try
            {
                setOverAllStatus(Engcode, UserId, ItemId, ItemCategory, Constants.OET, Status);//current status can be submit /sendback

                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, Constants.EngRisk_SubmitOE_Succ);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);

            }
            return response;

        }
        public APIResponseDTO<STRiskDto> GetEngSTDetailsWithRisk(string EngCode, string ItemId, string ItemCategory, string UserId, string RiskProcess)
        {
            var response = new APIResponseDTO<STRiskDto>();
            try
            {
                RiskPermissionDto riskPermissionDto = CheckEngRolewithStatus(EngCode, ItemId, ItemCategory, UserId, Constants.STA);
                STRiskDto stRiskDto = new STRiskDto
                {
                    EngCode = EngCode,
                    ItemId = ItemId,
                    ItemCategory = ItemCategory,
                    EngSTRiskDetails = new List<EngagementSTRiskDetails>(),
                    canView = riskPermissionDto.canView,
                    CanEnableSubmit = _adatDBContext.EngagementStdetails.Where(c => c.ItemId == ItemId && c.ItemCategory == ItemCategory && c.EngCode == EngCode).All(x => x.Status == Constants.Completed),
                    Overallstatus = GetEngRiskStatus(EngCode, ItemId, ItemCategory, RiskProcess),
                    canEdit = riskPermissionDto.canEdit,
                    canEditReview = riskPermissionDto.canEditReview,
                    roleId = riskPermissionDto.role,
                    IsLastReviewer = riskPermissionDto.isLastReviewer,
                    IsWorkPaperExists = _adatDBContext.EngagementWorkPaperAttachments.Any(x => x.EngCode == EngCode
   && x.RiskProcess.ToLower() == Constants.STA.ToLower())
                };

                var engagementRiskStatuses = _adatDBContext.EngagementRiskStatuses.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && x.ItemCategory.ToLower() == ItemCategory.ToLower() && x.RiskProcess.ToLower() == RiskProcess.ToLower()).FirstOrDefault();
                if (engagementRiskStatuses != null)
                    if (engagementRiskStatuses.Status == Constants.IP || engagementRiskStatuses.Status == Constants.IPAR)
                        stRiskDto.TotalStatus = Constants.IP;
                    else
                        stRiskDto.TotalStatus = engagementRiskStatuses.Status;

                var riskDetails = _adatDBContext.EngagementRisks.Where(d => d.EngCode == EngCode && d.Rommflag.HasValue && d.Rommflag.Value && d.ItemId == ItemId && d.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();
                var engStDetails = _adatDBContext.EngagementStdetails.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && x.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();
                var riskIds = engStDetails.Select(k => k.RiskId).ToList();
                var fsLevelAssignedToSections = _adatDBContext.EngagementRisks.Where(k => k.EngCode == EngCode && k.ItemCategory.ToLower() == ItemCategory.ToLower() && riskIds.Contains(k.RiskId)).ToList();
                var engAssertionMapping = _adatDBContext.EngagementAssertionMappings.Where(am => riskIds.Contains(am.RiskId ?? "") && am.EngCode == EngCode && am.ItemCategory.ToLower() == ItemCategory.ToLower() && am.ItemId == ItemId).ToList();
                var masterAssertions = _adatDBContext.MasterAssertions.ToList();
                var masterClassifications = _adatDBContext.MasterClassifications.ToList();
                var engagementMappingRiskBranches = _adatDBContext.EngagementMappingRiskBranches.Where(x => x.EngCode == EngCode && riskIds.Contains(x.RiskId)).ToList();
                var engagementBranchDetails = _adatDBContext.EngagementBranchDetails.Where(k => k.EngagementCode == EngCode);
                var engagementRiskDetails = _adatDBContext.EngagementRiskDetails.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && x.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();
                if (engStDetails != null && engStDetails.Any())
                {
                    foreach (var STItem in engStDetails)
                    {
                        var RiskDetailBySt = riskDetails.FirstOrDefault(x => x.RiskId == STItem.RiskId);
                        var RiskBranchIds = engagementMappingRiskBranches.Where(e => e.RiskId == STItem.RiskId).Select(e => e.BranchId).ToList();
                        stRiskDto.EngSTRiskDetails.Add(new EngagementSTRiskDetails
                        {
                            Id = STItem.Id,
                            StId = STItem.Stid,
                            StProcedure = STItem?.Stdescription ?? "",
                            Conclusion = STItem.Conclusion,
                            Attachment = STItem.Attachment,
                            Status = STItem.Status,
                            RiskId = RiskDetailBySt?.RiskId,
                            RiskDescription = RiskDetailBySt?.RiskDescription,
                            IsRiskFraud = engagementRiskDetails.FirstOrDefault(c => c.RiskId == STItem.RiskId)?.IsRiskFraud ?? false,
                            FsLevelAssignedSectionDtos = fsLevelAssignedToSections.Where(k => k.RiskId == RiskDetailBySt?.RiskId).Select(k =>
                                                 new FsLevelAssignedSectionDto { ItemId = k.ItemId, ItemName = k.ItemName }).ToList(),
                            EngRiskAssertionsDtos = engAssertionMapping.Where(a => a.RiskId == RiskDetailBySt?.RiskId).Select(a => new EngRiskAssertionsDto
                            {
                                Id = a.Id,
                                ClassificationId = a.ClassificationId,
                                AssertionId = a.AssertionId,
                                AssertionName = masterAssertions.Where(ma => ma.AssertionId == a.AssertionId).FirstOrDefault()?.AssertionName,
                                ClassificationName = masterClassifications.Where(k => k.Id == a.ClassificationId).FirstOrDefault()?.Classification,
                            }).ToList(),
                            EngRiskBranchMappingDtos = engagementBranchDetails.Where(a => RiskBranchIds.Contains(a.Id)).Select(b => new EngBranchDto
                            {
                                BranchId = b.Id,
                                BranchLocation = b.BranchLocation
                            }).ToList(),
                        });
                    }
                }
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = stRiskDto;
            }
            catch (Exception Ex)
            {
                _aPIErrorHelper.CreateErrorLogs(Ex.Message, Ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, Ex.Message);
            }
            return response;
        }

        public APIResponseDTO<UpdateEngStResponseDto> UpdateEngST(UpdateEngSTRequestDto engagementApStDetailDto)
        {
            var response = new APIResponseDTO<UpdateEngStResponseDto>();
            try
            {
                if (engagementApStDetailDto.Conclusion != null || (engagementApStDetailDto.Attachment != null && engagementApStDetailDto.Attachment != string.Empty))
                {
                    var engStDetail = _adatDBContext.EngagementStdetails.FirstOrDefault(c => c.Id == engagementApStDetailDto.Id);
                    if (engStDetail != null)
                    {
                        engStDetail.Conclusion = engagementApStDetailDto.Conclusion;

                        if (engagementApStDetailDto.Conclusion.HasValue && !engagementApStDetailDto.Conclusion.Value)
                            engStDetail.AdditionalFactor = engagementApStDetailDto.AdditionalFactor;

                        if (engagementApStDetailDto.Conclusion.HasValue)
                            engStDetail.Status = Constants.Completed;

                        engStDetail.LastModifiedUserId = engagementApStDetailDto.UserId;

                        engStDetail.LastModifiedTimeStamp = DateTime.UtcNow;

                        engStDetail.Attachment = engagementApStDetailDto.Attachment;

                        _adatDBContext.EngagementStdetails.Update(engStDetail);
                        _adatDBContext.SaveChanges();

                        setOverAllStatus(engStDetail.EngCode, engagementApStDetailDto.UserId,
                        engStDetail.ItemId, engStDetail.ItemCategory, Constants.STA, Constants.UIInProgress);

                        response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.EngRisk_Upd_ST_Success, null);

                        response.Result = AutoMapping.Mapper.Map<UpdateEngStResponseDto>(engStDetail);
                    }
                    else
                        response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.EngRisk_Upd_ST_Success, null);
                }
                else
                    response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.EngRisk_Upd_ST_Fail, null);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, Constants.EngRisk_Upd_OE_Fail, null);
            }
            return response;
        }

        public APIResponseDTO<string> SubmitST(string Engcode, string ItemId, string ItemCategory, string UserId, int Status)
        {
            var response = new APIResponseDTO<string>();
            try
            {
                setOverAllStatus(Engcode, UserId, ItemId, ItemCategory, Constants.STA, Status);//current status can be submit /sendback

                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, Constants.EngRisk_SubmitST_Succ);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);

            }
            return response;

        }
        public APAExcelDto GetAPAExcel(string EngCode, string ItemId, string ItemCategory)
        {
            var response = new APAExcelDto();
            response.APARiskDtos = new List<APARiskDto>();
            try
            {
                var RiskDetails = _adatDBContext.EngagementRisks.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && x.ItemCategory.ToLower() == ItemCategory.ToLower() && x.Rommflag.HasValue && x.Rommflag.Value).ToList();
                var EngagementControls = _adatDBContext.EngagementControlDetails.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && x.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();
                var EngagementIUCs = _adatDBContext.EngagementIucs.Where(x => x.EngCode == EngCode).ToList();
                var EngagementIUCDetailss = _adatDBContext.EngagementIucDetails.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && x.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();
                var EngDis = _adatDBContext.EngagementDis.Where(x => x.EngCode == EngCode).ToList();
                var EngAPAOes =
                   _adatDBContext.EngagementApOeDetails.Where(x => x.EngCode == EngCode && x.ItemCategory.ToLower() == ItemCategory.ToLower() && x.ItemId == ItemId).ToList();
                var EngStDetails = _adatDBContext.EngagementApStDetails.Where(x => x.EngCode == EngCode && x.ItemCategory.ToLower() == ItemCategory.ToLower() && x.ItemId == ItemId).ToList();
                var EngIPEDetails = _adatDBContext.EngagementApIpedetails.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && x.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();
                var MasterMappingRisks = _adatDBContext.MasterMappingRisks.Where(x => x.ItemId == ItemId).ToList();
                var MasterPocesss = _adatDBContext.MasterProcesses.ToList();
                var MasterFrequency = _adatDBContext.MasterControlFrequencies.ToList();
                var MasterSystem = _adatDBContext.MasterItsystems.ToList();
                var MasterRiskAssociates = _adatDBContext.MasterRiskAssociationWithControls.ToList();
                var MasterDiProcedure = _adatDBContext.MasterDesignAndImplProcedures.ToList();
                var MasterNature = _adatDBContext.MasterNatures.ToList();
                var EngagementRiskDetails = _adatDBContext.EngagementRiskDetails.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && x.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();
                // List of controls - control relevant control for purpose of audit is yes that was came from DI completed state.
                var EngDetail = _adatDBContext.EngagementDetails.FirstOrDefault(k => k.EngagementCode == EngCode);
                List<string> ControlIds = GetAllControlsFromDiWorkpaperFromSPSite(EngCode, EngDetail?.AuditFirmClientDetailsId, ItemId);

                foreach (var Risk in RiskDetails)
                {
                    var ControlsByRisk = EngagementControls.Where(x => x.RiskId == Risk.RiskId).ToList();
                    var EngStsByRisk = EngStDetails.Where(x => x.RiskId == Risk.RiskId).ToList();
                    var APARiskDetail = new APARiskDto();
                    APARiskDetail.RiskId = Risk.RiskId;
                    APARiskDetail.RommDescription = Risk.RiskDescription;
                    APARiskDetail.IsRiskFraud = EngagementRiskDetails.FirstOrDefault(c => c.RiskId == Risk.RiskId)?.IsRiskFraud ?? false;
                    APARiskDetail.APAProcessDtos = new List<APAProcessDto>();
                    APARiskDetail.APAProcessDtos.ForEach(x => x.ProcessDescription = MasterPocesss.FirstOrDefault(c => c.ProcessId == x.ProcessId)?.ProcessName ?? "");
                    APARiskDetail.APAControlDtos = new List<APAControlDto>();
                    if(ControlsByRisk!=null && ControlsByRisk.Any())
                    {
                        foreach (var Control in ControlsByRisk)
                        {
                            if (ControlIds.Any(x => x == Control.ControlId))
                            {
                                var APAControlDetail = new APAControlDto();
                                APAControlDetail.ControlId = Control.ControlId;
                                APAControlDetail.ControlDescription = Control.ControlDescription;
                                APAControlDetail.ControlOwner = Control.ControlOwner;
                                APAControlDetail.ControlFrequency = MasterFrequency.FirstOrDefault(x => x.Id == Control.ControlFrequency)?.Name ?? "";
                                APAControlDetail.NatureOfControl = Control.NatureControl;
                                APAControlDetail.Itsystem = MasterSystem.FirstOrDefault(x => x.Id == Control.Itsystem)?.Itsystem ?? "";
                                var IUCIds = EngagementIUCs.Where(x => x.CtrlId == Control.ControlId).Select(x => x.Iucid);
                                APAControlDetail.APAIUCDtos = new List<APAIUCDto>();
                                APAControlDetail.APAIUCDtos = EngagementIUCDetailss.Where(x => IUCIds.Contains(x.Iucid)).Select(a => new APAIUCDto { IUCId = a.Iucid, IUCDescription = a.Iucdescription, Origin = a.Origin }).ToList();
                                var EngDiDetail = EngDis.FirstOrDefault(a => a.CtrlId == Control.ControlId && a.RiskId == Risk.RiskId);
                                if (EngDiDetail != null)
                                {
                                    APAControlDetail.DesignOfControlConclusion = EngDiDetail.DesTestingConc == true ? Constants.Effective : Constants.NotEffective;
                                    APAControlDetail.ImplementationOfControlConclusion = EngDiDetail.ImplTestingConc == true ? Constants.Effective : Constants.NotEffective;
                                    APAControlDetail.RiskAssociateWithControl = MasterRiskAssociates.FirstOrDefault(x => x.Id == EngDiDetail.RiskAssociateWithControl)?.Type ?? "";
                                    APAControlDetail.DiimplementationProcedure = MasterDiProcedure.FirstOrDefault(x => x.Id == EngDiDetail.DiimplementationProcedure)?.Type ?? "";
                                }
                                var EngAPAOeDetail = EngAPAOes.FirstOrDefault(x => x.ControlId == Control.ControlId);
                                if (EngAPAOeDetail != null)
                                {
                                    APAControlDetail.OEID = EngAPAOeDetail.Oeid;
                                    APAControlDetail.OEDescription = EngAPAOeDetail.Oedescription;
                                    APAControlDetail.OEExtent = EngAPAOeDetail.Extent;
                                    APAControlDetail.OENature = MasterNature.FirstOrDefault(x => x.Id == EngAPAOeDetail.Nature)?.Name ?? "";
                                    APAControlDetail.OETiming = EngAPAOeDetail.Timing;
                                }
                                APARiskDetail.APAControlDtos.Add(APAControlDetail);
                            }

                        }

                    }
                    if(EngStsByRisk!=null && EngStsByRisk.Any())
                    {
                        APARiskDetail.APAStDetailsDtos = new List<APAStDetailsDto>();
                        foreach (var StItem in EngStsByRisk)
                        {
                            APARiskDetail.APAStDetailsDtos.Add(new APAStDetailsDto
                            {
                                STID = StItem.Stid,
                                STIDDescription = StItem.Stdescription,
                                APAIPEDetailsDtos = AutoMapping.Mapper.Map<List<APAIPEDetailsDto>>(EngIPEDetails.Where(x => x.Stid == StItem.Stid).ToList())
                            });

                        }
                    }
                    response.APARiskDtos.Add(APARiskDetail);

                }
                return response;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public List<APAExcelDto> GetAPMExcelDetails(int EngId, string ItemCategory, string EngCode)
        {
            var response = new List<APAExcelDto>();

            try
            {
                var EngAssertionItems = _adatDBContext.EngagementAssertionMappings.Where(c => (c.ClassificationId == Constants.SignificantHigh || c.ClassificationId == Constants.SignificantMedium) && c.EngCode == EngCode && c.ItemCategory.ToLower() == ItemCategory.ToLower()).Select(x => x.ItemId).ToList();
                foreach (var section in EngAssertionItems)
                {
                    var APAExcelDetail = new APAExcelDto();
                    APAExcelDetail.APARiskDtos = new List<APARiskDto>();
                    var EngagementRisks = _adatDBContext.EngagementRisks.Where(x => x.EngCode == EngCode && x.ItemId == section && x.ItemCategory.ToLower() == ItemCategory.ToLower() && x.Rommflag.HasValue && x.Rommflag.Value).ToList();
                    var EngagementControls = _adatDBContext.EngagementControlDetails.Where(x => x.EngCode == EngCode && x.ItemId == section && x.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();
                    var EngagementIUCs = _adatDBContext.EngagementIucs.Where(x => x.EngCode == EngCode).ToList();
                    var EngagementIUCDetailss = _adatDBContext.EngagementIucDetails.Where(x => x.EngCode == EngCode && x.ItemId == section && x.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();
                    var EngDis = _adatDBContext.EngagementDis.Where(x => x.EngCode == EngCode).ToList();
                    var EngAPAOes =
                       _adatDBContext.EngagementApOeDetails.Where(x => x.EngCode == EngCode && x.ItemCategory.ToLower() == ItemCategory.ToLower() && x.ItemId == section).ToList();
                    var EngStDetails = _adatDBContext.EngagementApStDetails.Where(x => x.EngCode == EngCode && x.ItemCategory.ToLower() == ItemCategory.ToLower() && x.ItemId == section).ToList();
                    var EngIPEDetails = _adatDBContext.EngagementApIpedetails.Where(x => x.EngCode == EngCode && x.ItemId == section && x.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();
                    var MasterMappingRisks = _adatDBContext.MasterMappingRisks.Where(x => x.ItemId == section).ToList();
                    var MasterPocesss = _adatDBContext.MasterProcesses.ToList();
                    var MasterFrequency = _adatDBContext.MasterControlFrequencies.ToList();
                    var MasterSystem = _adatDBContext.MasterItsystems.ToList();
                    var MasterRiskAssociates = _adatDBContext.MasterRiskAssociationWithControls.ToList();
                    var MasterDiProcedure = _adatDBContext.MasterDesignAndImplProcedures.ToList();
                    var MasterNature = _adatDBContext.MasterNatures.ToList();
                    var EngagementRiskDetails = _adatDBContext.EngagementRiskDetails.Where(x => x.EngCode == EngCode && x.ItemId == section && x.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();

                    // List of controls - control relevant control for purpose of audit is yes that was came from DI completed state.
                    var EngDetail = _adatDBContext.EngagementDetails.FirstOrDefault(k => k.EngagementCode == EngCode);
                    List<string> ControlIds = GetAllControlsFromDiWorkpaperFromSPSite(EngCode, EngDetail?.AuditFirmClientDetailsId, section);

                    foreach (var Risk in EngagementRisks)
                    {
                        var ControlsByRisk = EngagementControls.Where(x => x.RiskId == Risk.RiskId).ToList();
                        var EngStsByRisk = EngStDetails.Where(x => x.RiskId == Risk.RiskId).ToList();
                        var APARiskDetail = new APARiskDto();
                        APARiskDetail.RiskId = Risk.RiskId;
                        APARiskDetail.RommDescription = Risk.RiskDescription;
                        APARiskDetail.IsRiskFraud = EngagementRiskDetails.FirstOrDefault(c => c.RiskId == Risk.RiskId)?.IsRiskFraud ?? false;
                        APARiskDetail.APAControlDtos = new List<APAControlDto>();
                        foreach (var Control in ControlsByRisk)
                        {
                            if (ControlIds.Any(x => x == Control.ControlId))
                            {
                                APARiskDetail.APAProcessDtos = new List<APAProcessDto>();
                                APARiskDetail.APAProcessDtos = AutoMapping.Mapper.Map<List<APAProcessDto>>(MasterMappingRisks.Where(x => x.RiskId == Risk.RiskId).ToList());
                                APARiskDetail.APAProcessDtos.ForEach(x => x.ProcessDescription = MasterPocesss.Where(c => c.ProcessId == x.ProcessId).FirstOrDefault().ProcessName ?? "");
                                var APAControlDetail = new APAControlDto();
                                APAControlDetail.ControlId = Control.ControlId;
                                APAControlDetail.ControlDescription = Control.ControlDescription;
                                APAControlDetail.ControlOwner = Control.ControlOwner;
                                APAControlDetail.ControlFrequency = MasterFrequency.FirstOrDefault(x => x.Id == Control.ControlFrequency).Name ?? "";
                                APAControlDetail.NatureOfControl = Control.NatureControl;
                                APAControlDetail.Itsystem = MasterSystem.FirstOrDefault(x => x.Id == Control.Itsystem).Itsystem ?? "";
                                var IUCIds = EngagementIUCs.Where(x => x.CtrlId == Control.ControlId).Select(x => x.Iucid);
                                APAControlDetail.APAIUCDtos = new List<APAIUCDto>();
                                APAControlDetail.APAIUCDtos = EngagementIUCDetailss.Where(x => IUCIds.Contains(x.Iucid)).Select(a => new APAIUCDto { IUCId = a.Iucid, IUCDescription = a.Iucdescription, Origin = a.Origin }).ToList();
                                var EngDiDetail = EngDis.Where(a => a.CtrlId == Control.ControlId && a.RiskId == Risk.RiskId).FirstOrDefault();
                                if (EngDiDetail != null)
                                {
                                    APAControlDetail.DesignOfControlConclusion = EngDiDetail.DesTestingConc == true ? Constants.Effective : Constants.NotEffective;
                                    APAControlDetail.ImplementationOfControlConclusion = EngDiDetail.ImplTestingConc == true ? Constants.Effective : Constants.NotEffective;
                                    APAControlDetail.RiskAssociateWithControl = MasterRiskAssociates.Where(x => x.Id == EngDiDetail.RiskAssociateWithControl).FirstOrDefault().Type ?? "";
                                    APAControlDetail.DiimplementationProcedure = MasterDiProcedure.Where(x => x.Id == EngDiDetail.DiimplementationProcedure).FirstOrDefault().Type ?? "";
                                }
                                var EngAPAOeDetail = EngAPAOes.Where(x => x.ControlId == Control.ControlId).FirstOrDefault();
                                if (EngAPAOeDetail != null)
                                {
                                    APAControlDetail.OEID = EngAPAOeDetail.Oeid;
                                    APAControlDetail.OEDescription = EngAPAOeDetail.Oedescription;
                                    APAControlDetail.OEExtent = EngAPAOeDetail.Extent;
                                    APAControlDetail.OENature = MasterNature.FirstOrDefault(x => x.Id == EngAPAOeDetail.Nature)?.Name ?? "";
                                    APAControlDetail.OETiming = EngAPAOeDetail.Timing;
                                }
                                APARiskDetail.APAControlDtos.Add(APAControlDetail);
                            }
                        }
                        APARiskDetail.APAStDetailsDtos = new List<APAStDetailsDto>();
                        foreach (var StItem in EngStsByRisk)
                        {
                            APARiskDetail.APAStDetailsDtos.Add(new APAStDetailsDto
                            {
                                STID = StItem.Stid,
                                STIDDescription = StItem.Stdescription,
                                APAIPEDetailsDtos = AutoMapping.Mapper.Map<List<APAIPEDetailsDto>>(EngIPEDetails.Where(x => x.Stid == StItem.Stid).ToList())
                            });

                        }
                        APAExcelDetail.APARiskDtos.Add(APARiskDetail);


                    }
                    response.Add(APAExcelDetail);

                }
                return response;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }
        public APAExcelDto GetRAPExcel(string EngCode, string ItemId, string ItemCategory)
        {
            var response = new APAExcelDto();
            response.APARiskDtos = new List<APARiskDto>();
            try
            {
                var EngagementRisks = _adatDBContext.EngagementRisks.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && x.ItemCategory.ToLower() == ItemCategory.ToLower() && x.Rommflag.HasValue && x.Rommflag.Value).ToList();
                var EngagementControls = _adatDBContext.EngagementControlDetails.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && x.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();
                var EngagementIUCs = _adatDBContext.EngagementIucs.Where(x => x.EngCode == EngCode).ToList();
                var EngagementIUCDetailss = _adatDBContext.EngagementIucDetails.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && x.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();
                var EngDis = _adatDBContext.EngagementDis.Where(x => x.EngCode == EngCode).ToList();
                var EngAPAOes =
                   _adatDBContext.EngagementApOeDetails.Where(x => x.EngCode == EngCode && x.ItemCategory.ToLower() == ItemCategory.ToLower() && x.ItemId == ItemId).ToList();
                var EngApStDetails = _adatDBContext.EngagementApStDetails.Where(x => x.EngCode == EngCode && x.ItemCategory.ToLower() == ItemCategory.ToLower() && x.ItemId == ItemId).ToList();
                var EngIPEDetails = _adatDBContext.EngagementApIpedetails.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && x.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();
                var MasterMappingRisks = _adatDBContext.MasterMappingRisks.Where(x => x.ItemId == ItemId).ToList();
                var MasterPocesss = _adatDBContext.MasterProcesses.ToList();
                var MasterFrequency = _adatDBContext.MasterControlFrequencies.ToList();
                var MasterSystem = _adatDBContext.MasterItsystems.ToList();
                var MasterRiskAssociates = _adatDBContext.MasterRiskAssociationWithControls.ToList();
                var MasterDiProcedure = _adatDBContext.MasterDesignAndImplProcedures.ToList();
                var MasterNature = _adatDBContext.MasterNatures.ToList();
                var EngStDetails = _adatDBContext.EngagementStdetails.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();
                var EngagementRiskDetails = _adatDBContext.EngagementRiskDetails.Where(x => x.EngCode == EngCode && x.ItemId == ItemId && x.ItemCategory.ToLower() == ItemCategory.ToLower()).ToList();

                // List of controls - control relevant control for purpose of audit is yes that was came from DI completed state.
                var EngDetail = _adatDBContext.EngagementDetails.FirstOrDefault(k => k.EngagementCode == EngCode);
                List<string> ControlIds = GetAllControlsFromDiWorkpaperFromSPSite(EngCode, EngDetail?.AuditFirmClientDetailsId, ItemId);

                foreach (var Risk in EngagementRisks)
                {
                    var ControlsByRisk = EngagementControls.Where(x => x.RiskId == Risk.RiskId).ToList();
                    var EngStsByRisk = EngApStDetails.Where(x => x.RiskId == Risk.RiskId).ToList();
                    var APARiskDetail = new APARiskDto();
                    APARiskDetail.RiskId = Risk.RiskId;
                    APARiskDetail.RommDescription = Risk.RiskDescription;
                    APARiskDetail.IsRiskFraud = EngagementRiskDetails.FirstOrDefault(c => c.RiskId == Risk.RiskId)?.IsRiskFraud ?? false;
                    APARiskDetail.APAControlDtos = new List<APAControlDto>();
                    foreach (var Control in ControlsByRisk)
                    {
                        if (ControlIds.Any(x => x == Control.ControlId))
                        {
                            APARiskDetail.APAProcessDtos = new List<APAProcessDto>();
                            APARiskDetail.APAProcessDtos = AutoMapping.Mapper.Map<List<APAProcessDto>>(MasterMappingRisks.Where(x => x.RiskId == Risk.RiskId).ToList());
                            APARiskDetail.APAProcessDtos.ForEach(x => x.ProcessDescription = MasterPocesss.Where(c => c.ProcessId == x.ProcessId).FirstOrDefault().ProcessName ?? "");
                            var APAControlDetail = new APAControlDto();
                            APAControlDetail.ControlId = Control.ControlId;
                            APAControlDetail.ControlDescription = Control.ControlDescription;
                            APAControlDetail.ControlOwner = Control.ControlOwner;
                            APAControlDetail.ControlFrequency = MasterFrequency.FirstOrDefault(x => x.Id == Control.ControlFrequency).Name ?? "";
                            APAControlDetail.NatureOfControl = Control.NatureControl;
                            APAControlDetail.Itsystem = MasterSystem.FirstOrDefault(x => x.Id == Control.Itsystem).Itsystem ?? "";
                            var IUCIds = EngagementIUCs.Where(x => x.CtrlId == Control.ControlId).Select(x => x.Iucid);
                            APAControlDetail.APAIUCDtos = new List<APAIUCDto>();
                            APAControlDetail.APAIUCDtos = EngagementIUCDetailss.Where(x => IUCIds.Contains(x.Iucid)).Select(a => new APAIUCDto { IUCId = a.Iucid, IUCDescription = a.Iucdescription, Origin = a.Origin }).ToList();
                            var EngDiDetail = EngDis.Where(a => a.CtrlId == Control.ControlId && a.RiskId == Risk.RiskId).FirstOrDefault();
                            if (EngDiDetail != null)
                            {
                                APAControlDetail.DesignOfControlConclusion = EngDiDetail.DesTestingConc == true ? Constants.Effective : Constants.NotEffective;
                                APAControlDetail.ImplementationOfControlConclusion = EngDiDetail.ImplTestingConc == true ? Constants.Effective : Constants.NotEffective;
                                APAControlDetail.RiskAssociateWithControl = MasterRiskAssociates.Where(x => x.Id == EngDiDetail.RiskAssociateWithControl).FirstOrDefault().Type ?? "";
                                APAControlDetail.DiimplementationProcedure = MasterDiProcedure.Where(x => x.Id == EngDiDetail.DiimplementationProcedure).FirstOrDefault().Type ?? "";
                            }
                            var EngAPAOeDetail = EngAPAOes.Where(x => x.ControlId == Control.ControlId).FirstOrDefault();
                            if (EngAPAOeDetail != null)
                            {
                                APAControlDetail.OEID = EngAPAOeDetail.Oeid;
                                APAControlDetail.OEDescription = EngAPAOeDetail.Oedescription;
                                APAControlDetail.OEExtent = EngAPAOeDetail.Extent;
                                APAControlDetail.OENature = MasterNature.FirstOrDefault(x => x.Id == EngAPAOeDetail.Nature)?.Name ?? "";
                                APAControlDetail.OETiming = EngAPAOeDetail.Timing;
                            }
                            APARiskDetail.APAControlDtos.Add(APAControlDetail);
                        }
                    }
                    APARiskDetail.APAStDetailsDtos = new List<APAStDetailsDto>();
                    foreach (var StItem in EngStsByRisk)
                    {
                        var StDetailByST = EngStDetails.Where(x => x.RiskId == Risk.RiskId && x.Stid == StItem.Stid).FirstOrDefault();
                        APARiskDetail.APAStDetailsDtos.Add(new APAStDetailsDto
                        {
                            STID = StItem.Stid,
                            STIDDescription = StItem.Stdescription,
                            Conclusion = StDetailByST?.Conclusion == true ? "Effective" : "Not Effective",
                            APAIPEDetailsDtos = AutoMapping.Mapper.Map<List<APAIPEDetailsDto>>(EngIPEDetails.Where(x => x.Stid == StItem.Stid).ToList())
                        });

                    }
                    response.APARiskDtos.Add(APARiskDetail);

                }
                return response;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        public List<string> GetAllControlsFromDiWorkpaperFromSPSite(string EngCode, int? AuditFirmClientDetailId, string? ItemId)
        {
            var response = new List<string>();
            string EngWorkPaperAttach = string.Empty;

            EngWorkPaperAttach = _adatDBContext.EngagementWorkPaperAttachments.FirstOrDefault(x => x.EngCode == EngCode && x.ItemId == ItemId && x.RiskProcess.ToLower() == Constants.DI.ToLower())?.Url;

            AuditFirmClientDetail auditFirmClientDetail = GetAuditFirmClientDetails(AuditFirmClientDetailId);
            string AuditFirmCode = GetAuditFirmCode(auditFirmClientDetail?.FirmDetailsId);
            string SiteUrl = $"{_appSettings.SPBaseUrl}/sites/{AuditFirmCode}/{auditFirmClientDetail?.AuditClientRequestId}";

            if (EngWorkPaperAttach != null && EngWorkPaperAttach != string.Empty)
            {

                EngWorkPaperAttach = EngWorkPaperAttach.Replace($"{EngWorkPaperAttach.Split("/").LastOrDefault()}", "");
                MemoryStream memoryStream = new MemoryStream();
                try
                {
                    using (var ctx = new PnP.Framework.AuthenticationManager().GetACSAppOnlyContext(SiteUrl, _appSettings.SpClientId, _appSettings.SpClientSecret))
                    {
                        ctx.ExecuteQuery();
                        Microsoft.SharePoint.Client.Folder folder = ctx.Web.GetFolderByServerRelativeUrl(EngWorkPaperAttach);
                        ctx.Load(folder);
                        ctx.ExecuteQuery();
                        var fileCollection = folder.Files;
                        ctx.Load(fileCollection, files => files.Include(f => f.Name));
                        ctx.ExecuteQuery();
                        foreach (var file in fileCollection)
                        {
                            ctx.Load(file);
                            var fileStream1 = file.OpenBinaryStream();
                            ctx.ExecuteQuery();
                            fileStream1.Value.CopyTo(memoryStream);
                            if (memoryStream.Length > 0)
                            {
                                ExcelPackage packageForExistingExcel = new ExcelPackage(memoryStream);
                                ExcelWorksheets existingWorkSheets = packageForExistingExcel.Workbook.Worksheets;
                                var existingWorksheet = existingWorkSheets.FirstOrDefault(k => k.Name == "Control_Id");
                                var result = GetValueFromExistingWorkSheet(existingWorksheet, 12, 3);
                                if (GetValueFromExistingWorkSheet(existingWorksheet, 12, 3).ToLower() == "yes")
                                {
                                    response.Add(GetValueFromExistingWorkSheet(existingWorksheet, 10, 3));
                                }
                            }
                        }

                    }
                    return response;

                }
                catch (Exception ex)
                {
                    _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                    throw;
                }
            }
            else
            {
                return response;
            }
        }

        private AuditFirmClientDetail GetAuditFirmClientDetails(int? AuditFirmClientId)
        {
            return _adatDBContext.AuditFirmClientDetails.FirstOrDefault(k => k.Id == AuditFirmClientId);
        }
        private string GetAuditFirmCode(int? AuditFirmId)
        {
            var AuditFirmDetails = _adatDBContext.AuditFirmDetails.FirstOrDefault(k => k.Id == AuditFirmId);
            if (AuditFirmDetails != null)
            {
                return AuditFirmDetails.FirmCode;
            }
            return "";
        }
        private string GetValueFromExistingWorkSheet(ExcelWorksheet existingWorksheet, int Row, int Column)
        {
            if (existingWorksheet != null && existingWorksheet.Cells[Row, Column].Value != null)
            {
                return existingWorksheet.Cells[Row, Column].Value.ToString();
            }
            else
            {
                return "";
            }
        }

        public APIResponseDTO<string> DeleteEngReviewComments(string Category, int Id)
        {
            var response = new APIResponseDTO<string>();
            try
            {
                if (Category.ToLower() == Constants.Request.ToLower())
                {
                    var EngagementReviewRequest = _adatDBContext.EngagementReviewCommentRequests.Where(x => x.Id == Id).FirstOrDefault();
                    if (EngagementReviewRequest != null)
                    {
                        EngagementReviewRequest.IsDeleted = true;
                        _adatDBContext.EngagementReviewCommentRequests.Update(EngagementReviewRequest);
                        _adatDBContext.SaveChanges();

                        var ENgagementReviewResponses = _adatDBContext.EngagementReviewCommentResponses.Where(x => x.ReviewReqId == EngagementReviewRequest.Id).ToList();
                        ENgagementReviewResponses.ForEach(x => x.IsDeleted = true);
                        _adatDBContext.UpdateRange(ENgagementReviewResponses);
                        _adatDBContext.SaveChanges();
                        response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.EngRisk_Rev_com_delete_succ, null);
                    }
                    return response;
                }
                else if (Category.ToLower() == Constants.Response.ToLower())
                {
                    var ENgagementReviewResponse = _adatDBContext.EngagementReviewCommentResponses.Where(x => x.Id == Id).FirstOrDefault();
                    if (ENgagementReviewResponse != null)
                    {
                        ENgagementReviewResponse.IsDeleted = true;
                        _adatDBContext.EngagementReviewCommentResponses.Update(ENgagementReviewResponse);
                        _adatDBContext.SaveChanges();
                        response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.EngRisk_Rev_com_delete_succ, null);

                    }
                    return response;
                }
                else
                {
                    response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.EngRisk_Rev_com_delete_fail, null);
                    return response;
                }

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
                return response;
            }
        }

        public APIResponseDTO<string> UpdateEngReviewCommentReqStatus(int EngReviewCommentReqId, int Status)
        {
            var response = new APIResponseDTO<string>();
            try
            {
                EngagementReviewCommentRequest reviewCommentRequest = new EngagementReviewCommentRequest();
                reviewCommentRequest = _adatDBContext.EngagementReviewCommentRequests.FirstOrDefault(k => k.Id == EngReviewCommentReqId);
                if (reviewCommentRequest != null)
                {
                    reviewCommentRequest.Status = Status;
                    _adatDBContext.EngagementReviewCommentRequests.Update(reviewCommentRequest);
                    _adatDBContext.SaveChanges();
                    response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.EngRisk_Rev_com_Status_succ, null);
                    return response;
                }
                else
                {
                    response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, Constants.EngRisk_Rev_com_Status_fail, null);
                    return response;
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = this._commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, ex.Message);
                return response;
            }
        }
        public APIResponseDTO<List<GroupedReviewComments>> GetAllReviewCommentsByItem(string EngCode, string ItemId, string ItemCategory)
        {
            var Response = new APIResponseDTO<List<GroupedReviewComments>>();
            List<EngReviewCommentMainModule> allReviewComments = new List<EngReviewCommentMainModule>();

            var SectionAllocation = GetEngAFSectionAllocationDtls(EngCode, ItemId);


            var reviewCommentsAPOEI = GetEngReviewCommentsForAPAOE(EngCode, ItemId, ItemCategory, SectionAllocation);
            allReviewComments.AddRange(reviewCommentsAPOEI);


            var reviewCommentsAPAST = GetEngReviewCommentsForAPAST(EngCode, ItemId, ItemCategory, SectionAllocation);
            allReviewComments.AddRange(reviewCommentsAPAST);


            var reviewCommentsControl = GetEngReviewCommentsForControl(EngCode, ItemId, ItemCategory, SectionAllocation);
            allReviewComments.AddRange(reviewCommentsControl);


            var reviewCommentsDI = GetEngReviewCommentsForDI(EngCode, ItemId, ItemCategory, SectionAllocation);
            allReviewComments.AddRange(reviewCommentsDI);


            var reviewCommentsOET = GetEngReviewCommentsForOET(EngCode, ItemId, ItemCategory, SectionAllocation);
            allReviewComments.AddRange(reviewCommentsOET);


            var reviewCommentsST = GetEngReviewCommentsForST(EngCode, ItemId, ItemCategory, SectionAllocation);
            allReviewComments.AddRange(reviewCommentsST);

            //RECHECK how to get review commets for UAB and Constants varible maybe change
            var reviewCommentsUAB = GetEngReviewCommentsForUabUpAndRiskforComment1(EngCode, ItemId, ItemCategory, Constants.AB, SectionAllocation);
            allReviewComments.AddRange(reviewCommentsUAB);

            //RECHECK how to get review commets for UP and Constants varible maybe change
            var reviewCommentsUP = GetEngReviewCommentsForUabUpAndRiskforComment1(EngCode, ItemId, ItemCategory, Constants.Process, SectionAllocation);
            allReviewComments.AddRange(reviewCommentsUP);


            var groupedComments = allReviewComments
                .Where(comment => comment.MainModuleReviewComments.Any())
                .GroupBy(comment => comment.MainModuleReviewComments.First().RiskStepCategory)
                .Select(group => new GroupedReviewComments
                {
                    RiskStepCategory = group.Key,
                    Comments = group.ToList()
                }).ToList();

            Response.Result = groupedComments;
            Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, Constants.SuccessCode, null, null);
            return Response;
        }

        //Get the properties based on engCode
        private EngamentRiskMovementPropertiesDto GetDetailsForEngamentRiskMovementProperties(string engCode)
        {
            var engDetails = _adatDBContext.EngagementDetails
                                           .FirstOrDefault(x => x.EngagementCode == engCode);

            var accStd = _adatDBContext.MasterApplicableAccountingStandards
                         .FirstOrDefault(x => x.Id == engDetails.ApplicableAccountingStandardsId.Value);

            var audStd = _adatDBContext.MasterApplicableAuditingStandards
                          .FirstOrDefault(x => x.Id == engDetails.ApplicableAuditingStandardsId);

            var majInd = _adatDBContext.MasterBasePackRuleSets
                         .FirstOrDefault(x => x.BasePackId == engDetails.AuditFileBasePackId
                          && x.AccStdId == accStd.Id && x.AudStdId == audStd.Id)?.MajorIndustryId;

            var legStatus = _adatDBContext.MasterLegalStatuses.FirstOrDefault(x => x.Id == engDetails.LegalStatusId.Value);

            var legCate = _adatDBContext.MasterLegalCompanyCategories
                          .FirstOrDefault(x => x.Id == legStatus.LegalStatusCategory)?.FullForm;

            var engamentRiskMovementConditionDtoDetailes = new EngamentRiskMovementPropertiesDto
            {
                AccStd = accStd?.Value,
                AudStd = audStd?.Acronym,
                MajInd = majInd?.ToString(),
                LegCategory = legCate
            };
            return engamentRiskMovementConditionDtoDetailes;
        }

        #region ReviewSignOff
        public APIResponseDTO<bool> CaptureReviewSignOff(ReviewSignOff signOffModelDetails)
        {
            var Response = new APIResponseDTO<bool>();

            try
            {
                if (signOffModelDetails != null)
                {
                    var signOff = new EngagementAfSignOffDetail();
                    signOff.EngagementCode = signOffModelDetails.EngagementCode;
                    signOff.DocumentUrl = signOffModelDetails.DocumentUrl;
                    signOff.DocumentNumber = GetDocumentNumberByEngCodeAndDocUrl(signOffModelDetails.EngagementCode, signOffModelDetails.DocumentUrl);
                    signOff.SignedOffTimeStamp = DateTime.UtcNow;
                    signOff.SignedUserMailId = signOffModelDetails.UserMailId;
                    signOff.DeleteFlag = true;

                    if (signOffModelDetails.AfReviewComments != null && signOffModelDetails.AfReviewComments.Any())
                    {
                        signOff.TotalReviewCommentsClosed = signOffModelDetails.AfReviewComments.Where(o => o.ReviewStatus.HasValue && o.ReviewStatus.Value == SignOffConstants.StatusClosedComment).ToList().Count;

                        signOff.TotalReviewComments = signOffModelDetails.AfReviewComments.Count;

                        signOff.DeleteFlag = !signOffModelDetails.AfReviewComments.Any(o => o.ReviewStatus.HasValue && o.ReviewStatus.Value == SignOffConstants.StatusOpenComment);
                    }

                    LoopAndAddSignOffDiscrepancies(signOffModelDetails.Discrepancies, ref signOff);
                    LoopAndAddSignOffComments(signOffModelDetails.AfReviewComments, ref signOff);

                    _adatDBContext.EngagementAfSignOffDetails.Add(signOff);
                    _adatDBContext.SaveChanges();

                    signOff.SignOffVersionId = GenerateSignOffVersionId(signOff.EngagementCode, signOff.DocumentNumber);

                    _adatDBContext.EngagementAfSignOffDetails.Update(signOff);
                    _adatDBContext.SaveChanges();
                }

                Response.Result = true;
            }
            catch (Exception ex)
            {
                Response.Result = false;
            }

            Response = this._commonService.FrameSuccessOrBadRequestAPIResponse(Response, (Response.Result ? Constants.SuccessCode : Constants.InternalServerErrorCode), null, null);

            return Response;
        }

        private string? GetDocumentNumberByEngCodeAndDocUrl(string engagementCode, string documentUrl)
        {
            string documentName = "";

            if (Uri.TryCreate(documentUrl, UriKind.RelativeOrAbsolute, out Uri uriResult))
                documentName = Path.GetFileNameWithoutExtension(uriResult.LocalPath);

            return _adatDBContext.EngagementAfSectionDetailsConfigs
                                .FirstOrDefault(a => a.EngagementCode == engagementCode &&
                                            a.DocumentName == documentName)?.DocumentCode;
        }

        private void LoopAndAddSignOffDiscrepancies(List<ReviewSignOffDiscrepancies> discrepancies, ref EngagementAfSignOffDetail signOffDetail)
        {
            /*if (discrepancies != null && discrepancies.Any())
            {
                foreach (ReviewSignOffDiscrepancies discrepancy in discrepancies)
                    signOffDetail.EngagementAfSignOffDiscrepancies.Add(new EngagementAfSignOffDiscrepancy()
                    {
                        SignOffId = null,
                        Type = discrepancy.Type,
                        NoOfSheets = discrepancy.NoOfSheets,
                        Count = discrepancy.Count
                    });
            }*/
        }

        private void LoopAndAddSignOffComments(List<ReviewSignOffComments> comments, ref EngagementAfSignOffDetail signOffDetail)
        {
            string engCode = signOffDetail.EngagementCode;
            string docNumber = signOffDetail.DocumentNumber;

            if (comments != null && comments.Any())
            {
                foreach (ReviewSignOffComments comment in comments)
                {
                    string responseThread = comment.AfReviewResponses != null ? JsonConvert.SerializeObject(comment.AfReviewResponses.ToList()) : "";

                    if (comment.ReviewStatus.HasValue && comment.ReviewStatus.Value == SignOffConstants.StatusClosedComment)
                    {
                        bool hasExistingComments = _adatDBContext.EngagementAfSingOffClosedComments.Include(o => o.SignOff).Any(o => o.SignOff != null && o.SignOff.EngagementCode == engCode && o.SignOff.DocumentNumber == docNumber && o.ReviewId == comment.ReviewID);

                        if (!hasExistingComments)
                            signOffDetail.EngagementAfSingOffClosedComments.Add(new EngagementAfSingOffClosedComment()
                            {
                                SignOffId = null,
                                ReviewId = comment.ReviewID,
                                ReviewComment = comment.Comment,
                                ReviewedTimeStamp = comment.ReviewedTimeStamp,
                                ReviewedByUserId = comment.ReviewedUserMailId,
                                ResponseThread = responseThread,
                            });
                    }
                    else
                        signOffDetail.EngagementAfSingOffOpenComments.Add(new EngagementAfSingOffOpenComment()
                        {
                            SignOffId = null,
                            ReviewId = comment.ReviewID,
                            ReviewComment = comment.Comment,
                            ReviewedTimeStamp = comment.ReviewedTimeStamp,
                            ReviewedByUserId = comment.ReviewedUserMailId,
                            ResponseThread = responseThread,
                        });
                }
            }
        }

        #endregion

        private List<EngUCControlDetail> GetEngagementUCControlDetails(string EngCode, string ItemId, string ItemCategory)
        {
            List<EngUCControlDetail> engUCControlDetails = new List<EngUCControlDetail>();

            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@EngCode", SqlDbType.NVarChar) { Value = EngCode },
                    new SqlParameter("@ItemId", SqlDbType.Int) { Value = ItemId },
                    new SqlParameter("@ItemCategory", SqlDbType.NVarChar) { Value = ItemCategory }
                };

                var engagementCtrlDT = _bldal.GetDataTableStoreProcedure("GetEngagementControls", parameters);

                if (engagementCtrlDT != null)
                {
                    if (engagementCtrlDT.Rows.Count > 0)
                    {
                        var engCtrlDetails = (from DataRow row in engagementCtrlDT.Rows
                                              select new
                                              {
                                                  ControlId = row["ControlId"] == DBNull.Value ? "" : row["ControlId"].ToString(),
                                                  EngDIId = row["EngDIId"] == DBNull.Value ? 0 : Convert.ToInt32(row["EngDIId"]),
                                                  DIStatus = row["DIStatus"] == DBNull.Value ? 0 : Convert.ToInt32(row["DIStatus"]),
                                                  DIAttachment = row["DIAttachment"] == DBNull.Value ? "" : row["DIAttachment"].ToString(),
                                                  ITAttachment = row["ITAttachment"] == DBNull.Value ? "" : row["ITAttachment"].ToString(),

                                                  RiskId = row["RiskId"] == DBNull.Value ? "" : row["RiskId"].ToString(),
                                                  IsRiskFraud = row["IsRiskFraud"] == DBNull.Value ? (Nullable<bool>)null : Convert.ToBoolean(row["IsRiskFraud"]),
                                                  RiskDescription = row["RiskId"] == DBNull.Value ? "" : row["RiskDescription"].ToString(),
                                                  ItemId = row["ItemId"] == DBNull.Value ? "" : row["ItemId"].ToString(),
                                                  ItemName = row["ItemName"] == DBNull.Value ? "" : row["ItemName"].ToString(),

                                                  ControlDescription = row["ControlDescription"] == DBNull.Value ? "" : row["ControlDescription"].ToString(),
                                                  NatureControl = row["NatureControl"] == DBNull.Value ? "" : row["NatureControl"].ToString(),
                                                  ControlFrequency = row["ControlFrequency"] == DBNull.Value ? (Nullable<int>)null : Convert.ToInt32(row["ControlFrequency"]),
                                                  ControlOwner = row["ControlOwner"] == DBNull.Value ? "" : row["ControlOwner"].ToString(),
                                                  Itsystem = row["Itsystem"] == DBNull.Value ? (Nullable<int>)null : Convert.ToInt32(row["Itsystem"]),
                                                  Attachment = row["Attachment"] == DBNull.Value ? "" : row["Attachment"].ToString()
                                              }).ToList();

                        //engCtrlDetails = engCtrlDetails.DistinctBy(x => x.ControlId).Select(x => x).ToList();



                        engUCControlDetails = (from engControl in engCtrlDetails
                                               group engControl by new
                                               {
                                                   engControl.ControlId
                                                   
                                               } into g
                                               select new EngUCControlDetail
                                               {
                                                   ControlId = g.FirstOrDefault().ControlId,
                                                   EngDIId = g.FirstOrDefault().EngDIId,
                                                   DIStatus = g.FirstOrDefault().DIStatus,
                                                   DIAttachment = g.FirstOrDefault().DIAttachment,
                                                   ITAttachment = g.FirstOrDefault().ITAttachment,
                                                   ControlDescription = g.FirstOrDefault().ControlDescription,
                                                   NatureControl = g.FirstOrDefault().NatureControl,
                                                   ControlFrequency = g.FirstOrDefault().ControlFrequency,
                                                   ControlOwner = g.FirstOrDefault().ControlOwner,

                                                   itsystem = g.FirstOrDefault().Itsystem,
                                                   Atttachment = g.FirstOrDefault().Attachment,

                                                   UCRiskDetails = g.GroupBy(x => x.RiskId)
                                            // .Where(x => x.RiskId == g.FirstOrDefault().RiskId && x.EngDIId == g.FirstOrDefault().EngDIId && x.ControlId)
                                            .Select(x => new EngUCRiskDetail
                                            {
                                                RiskId = x.FirstOrDefault().RiskId,
                                                IsRiskFraud = x.FirstOrDefault().IsRiskFraud,
                                                RiskDescription = x.FirstOrDefault().RiskDescription,
                                                EngagementBranchDetailDtos = GetAllBranchesMappedToRisk(x.FirstOrDefault().RiskId, EngCode),
                                                EngRiskAssertionsDtos = GetEngagementMappedAssertion(x.FirstOrDefault().RiskId, EngCode, x.FirstOrDefault().ItemId, ItemCategory),
                                                FsLevelAssignedSectionDtos = x.GroupBy(x => x.ItemId).Select(x => new FsLevelAssignedSectionDto { ItemId = x.FirstOrDefault().ItemId, ItemName = x.FirstOrDefault().ItemName }).ToList(),
                                            })
                                            .ToList(),

                                               }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
            return engUCControlDetails;
        }

        private bool checkOetAvailable(string engCode, string itemId, string itemCategory,string controlId)
        {
            return _adatDBContext.EngagementOetDetails.Any(c => c.EngCode == engCode && c.ItemId == itemId && c.ItemCategory.ToLower() == itemCategory.ToLower() && c.ControlId==controlId);
        }

        public ASMWorkpaperDto ASMExcelDetails(string engCode, string itemCategory)
        {
            var response = new ASMWorkpaperDto();
            response.DiAndOEControlsDetails = new List<DesignAndOperativeTestingDetails>();
            response.stMisstatementsDetails = new List<SubstensiveTestingDetails>();
            response.st_TCWGCommunicateDetails = new List<SubstensiveTestingDetails>();
            response.stEmphasisOfMattersDetails = new List<SubstensiveTestingDetails>();
            try
            {
                var diDetails = _adatDBContext.EngagementDis.Where(x => x.EngCode == engCode && x.ItemCategory.ToLower() == itemCategory.ToLower()).ToList();
                var riskIds = diDetails.Select(c => c.RiskId);
                var gropedDiDetails = diDetails.GroupBy(c => c.RiskId).ToList();
                var oeDetails = _adatDBContext.EngagementOetDetails.Where(x => x.EngCode == engCode && x.ItemCategory.ToLower() == itemCategory.ToLower()).ToList();
                var riskDetails = _adatDBContext.EngagementRiskDetails.Where(c => c.EngCode == engCode).ToList();
                var controlDetails = _adatDBContext.EngagementControlDetails.Where(c => c.EngCode == engCode && c.ItemCategory.ToLower() == itemCategory.ToLower()).ToList();
                var masterAssociatedControls = _adatDBContext.MasterRiskAssociationWithControls.ToList();
                var masterControlFrequency = _adatDBContext.MasterControlFrequencies.ToList();
                var workpaperAttachement = _adatDBContext.EngagementWorkPaperAttachments.Where(c => c.EngCode == engCode).ToList();
                var fsLevelAssignedToSections = _adatDBContext.EngagementRisks.Where(k => k.EngCode == engCode && k.ItemCategory.ToLower() == itemCategory.ToLower() && riskIds.Contains(k.RiskId)).ToList();
                var engAssertionMapping = _adatDBContext.EngagementAssertionMappings.Where(am => riskIds.Contains(am.RiskId ?? "") && am.EngCode == engCode && am.ItemCategory.ToLower() == itemCategory.ToLower()).ToList();
                var masterClassifications = _adatDBContext.MasterClassifications.ToList();
                var upWorkpaperList = _adatDBContext.EngagementWorkPaperAttachments.Where(c => c.EngCode == engCode && c.RiskProcess.ToLower() == Constants.UC.ToLower()).ToList();
                var masterAssertions = _adatDBContext.MasterAssertions.ToList();
                var misStatedSts = _adatDBContext.EngagementStdetails.Where(c => c.EngCode == engCode && c.ItemCategory.ToLower() == itemCategory.ToLower() && c.Conclusion.HasValue && c.Conclusion.Value).GroupBy(c => c.RiskId).ToList();
                var misStatedStswithTCWG = _adatDBContext.EngagementStdetails.Where(c => c.EngCode == engCode && c.ItemCategory.ToLower() == itemCategory.ToLower() && c.Conclusion.HasValue && !c.Conclusion.Value && c.AdditionalFactor == EngagementSTAdditionFactor.TCWG).GroupBy(c => c.RiskId).ToList();
                var misStatedStswithEOP = _adatDBContext.EngagementStdetails.Where(c => c.EngCode == engCode && c.ItemCategory.ToLower() == itemCategory.ToLower() && c.Conclusion.HasValue && !c.Conclusion.Value && c.AdditionalFactor == EngagementSTAdditionFactor.EOMP).GroupBy(c => c.RiskId).ToList();

                if (gropedDiDetails != null && gropedDiDetails.Any())
                    response.DiAndOEControlsDetails = fetchAsmControls(gropedDiDetails, oeDetails, masterAssociatedControls, controlDetails, masterControlFrequency, workpaperAttachement, riskDetails, fsLevelAssignedToSections, engAssertionMapping, upWorkpaperList, masterAssertions);

                if (misStatedSts!=null && misStatedSts.Any())
                    response.stMisstatementsDetails = getMissStatedData(misStatedSts, riskDetails, fsLevelAssignedToSections, engAssertionMapping, diDetails, controlDetails, masterAssociatedControls, masterControlFrequency, oeDetails, workpaperAttachement, upWorkpaperList, masterAssertions); 


                if (misStatedStswithTCWG != null && misStatedStswithTCWG.Any())
                    response.st_TCWGCommunicateDetails = getMissStatedData(misStatedStswithTCWG, riskDetails, fsLevelAssignedToSections, engAssertionMapping, diDetails, controlDetails, masterAssociatedControls, masterControlFrequency, oeDetails, workpaperAttachement, upWorkpaperList, masterAssertions);

                
                if (misStatedStswithEOP != null && misStatedStswithEOP.Any())
                    response.stEmphasisOfMattersDetails = getMissStatedData(misStatedStswithEOP, riskDetails, fsLevelAssignedToSections, engAssertionMapping, diDetails, controlDetails, masterAssociatedControls, masterControlFrequency, oeDetails, workpaperAttachement, upWorkpaperList, masterAssertions);


            }
            catch (Exception ex)
            {
                throw ex;
            }
            return response;
        }

        private List<SubstensiveTestingDetails> getMissStatedData(List<IGrouping<string?, EngagementStdetail>> misStatedSts, List<EngagementRiskDetail> riskDetails, List<EngagementRisk> fsLevelAssignedToSections, List<EngagementAssertionMapping> engAssertionMapping, List<EngagementDi>? diDetails, List<EngagementControlDetail> controlDetails, List<MasterRiskAssociationWithControl> masterAssociatedControls, List<MasterControlFrequency> masterControlFrequency, List<EngagementOetDetail> oeDetails, List<EngagementWorkPaperAttachment> workpaperAttachement, List<EngagementWorkPaperAttachment> upWorkpaperAttachement,List<MasterAssertion> masterAssertions)
        {
            var response = new List<SubstensiveTestingDetails>();
            foreach (var stItem in misStatedSts)
            {
                var addStItem = new SubstensiveTestingDetails();
                addStItem.riskId = stItem.Key;
                addStItem.isRiskFraud = riskDetails.FirstOrDefault(c => c.RiskId == stItem.Key)?.IsRiskFraud;
                addStItem.rommDescription = riskDetails.FirstOrDefault(c => c.RiskId == stItem.Key)?.RiskDescription;
                var items = fsLevelAssignedToSections.Where(k => k.RiskId == stItem.Key).Select(k =>
                         new string(k.ItemName)).ToList();
                addStItem.upWorkpaperPath = string.Join(",", upWorkpaperAttachement.Where(c => c.Url != null).Select(v => v.Url).ToArray());
                addStItem.fsLevelAssignedSectionDtos = string.Join(",", items.Where(c => c != null).Select(v => v).ToArray());
                var assertions = engAssertionMapping.Where(a => a.RiskId == stItem.Key).Select(c => c.AssertionId).Select(a => new string(masterAssertions.FirstOrDefault(ma => ma.AssertionId == a)?.AssertionName)).ToList();
                addStItem.engRiskAssertionsDtos = string.Join(",", assertions.Where(k => k != null).Select(k => k).ToArray());
                addStItem.stDetails = stItem.Select(c => new STDetails { procedure = c.Stdescription, stConclusion = Constants.Misstated, stWorkpaperPath = workpaperAttachement.FirstOrDefault(c => c.RiskProcess == Constants.STA)?.Url }).ToList();
                if (diDetails.Any(c => c.RiskId == stItem.Key))
                {
                    addStItem.controlDetails = new List<ControlDetails>();
                    addStItem.controlDetails = diDetails.Where(c => c.RiskId == stItem.Key).Select(c => new ControlDetails
                    {
                        controlId = c.CtrlId,
                        controlDescription = controlDetails.FirstOrDefault(s => s.ControlId == c.CtrlId)?.ControlDescription,
                        controlOwner = controlDetails.FirstOrDefault(s => s.ControlId == c.CtrlId)?.ControlOwner,
                        riskAssociated = masterAssociatedControls.FirstOrDefault(s => s.Id == c.RiskAssociateWithControl)?.Type,
                        isAutomated = controlDetails.FirstOrDefault(s => s.ControlId == c.CtrlId)?.NatureControl,
                        frequency = masterControlFrequency.FirstOrDefault(v => v.Id == controlDetails.FirstOrDefault(s => s.ControlId == c.CtrlId)?.ControlFrequency)?.Name,
                        diConclusion = c.DesTestingConc.HasValue && c.DesTestingConc.Value && c.ImplTestingConc.HasValue && c.ImplTestingConc.Value ? Constants.Effective : Constants.NotEffective,
                        oeConclusion = oeDetails.FirstOrDefault(x => x.ControlId == c.CtrlId) == null
                                        ? Constants.NotEffective
                                        : (oeDetails.FirstOrDefault(x => x.ControlId == c.CtrlId).Conclusion.HasValue && oeDetails.FirstOrDefault(x => x.ControlId == c.CtrlId).Conclusion.Value ? Constants.Effective : Constants.NotEffective),
                        diWorkpaperPath = workpaperAttachement.FirstOrDefault(x => x.ControlId == c.CtrlId && x.RiskProcess == Constants.DI)?.Url,
                        oeWorkpaperPath = workpaperAttachement.FirstOrDefault(x => x.ControlId == c.CtrlId && x.RiskProcess == Constants.OET)?.Url

                    }).ToList();
                }
                response.Add(addStItem);
            }
            return response;
        }

        private List<DesignAndOperativeTestingDetails> fetchAsmControls(List<IGrouping<string?, EngagementDi>> diDetails,List<EngagementOetDetail> oeDetails, List<MasterRiskAssociationWithControl> masterAssociatedControls, List<EngagementControlDetail> controlDetails, List<MasterControlFrequency> masterControlFrequency, List<EngagementWorkPaperAttachment> workpaperAttachement, List<EngagementRiskDetail> riskDetails, List<EngagementRisk> fsLevelAssignedToSections, List<EngagementAssertionMapping> engAssertionMapping, List<EngagementWorkPaperAttachment> upWp, List<MasterAssertion> masterAssertions)
        {

            var response = new List<DesignAndOperativeTestingDetails>();
            foreach (var diItem in diDetails)
            {
                var addNewControlItem = new DesignAndOperativeTestingDetails();
                addNewControlItem.riskId = diItem.Key;
                addNewControlItem.isRiskFraud = riskDetails.FirstOrDefault(c => c.RiskId == diItem.Key)?.IsRiskFraud;
                addNewControlItem.riskDescription = riskDetails.FirstOrDefault(c => c.RiskId == diItem.Key)?.RiskDescription;
                var items = fsLevelAssignedToSections.Where(k => k.RiskId == diItem.Key).Select(k =>
                         new string(k.ItemName)).ToList();
                addNewControlItem.upWorkpaperPath = string.Join(",", upWp.Where(c => c.Url != null).Select(v => v.Url).ToArray());
                addNewControlItem.fsLevelAssignedSectionDtos = string.Join(",", items.Where(c => c != null).Select(v => v).ToArray());
                var assertions = engAssertionMapping.Where(a => a.RiskId == diItem.Key).Select(c => c.AssertionId).Select(a => new string(masterAssertions.FirstOrDefault(ma => ma.AssertionId == a)?.AssertionName)).ToList();
                addNewControlItem.engRiskAssertionsDtos = string.Join(",", assertions.Where(k => k != null).Select(k => k).ToArray());
                addNewControlItem.controlDetails = diItem.Select(c => new ControlDetails
                {
                    controlId = c.CtrlId,
                    controlDescription = controlDetails.FirstOrDefault(s => s.ControlId == c.CtrlId)?.ControlDescription,
                    controlOwner = controlDetails.FirstOrDefault(s => s.ControlId == c.CtrlId)?.ControlOwner,
                    riskAssociated = masterAssociatedControls.FirstOrDefault(s => s.Id == c.RiskAssociateWithControl)?.Type,
                    isAutomated = controlDetails.FirstOrDefault(s => s.ControlId == c.CtrlId)?.NatureControl,
                    frequency = masterControlFrequency.FirstOrDefault(v => v.Id == controlDetails.FirstOrDefault(s => s.ControlId == c.CtrlId)?.ControlFrequency)?.Name,
                    diConclusion = c.DesTestingConc.HasValue && c.DesTestingConc.Value && c.ImplTestingConc.HasValue && c.ImplTestingConc.Value ? Constants.Effective : Constants.NotEffective,
                    oeConclusion = oeDetails.FirstOrDefault(x => x.ControlId == c.CtrlId) == null
                                        ? Constants.NotEffective
                                        : (oeDetails.FirstOrDefault(x => x.ControlId == c.CtrlId).Conclusion.HasValue && oeDetails.FirstOrDefault(x => x.ControlId == c.CtrlId).Conclusion.Value ? Constants.Effective : Constants.NotEffective),
                    diWorkpaperPath = workpaperAttachement.FirstOrDefault(x => x.ControlId == c.CtrlId && x.RiskProcess == Constants.DI)?.Url,
                    oeWorkpaperPath = workpaperAttachement.FirstOrDefault(x => x.ControlId == c.CtrlId && x.RiskProcess == Constants.OET)?.Url

                }).ToList();
                response.Add(addNewControlItem);
            }
            return response;
        }
    }
}









