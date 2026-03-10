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
using ADAT.Application.APIModels;
using Microsoft.SharePoint.News.DataModel;
using Microsoft.EntityFrameworkCore;
using AngleSharp.Io;
using AngleSharp.Text;
using System.Xml.Linq;
using System.Security.Cryptography;
using ADAT.Application.APIModels.RiskRepo;

namespace ADATAuditProcessApp.Repository
{
    public class ChecklistQuestionsRepository : IChecklistQuestionsRepository
    {

        private readonly ADATDBContext _adatDBContext;
        private readonly APIErrorHelper _aPIErrorHelper;
        private readonly ICommonService _commonService;
        private readonly AppSettings _appSettings;
        public SharePointHelper sharePointHelper;

        public ChecklistQuestionsRepository(ADATDBContext adatDBContext, APIErrorHelper aPIErrorHelper, IOptions<AppSettings> appSettings, ICommonService commonService)// IConfiguration configuration)

        {
            _aPIErrorHelper = aPIErrorHelper;
            //_configuration = configuration;
            _appSettings = appSettings.Value;
            _commonService = commonService;
            _adatDBContext = adatDBContext ??
                throw new ArgumentNullException(nameof(adatDBContext));
            sharePointHelper = new SharePointHelper(_aPIErrorHelper, _appSettings);
        }
        // Save Response Api
        public APIResponseDTO<SaveResponseChecklistDto> UpsertQuestion(SaveRequestResponseChecklistDto requestResponseChecklistDto)
        {
            var response = new APIResponseDTO<SaveResponseChecklistDto>();
            var ItemId = _adatDBContext.EngagementAfSectionDetailsConfigs.FirstOrDefault(x => x.EngagementCode == requestResponseChecklistDto.engCode && x.DocumentCode == requestResponseChecklistDto.docId)?.SectionCode;
            var engagement_details = _adatDBContext.EngagementDetails.FirstOrDefault(x => x.EngagementCode == requestResponseChecklistDto.engCode);
            /*var eng_Id = engagement_details.Id;
            requestResponseChecklistDto.engId = eng_Id;*/
            requestResponseChecklistDto.engId = engagement_details.Id;
            try
            {
                // Check if the checklist item already exists
                var existingChecklist = _adatDBContext.EngagementChecklistStatuses
                   .FirstOrDefault(x => x.ChecklistId == requestResponseChecklistDto.checklistID && x.EngId == requestResponseChecklistDto.engId);

                if (existingChecklist == null)
                {
                    // Create new checklist item
                    var checklistItem = new EngagementChecklistStatus
                    {
                        EngId = requestResponseChecklistDto.engId,
                        ChecklistId = requestResponseChecklistDto.checklistID,
                        DocId = requestResponseChecklistDto.docId,
                        ChecklistName = requestResponseChecklistDto.checklistName,
                        Applicability = requestResponseChecklistDto.Applicability,
                        ComplianceStatus = requestResponseChecklistDto.complianceStatus,
                        SummaryRemarks = requestResponseChecklistDto.summaryRemarks,
                        Status = setOverAllStatus(requestResponseChecklistDto.engCode, requestResponseChecklistDto.engId, requestResponseChecklistDto.userId, requestResponseChecklistDto.checklistID, requestResponseChecklistDto.docId, requestResponseChecklistDto.Status, ItemId),
                    };

                    _adatDBContext.EngagementChecklistStatuses.Add(checklistItem);
                    _adatDBContext.SaveChanges();

                    if (!(requestResponseChecklistDto.Applicability.HasValue && requestResponseChecklistDto.Applicability.Value))
                    {
                        var rows = _adatDBContext.EngagementChecklistResponses.Where(x => x.ChecklistId == requestResponseChecklistDto.checklistID);
                        _adatDBContext.EngagementChecklistResponses.RemoveRange(rows);
                    }
                    else
                    {
                        foreach (var question in requestResponseChecklistDto.Questions)
                        {
                            var checklistQuestion = new EngagementChecklistResponse
                            {
                                EngId = requestResponseChecklistDto.engId,
                                ChecklistId = requestResponseChecklistDto.checklistID,
                                Qid = question.QID,
                                //QuestionDesc = "",
                                SelectedResponse = question.selectedResponse,
                                Remarks = question.Remarks,
                                CreatedTimestamp = question.createdTimestamp,
                                CreatedUserId = question.createdUserId,
                                LastModifiedTimestamp = question.lastModifiedTimestamp,
                                LastModifiedUserId = question.lastModifiedUserId,
                                IsAlternate = question.ExpectedResponse == "No" ? true : false,
                            };
                            _adatDBContext.EngagementChecklistResponses.Add(checklistQuestion);
                        }


                    }
                    _adatDBContext.SaveChanges();


                }
                else
                {
                    // Update existing checklist item
                    existingChecklist.Applicability = requestResponseChecklistDto.Applicability;
                    existingChecklist.ComplianceStatus = requestResponseChecklistDto.complianceStatus;
                    existingChecklist.SummaryRemarks = requestResponseChecklistDto.summaryRemarks;
                    existingChecklist.Status = setOverAllStatus(requestResponseChecklistDto.engCode, requestResponseChecklistDto.engId, requestResponseChecklistDto.userId, requestResponseChecklistDto.checklistID, requestResponseChecklistDto.docId, requestResponseChecklistDto.Status, ItemId).ToString();

                    _adatDBContext.EngagementChecklistStatuses.Update(existingChecklist);

                    var existingQuestions = _adatDBContext.EngagementChecklistResponses
                       .Where(q => q.ChecklistId == requestResponseChecklistDto.checklistID && q.EngId == requestResponseChecklistDto.engId)
                       .ToList();

                    //if (requestResponseChecklistDto.Applicability == false)
                    if (!(requestResponseChecklistDto.Applicability.HasValue && requestResponseChecklistDto.Applicability.Value))
                    {
                        var rows = _adatDBContext.EngagementChecklistResponses.Where(x => x.ChecklistId == requestResponseChecklistDto.checklistID);
                        _adatDBContext.EngagementChecklistResponses.RemoveRange(rows);
                    }

                    else
                    {
                        foreach (var question in requestResponseChecklistDto.Questions)
                        {
                            var existingQuestion = existingQuestions.FirstOrDefault(q => q.Qid == question.QID);
                            if (existingQuestion != null)
                            {
                                //existingQuestion.QuestionDesc = "";
                                existingQuestion.SelectedResponse = question.selectedResponse;
                                existingQuestion.Remarks = question.Remarks;
                                existingQuestion.LastModifiedTimestamp = question.lastModifiedTimestamp;
                                existingQuestion.LastModifiedUserId = question.lastModifiedUserId;


                                _adatDBContext.EngagementChecklistResponses.Update(existingQuestion);
                            }
                            else
                            {
                                var newQuestion = new EngagementChecklistResponse
                                {
                                    EngId = requestResponseChecklistDto.engId,
                                    ChecklistId = requestResponseChecklistDto.checklistID,
                                    Qid = question.QID,
                                    QuestionDesc = "",
                                    SelectedResponse = question.selectedResponse,
                                    Remarks = question.Remarks,
                                    CreatedTimestamp = question.createdTimestamp,
                                    CreatedUserId = question.createdUserId,
                                    LastModifiedTimestamp = question.lastModifiedTimestamp,
                                    LastModifiedUserId = question.lastModifiedUserId,
                                    //IsAlternate = char.IsLetter(question.QID[0]) ? true : false
                                    IsAlternate = question.ExpectedResponse == "No" ? true : false,
                                };
                                _adatDBContext.EngagementChecklistResponses.Add(newQuestion);
                            }
                        }




                    }
                    _adatDBContext.SaveChanges();


                }

                response.Result = new SaveResponseChecklistDto
                {
                    engId = requestResponseChecklistDto.engId,
                    checklistID = requestResponseChecklistDto.checklistID,
                    docId = requestResponseChecklistDto.docId,
                    checklistName = requestResponseChecklistDto.checklistName,
                    userId = requestResponseChecklistDto.userId,
                    Applicability = requestResponseChecklistDto.Applicability,
                    complianceStatus = requestResponseChecklistDto.complianceStatus,
                    summaryRemarks = requestResponseChecklistDto.summaryRemarks,
                    Questions = requestResponseChecklistDto.Questions,
                    altQuestions = requestResponseChecklistDto.altQuestion,
                    Status = setOverAllStatus(requestResponseChecklistDto.engCode, requestResponseChecklistDto.engId, requestResponseChecklistDto.userId, requestResponseChecklistDto.checklistID, requestResponseChecklistDto.docId, requestResponseChecklistDto.Status, ItemId),
                };


                response.ResponseCode = Constants.SuccessCode;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, null);
            }
            return response;
        }


        // Fetch Questions method called in GetQuestionsByChecklistId
        public List<ListQuestion> FetchQuestions(string checklistId, int engId)
        {
            try
            {
                var noOfAltQ = _adatDBContext.MasterChecklists.FirstOrDefault(x => x.ChecklistId == checklistId)?.NoAltQuestionsConf;
                // Fetch saved questions including primary and alternate ones
                var savedQuestions = _adatDBContext.EngagementChecklistResponses
                    .Where(eq => eq.ChecklistId == checklistId && eq.EngId == engId)
                    .Select(eq => new ListQuestion
                    {
                        QuestionId = eq.Qid,
                        SelectedResponse = eq.SelectedResponse,
                        Remarks = eq.Remarks,
                        IsAlternate = eq.ExpectedResponse == "No" ? true : false
                    })
                    .ToList();

                // If there are no saved responses, generate questions randomly
                if (!savedQuestions.Any())
                {
                    var questions = _adatDBContext.MasterChecklistQuestions
                        .Where(q => q.ChecklistId == checklistId)
                        .Select(q => new ListQuestion
                        {
                            QuestionId = q.Qid,
                            QuestionName = q.QuestionDesc,
                            ExpectedResponse = q.ExpectedResponse,
                            Notes = q.GuidanceNote,
                            IsAlternate = char.IsLetter(q.Qid[0]) ? true : false
                        })
                        .ToList();

                    var altQuestions = _adatDBContext.MasterChecklistAltQuestions
                        .Where(aq => aq.ChecklistId == checklistId)
                        .ToList();

                    // Randomly select alternate questions if there are any
                    var random = new Random();
                    var selectedAltIndices = new HashSet<int>();
                    while (selectedAltIndices.Count < noOfAltQ)
                    {
                        var randomIndex = random.Next(0, altQuestions.Count);
                        if (!selectedAltIndices.Contains(randomIndex))
                            selectedAltIndices.Add(randomIndex);
                    }

                    foreach (var index in selectedAltIndices)
                    {
                        var altQuestion = altQuestions[index];
                        /*var question = questions.FirstOrDefault(q => q.QuestionId == altQuestion.Qid.ToString());*/
                        //var id = altQuestion.Qid.Substring(1);
                        //var question = questions.FirstOrDefault(q => q.QuestionId == id);
                        var question = questions.FirstOrDefault(q => q.QuestionId == altQuestion.Qid);
                        if (question != null)
                        {
                            question.QuestionId = altQuestion.Qid;
                            question.QuestionName = altQuestion.AltQuestionDesc;
                            question.ExpectedResponse = altQuestion.AltExpectedResponse;
                            // question.Notes = null; // No notes for alternative questions
                            question.Notes = _adatDBContext.MasterChecklistQuestions
                                     .FirstOrDefault(mq => mq.ChecklistId == checklistId && mq.Qid == altQuestion.Qid)
                                     ?.GuidanceNote; // Fetch guidance notes from the master checklist table
                            //question.IsAlternate = char.IsLetter(altQuestion.Qid[0]) ? true : false; // Mark as alternate question
                            question.IsAlternate = altQuestion.AltExpectedResponse == "No" ? true : false;
                        }
                    }

                    return questions;
                }


                //var questionsWithDetails;
                List<ListQuestion> questionsWithDetails = new List<ListQuestion>();

                if (savedQuestions != null && savedQuestions.Any())
                    questionsWithDetails = savedQuestions
                            .Select(q => new ListQuestion
                            {
                                QuestionId = q.QuestionId,
                                QuestionName = q.IsAlternate
                                                ? _adatDBContext.MasterChecklistAltQuestions.FirstOrDefault(ma => ma.Qid == q.QuestionId)?.AltQuestionDesc
                                                : _adatDBContext.MasterChecklistQuestions.FirstOrDefault(mq => mq.Qid == q.QuestionId)?.QuestionDesc,
                                ExpectedResponse = q.IsAlternate
                                                ? _adatDBContext.MasterChecklistAltQuestions.FirstOrDefault(ma => ma.Qid == q.QuestionId)?.AltExpectedResponse
                                                : _adatDBContext.MasterChecklistQuestions.FirstOrDefault(mq => mq.Qid == q.QuestionId)?.ExpectedResponse,
                                //Notes = q.IsAlternate ? null : _adatDBContext.MasterChecklistQuestions.FirstOrDefault(mq => mq.Qid == q.QuestionId)?.GuidanceNote,
                                Notes = q.IsAlternate
                                ? _adatDBContext.MasterChecklistQuestions.FirstOrDefault(mq => mq.Qid == q.QuestionId)?.GuidanceNote
                                : _adatDBContext.MasterChecklistQuestions.FirstOrDefault(mq => mq.Qid == q.QuestionId)?.GuidanceNote,
                                SelectedResponse = q.SelectedResponse,
                                Remarks = q.Remarks,
                                IsAlternate = q.IsAlternate
                            })
                            .ToList();


                return questionsWithDetails;
            }
            catch (Exception ex)
            {
                // Log the exception and rethrow it
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }


        // Api for fetching the Questions(saved or new set of questions)
        public APIResponseDTO<ChecklistQuestionsDto> QuestionsByChecklistId(string checklistId, string engCode)
        {
            var response = new APIResponseDTO<ChecklistQuestionsDto>();
            try
            {
                var engDetail = _adatDBContext.EngagementDetails.FirstOrDefault(x => x.EngagementCode == engCode);
                var id = _adatDBContext.EngagementChecklistStatuses.FirstOrDefault(x => x.ChecklistId == checklistId)?.Id;
                var engDetailsChecklist = _adatDBContext.MasterChecklists.FirstOrDefault(x => x.ChecklistId == checklistId);
                var entityName = _adatDBContext.EngagementDetails.FirstOrDefault(x => x.Id == engDetail.Id)?.ClientName;
                var summremark = _adatDBContext.EngagementChecklistStatuses.FirstOrDefault(x => x.ChecklistId == checklistId && x.EngId == engDetail.Id)?.SummaryRemarks;
                var applicability = _adatDBContext.EngagementChecklistStatuses.FirstOrDefault(x => x.ChecklistId == checklistId && x.EngId == engDetail.Id)?.Applicability;
                var complianceStatus = _adatDBContext.EngagementChecklistStatuses.FirstOrDefault(x => x.ChecklistId == checklistId && x.EngId == engDetail.Id)?.ComplianceStatus;

                if (engDetail == null || engDetailsChecklist == null || entityName == null)
                    throw new Exception("Engagement details not found.");

                var questionList = new ChecklistQuestionsDto
                {
                    Id = id,
                    ChecklistName = engDetailsChecklist.ChecklistName,
                    EntityName = entityName,
                    Applicability = applicability,
                    ComplianceStatus = complianceStatus,
                    QuestionDto = FetchQuestions(checklistId, engDetail.Id),
                    AuditDate = engDetail.AuditReportDate,
                    SummaryRemarks = summremark
                };

                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.SuccessCode, null, null);
                response.Result = questionList;
            }
            catch (Exception ex)
            {
                // Log the exception and rethrow it
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
            return response;
        }


        // Submit response Api
        public APIResponseDTO<SaveResponseDto> SubmitResponse(SaveResponseDto submitResponseDto)
        {
            var response = new APIResponseDTO<SaveResponseDto>();
            var engagement_details = _adatDBContext.EngagementDetails.FirstOrDefault(x => x.EngagementCode == submitResponseDto.eng_Code);

            var sectionCode = _adatDBContext.EngagementAfSectionDetailsConfigs.FirstOrDefault(x => x.EngagementCode == submitResponseDto.eng_Code && x.DocumentCode == submitResponseDto.Doc_Id)?.SectionCode;

            try
            {
                // Check if the checklist item already exists
                var existingChecklist = _adatDBContext.EngagementChecklistStatuses
                    .FirstOrDefault(x => x.ChecklistId == submitResponseDto.Checklist_ID && x.EngId == submitResponseDto.Eng_Id);

                if (existingChecklist == null)
                {
                    // Create new checklist item
                    var checklistItem = new EngagementChecklistStatus
                    {
                        EngId = submitResponseDto.Eng_Id,
                        ChecklistId = submitResponseDto.Checklist_ID,
                        DocId = submitResponseDto.Doc_Id,
                        ChecklistName = submitResponseDto.Checklist_Name,
                        Applicability = submitResponseDto.Applicability,
                        ComplianceStatus = submitResponseDto.Compliance_Status,
                        SummaryRemarks = submitResponseDto.Summary_Remarks,
                        Status = setOverAllStatus(submitResponseDto.eng_Code, submitResponseDto.Eng_Id, submitResponseDto.signOffDetails.SignedUserMailId, submitResponseDto.Checklist_ID, submitResponseDto.Doc_Id, submitResponseDto.Status, sectionCode),
                    };

                    _adatDBContext.EngagementChecklistStatuses.Add(checklistItem);
                    _adatDBContext.SaveChanges();

                    foreach (var question in submitResponseDto.Questions)
                    {
                        var checklistQuestion = new EngagementChecklistResponse
                        {
                            EngId = submitResponseDto.Eng_Id,
                            ChecklistId = submitResponseDto.Checklist_ID,
                            Qid = question.QID,
                            QuestionDesc = "",
                            SelectedResponse = question.selectedResponse,
                            Remarks = question.Remarks,
                            CreatedTimestamp = question.createdTimestamp,
                            CreatedUserId = question.createdUserId,
                            LastModifiedTimestamp = question.lastModifiedTimestamp,
                            LastModifiedUserId = question.lastModifiedUserId,
                            //IsAlternate = char.IsLetter(question.QID[0]) ? true : false
                            IsAlternate = question.ExpectedResponse == "No" ? true : false,
                        };
                        _adatDBContext.EngagementChecklistResponses.Add(checklistQuestion);
                    }



                    _adatDBContext.SaveChanges();
                }
                else
                {
                    // Update existing checklist item
                    existingChecklist.DocId = submitResponseDto.Doc_Id;
                    existingChecklist.ChecklistName = submitResponseDto.Checklist_Name;
                    existingChecklist.Applicability = submitResponseDto.Applicability;
                    existingChecklist.ComplianceStatus = submitResponseDto.Compliance_Status;
                    existingChecklist.SummaryRemarks = submitResponseDto.Summary_Remarks;
                    existingChecklist.Status = setOverAllStatus(submitResponseDto.eng_Code, submitResponseDto.Eng_Id, submitResponseDto.signOffDetails.SignedUserMailId, submitResponseDto.Checklist_ID, submitResponseDto.Doc_Id, submitResponseDto.Status, sectionCode);

                    _adatDBContext.EngagementChecklistStatuses.Update(existingChecklist);

                    var existingQuestions = _adatDBContext.EngagementChecklistResponses
                        .Where(q => q.ChecklistId == submitResponseDto.Checklist_ID && q.EngId == submitResponseDto.Eng_Id)
                        .ToList();



                    foreach (var question in submitResponseDto.Questions)
                    {
                        var existingQuestion = existingQuestions.FirstOrDefault(q => q.Qid == question.QID);
                        if (existingQuestion != null)
                        {
                            existingQuestion.QuestionDesc = "";
                            existingQuestion.SelectedResponse = question.selectedResponse;
                            existingQuestion.Remarks = question.Remarks;
                            existingQuestion.LastModifiedTimestamp = question.lastModifiedTimestamp;
                            existingQuestion.LastModifiedUserId = question.lastModifiedUserId;

                            _adatDBContext.EngagementChecklistResponses.Update(existingQuestion);
                        }
                        else
                        {
                            var newQuestion = new EngagementChecklistResponse
                            {
                                EngId = submitResponseDto.Eng_Id,
                                ChecklistId = submitResponseDto.Checklist_ID,
                                Qid = question.QID,
                                QuestionDesc = "",
                                SelectedResponse = question.selectedResponse,
                                Remarks = question.Remarks,
                                CreatedTimestamp = question.createdTimestamp,
                                CreatedUserId = question.createdUserId,
                                LastModifiedTimestamp = question.lastModifiedTimestamp,
                                LastModifiedUserId = question.lastModifiedUserId,
                                //IsAlternate = char.IsLetter(question.QID[0]) ? true : false
                                IsAlternate = question.ExpectedResponse == "No" ? true : false,
                            };
                            _adatDBContext.EngagementChecklistResponses.Add(newQuestion);
                        }
                    }


                    _adatDBContext.SaveChanges();
                }

                //var packId = _adatDBContext.MasterChecklistTypes.FirstOrDefault(m => m.ChecklistId == submitResponseDto.Checklist_ID)?.PackId;

                //var signOffDetails = CreateAFSignOff(submitResponseDto);



                response.Result = new SaveResponseDto
                {
                    Eng_Id = submitResponseDto.Eng_Id,
                    eng_Code = submitResponseDto.eng_Code,
                    Checklist_ID = submitResponseDto.Checklist_ID,
                    Doc_Id = submitResponseDto.Doc_Id,
                    Checklist_Name = submitResponseDto.Checklist_Name,
                    Applicability = submitResponseDto.Applicability,
                    Compliance_Status = submitResponseDto.Compliance_Status,
                    Summary_Remarks = submitResponseDto.Summary_Remarks,
                    Questions = submitResponseDto.Questions,
                    altquestion = submitResponseDto.altquestion,
                    //signOffDetails = signOffDetails,
                    userId = submitResponseDto.signOffDetails.SignedUserMailId,
                    /*Status = setOverAllStatus(submitResponseDto.eng_Code, submitResponseDto.Eng_Id ,submitResponseDto.signOffDetails.SignedUserMailId, submitResponseDto.Checklist_ID, submitResponseDto.Doc_Id, submitResponseDto.Status, sectionCode),*/
                    Status = existingChecklist?.Status,
                };


                response.ResponseCode = Constants.SuccessCode;

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                response = _commonService.FrameSuccessOrBadRequestAPIResponse(response, Constants.InternalServerErrorCode, null, null);
            }
            return response;
        }

        private (List<EngagementAfSectionAllocation> engSecAlloation, List<int> engRoleList) GetEngagementRoleList(int engSecId)
        {
            var engSecAlloation = _adatDBContext.EngagementAfSectionAllocations
                .Where(x => x.EngAfsectionConfigId == engSecId)
                .OrderBy(m => m.EngagementRoleId)
                .ToList();

            List<int> engRoleList = engSecAlloation.Select(x => x.EngagementRoleId.Value).ToList();
            return (engSecAlloation, engRoleList);
        }

        private int getNextRole(int engSecId, int currentRole)
        {
            int nextRoleId = 0;
            try
            {
                var (engSecAlloation, EngRoleList) = GetEngagementRoleList(engSecId);
                int index = EngRoleList.BinarySearch(currentRole);
                if (index >= 0)

                    nextRoleId = EngRoleList[index + 1];

            }
            catch (ArgumentOutOfRangeException agex)
            {
                nextRoleId = Constants.Completed;
            }
            catch (Exception ex)
            {
                throw;
            }
            return nextRoleId;

        }

        private void CreateChecklistSubmissionStatus(string engCode, string status, string userId, string DocId, string ItemId, string ChecklistId)
        {
            var engChecklistSubmissionStatus = new EngagementAfSignOffDetail();
            var engChecklistId = _adatDBContext.EngagementChecklistStatuses.FirstOrDefault(x => x.ChecklistId == ChecklistId)?.Id;

            var versionId = _adatDBContext.EngagementAfSignOffDetails
                                           .Where(u => u.SignedUserMailId == userId)
                                           .OrderByDescending(u => u.Id) // Assuming Id is the primary key and auto-incremented
                                           .Select(u => u.SignOffVersionId)
                                           .FirstOrDefault();

            engChecklistSubmissionStatus.EngagementCode = engCode;
            engChecklistSubmissionStatus.SignOffVersionId = versionId.HasValue ? versionId + 1 : 1;
            engChecklistSubmissionStatus.DocumentNumber = DocId;
            engChecklistSubmissionStatus.SignedUserMailId = userId;
            engChecklistSubmissionStatus.SignedOffTimeStamp = DateTime.UtcNow;
            var commentsCounts = GetTotalComments(engCode, ItemId,engChecklistId.Value);
            engChecklistSubmissionStatus.TotalReviewComments = commentsCounts.TotalReviewComments;
            engChecklistSubmissionStatus.TotalReviewCommentsClosed = commentsCounts.TotalClosedReviewComments;
            _adatDBContext.EngagementAfSignOffDetails.Add(engChecklistSubmissionStatus);
            _adatDBContext.SaveChanges();

        }

        private ReviewCommentsCounts GetTotalComments(string engCode, string itemId,int RiskstepId)
        {
            var reviewCommentsCounts = new ReviewCommentsCounts();

            var commentRequests = _adatDBContext.EngagementReviewCommentRequests
                                 .Where(x => x.EngCode == engCode && x.ItemId == itemId && x.RiskStepId==RiskstepId);


            reviewCommentsCounts.TotalReviewComments = commentRequests.Count();
            reviewCommentsCounts.TotalClosedReviewComments = commentRequests.Where(x => x.Status == Constants.close).Count();


            return reviewCommentsCounts;
        }



        private string setOverAllStatus(string engCode, int engId, string userId, string checklistId, string DocId, string status, string ItemId)
        {
            try
            {
                //var engDetail = _adatDBContext.EngagementDetails.FirstOrDefault(x => x.EngagementCode == engCode);

                var engSectionDetail = _adatDBContext.EngagementAfSectionDetailsConfigs.FirstOrDefault(x => x.EngagementDetailsId == engId && x.DocumentCode == DocId);

                var engSec = _adatDBContext.EngagementAfSectionConfigs.FirstOrDefault(x => x.EngagementDetailsId == engId && x.SectionCode == engSectionDetail.SectionCode);

                var checkliststatusupdation = _adatDBContext.EngagementChecklistStatuses.FirstOrDefault(x => x.EngId == engId && x.ChecklistId == checklistId);
                if (checkliststatusupdation != null)
                {
                    /*var engDetail = _adatDBContext.EngagementDetails.Where(x => x.EngagementCode == engCode).FirstOrDefault();*/

                    if (status == Constants.UISendBack.ToString())
                    {
                        checkliststatusupdation.Status = Constants.IPAR.ToString();
                    }
                    else if (status == Constants.UISubmit.ToString())
                    {
                        if (engSec != null)
                        {
                            var (engSecAlloation, EngRoleList) = GetEngagementRoleList(engSec.Id);
                            var currentUser = engSecAlloation.FindLast(x => x.UserId == userId);

                            if (currentUser != null)
                            {
                                if (currentUser.EngagementRoleId == engSecAlloation[engSecAlloation.Count - 1].EngagementRoleId)
                                {
                                    checkliststatusupdation.Status = Constants.Completed.ToString();

                                }
                                else
                                {
                                    int nextRoleId = getNextRole(engSec.Id, currentUser.EngagementRoleId.Value);
                                    switch (nextRoleId)
                                    {
                                        case Constants.PrimaryReviewer:
                                            checkliststatusupdation.Status = Constants.PR.ToString();
                                            break;
                                        case Constants.Reviewer1:
                                            checkliststatusupdation.Status = Constants.R1.ToString();
                                            break;
                                        case Constants.Reviewer2:
                                            checkliststatusupdation.Status = Constants.R2.ToString();
                                            break;
                                        case Constants.Reviewer3:
                                            checkliststatusupdation.Status = Constants.R3.ToString();
                                            break;
                                        case Constants.Reviewer4:
                                            checkliststatusupdation.Status = Constants.R4.ToString();
                                            break;
                                        case Constants.EQCR_Reviewer1:
                                            checkliststatusupdation.Status = Constants.IPEQCR1.ToString();
                                            break;
                                        case Constants.EQCR_Reviewer2:
                                            checkliststatusupdation.Status = Constants.IPEQCR2.ToString();
                                            break;
                                        case Constants.Completed:
                                            checkliststatusupdation.Status = Constants.Completed.ToString();
                                            break;
                                        default:
                                            checkliststatusupdation.Status = Constants.NotStarted.ToString();
                                            break;

                                    }
                                }
                            }
                            //if (riskProcess.ToLower() != Constants.UAB.ToLower() && riskProcess.ToLower() != Constants.UP.ToLower())
                            CreateChecklistSubmissionStatus(engCode, checkliststatusupdation.Status, userId, DocId, ItemId,checklistId);
                        }
                        //}
                    }
                    else if (status == Constants.UIInProgress.ToString())
                    {
                        if (engSec != null)
                        {

                            var (engSecAlloation, EngRoleList) = GetEngagementRoleList(engSec.Id);

                            var currentUser = engSecAlloation.FindLast(x => x.UserId == userId);
                            if (currentUser.EngagementRoleId == Constants.Preparer && checkliststatusupdation?.Status == Constants.NotStarted.ToString())
                                checkliststatusupdation.Status = Constants.IP.ToString();
                            else
                                checkliststatusupdation.Status = checkliststatusupdation.Status;
                        }
                        // }
                    }
                }
                if (checkliststatusupdation != null)
                {
                    return checkliststatusupdation.Status;
                }
                else
                {
                    return Constants.NotStarted.ToString();
                }


            }
            catch (Exception ex)
            {
                throw ex;//To add error logs into table
            }

        }

    }
}