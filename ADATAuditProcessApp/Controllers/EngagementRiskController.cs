using ADAT.Application.APIModels;
using ADATAuditProcessApp.Helpers;
using ADATAuditProcessApp.Repository.Definitions;
using Microsoft.AspNetCore.Mvc;

namespace ADATAuditProcessApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EngagementRiskController : Controller
    {
        private readonly IRiskRepository _riskRepository;
        private readonly APIErrorHelper _aPIErrorHelper;
        public EngagementRiskController(IRiskRepository riskRepository, APIErrorHelper aPIErrorHelper)
        {
            _aPIErrorHelper = aPIErrorHelper;
            _riskRepository = riskRepository ??
                throw new ArgumentNullException(nameof(_riskRepository));
        }


        [HttpGet]
        [Route("GetEngRiskAccountBalanceByEngCode")]
        public IActionResult GetEngRiskAccountBalanceByEngCode(string EngCode, string ItemCategory)
        {
            try
            {
                var response = _riskRepository.GetRiskDashBoardDetails(EngCode, ItemCategory);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }


        [HttpPost]
        [Route("GetEngUabUp")]
        public IActionResult GetEngUabUp(RiskRequestDto riskRequestDto)
        {
            try
            {

                return Ok(_riskRepository.GetEngUabUp(riskRequestDto));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(APIResponseDTO<EngagementUabResponseDto>))]
        [Route("GetEngUab")]
        public IActionResult GetEngUabByQuetionId(RiskRequestDto riskRequestDto)
        {
            try
            {

                return Ok(_riskRepository.GetEngUab(riskRequestDto));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(APIResponseDTO<EngagementUabUpResponseDto>))]
        [Route("GetEngUp")]
        public IActionResult GetEngUpByProcess(RiskRequestDto riskRequestDto)
        {
            try
            {

                return Ok(_riskRepository.GetEngUp(riskRequestDto));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("UpdateEngUp")]
        public IActionResult UpdateEngUp(EngUpRequest EngUpRequest)
        {
            try
            {
                var response = _riskRepository.UpdateEngUp(EngUpRequest);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }


        [HttpGet]
        [Route("GetBranchDetailsByEngCode")]
        public IActionResult GetBranchDetailsByEngCode(string EngCode)
        {
            try
            {
                var response = _riskRepository.GetBranchDetailsByEngCode(EngCode);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("CreateOrUpdateEngReviewCommentRequest")]
        public IActionResult CreateEngReviewCommentRequest(CreateEngagementReviewRequestDto engagementReviewCommentRequest)
        {
            try
            {
                var response = _riskRepository.CreateOrUpdateEngReviewCommentRequest(engagementReviewCommentRequest);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("CreateOrUpdateEngReviewCommentResponse")]
        public IActionResult CreateEngReviewCommentResponse(EngagementReviewCommentResponseDto engagementReviewCommentResponseDto)
        {
            try
            {
                var response = _riskRepository.CreateOrUpdateEngReviewCommentResponse(engagementReviewCommentResponseDto);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpGet]
        [Route("GetFSLevelsAssignedByEngCode")]
        public IActionResult GetFSLevelsAssignedByEngCode(string engcode)
        {
            try
            {
                var response = _riskRepository.GetFsLevelAssignedSections(engcode);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }


        [HttpGet]
        [Route("AssertionsByItemId")] //RECHECK - Item category to be included
        public IActionResult AssertionsByItemId(String ItemId, String RiskId, string EngCode)
        {
            try
            {
                var response = _riskRepository.MasterFsAssetionsBySections(ItemId, RiskId,EngCode);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }


        [HttpPost]
        [Route("CreateOrUpdateRiskDetails")]
        public IActionResult CreateUpdateRiskDetails(CreateOrUpdateRiskDetails engagementFsRisks)
        {
            try
            {
                var response = _riskRepository.CreateOrUpdateRiskDetails(engagementFsRisks);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("CreateNewCustomFields")]
        public IActionResult CreateNewCustomFields(CreateCustomFieldDto createCustomQuestionDto)
        {
            try
            {
                return Ok(_riskRepository.AddNewCustomFields(createCustomQuestionDto));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("GetEngUABUPReviewCommentRequests")]
        public IActionResult GetEngUABUPReviewCommentRequests(EngReviewCommentDto RequestDto)
        {
            try
            {
                var response = _riskRepository.GetEngUABUPReviewCommentRequests(RequestDto);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }


        [HttpGet]
        [Route("GetMasterClassification")]
        public IActionResult GetMasterClassification()
        {
            try
            {
                var response = _riskRepository.GetMasterClassification();
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetMasterRiskStepStatus")]
        public IActionResult GetMasterRiskStepStatus()
        {
            try
            {
                var response = _riskRepository.GetMasterRiskStepStatus();
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpPost]
        [Route("ViewWorkPaper")]
        public IActionResult ViewWorkPaper(RiskRequestDto req)
        {
            try
            {
                var response = _riskRepository.ViewWorkPaper(req);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetEngagementControlsByRiskId")]
        public IActionResult GetEngagementControlsByRiskId(string RiskId, string EngCode, string ItemId, string Itemcategory)
        {
            try
            {
                var response = _riskRepository.GetControlsByRiskId(RiskId, EngCode, ItemId, Itemcategory);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetProcessByItemId")]
        public IActionResult GetProcessByItemId(string ItemId)
        {
            try
            {
                var response = _riskRepository.GetProcessByItemId(ItemId);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpGet]
        [Route("GetProcessByItemIdAndQuestionId")]
        public IActionResult GetProcessByItemIdAndQuestionId(string ItemId, string QuestionId)
        {
            try
            {
                var response = _riskRepository.GetProcessByItemIdAndQuestionId(ItemId, QuestionId);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("GetEngUCRiskDetails")]
        public IActionResult GetEngUCRiskDetails(RiskRequestDto requestDto)
        {
            try
            {
                return Ok(_riskRepository.GetEngUCRiskDetails(requestDto));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetEngIUCDetailsByControl")]
        public IActionResult GetEngIUCDetailsByControl(string engCode, string itemId, string itemCategory, string riskId, string controlId)
        {
            try
            {
                var response = _riskRepository.GetEngIUCDetailsByControl(engCode, itemId, itemCategory, riskId, controlId);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Route("GetEngRiskBranchMapping")]
        public IActionResult GetEngRiskBranchMapping(string EngCode, string RiskId)
        {
            try
            {
                var response = _riskRepository.GetEngRiskBranchMapping(EngCode, RiskId);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpGet]
        [Route("GetMasterITSystem")]
        public IActionResult GetMasterITSystem()
        {
            try
            {
                var response = _riskRepository.GetMasterITSystem();
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpGet]
        [Route("GetMasterControlFrequency")]
        public IActionResult GetMasterControlFrequency()
        {
            try
            {
                var response = _riskRepository.GetMasterControlFrequency();
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("CreateEngIUC")]
        public IActionResult CreateEngIUC(CreateEngIUCRequest request)
        {
            try
            {
                var response = _riskRepository.CreateEngIUC(request);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("CreateOrUpdateControlDetails")]
        public IActionResult CreateOrUpdateControlDetails(CreateOrUpdateControlAndIUCRequest request)
        {
            try
            {
                var response = _riskRepository.CreateOrUpdateControlDetails(request);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("UpdateEngUab")]
        public IActionResult UpdateEngUab(EngUabRequest engUabDto)
        {
            try
            {
                var response = _riskRepository.UpdateEngUab(engUabDto);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("UpdateUCControlsStatus")]
        public IActionResult UpdateUCControlsStatus(UpdateUcControlsStatusRequest controlsStatusRequest)
        {
            try
            {
                return Ok(_riskRepository.UpdateUCControlsStatus(controlsStatusRequest));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }


        [HttpPost]
        [Route("SubmitUC")]
        public IActionResult SubmitUC(SubmitUCrequest request)
        {
            try
            {
                return Ok(_riskRepository.SubmitUC(request));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        [HttpGet]
        [Route("GetDIDetailsbyCtrl")]
        public IActionResult GetDIDetailsbyCtrl(string Engcode, string ItemId, string ItemCategory, string CtrlId, string RiskId)
        {
            try
            {
                var response = _riskRepository.GetDIDetailsbyCtrl(Engcode, ItemId, ItemCategory, CtrlId, RiskId);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpGet]
        [Route("GetCtrlforDI")]
        public IActionResult GetCtrlforDI(string Engcode, string ItemId, string Itemcategory, string Riskprocess, string UserId)
        {
            try
            {
                var response = _riskRepository.GetCtrlForDI(Engcode, ItemId, Itemcategory, Riskprocess, UserId);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpGet]
        [Route("SubmitDI")]
        public IActionResult SubmitDI(string Engcode, string ItemId, string Itemcategory, string UserId, int Status)
        {
            try
            {
                var response = _riskRepository.SubmitDI(Engcode, ItemId, Itemcategory, UserId, Status);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("CreateOrUpdateEngDI")]
        public IActionResult CreateOrUpdateEngDI(CreateOrUpdateEngDIRequest engDIdto)
        {
            try
            {
                var response = _riskRepository.CreateOrUpdateEngDI(engDIdto);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(APIResponseDTO<EngReviewCommentsForControlResponseDto>))]
        [Route("GetEngReviewComments")]
        public IActionResult GetEngReviewComments(EngReviewCommentDto RequestDto)
        {
            try
            {
                var response = _riskRepository.GetEngReviewComments(RequestDto);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("UpdateRommFlagToNo")]
        public IActionResult UpdateRommFlagToNo(CreateOrUpdateRiskDetails engagementFsRisks)
        {
            try
            {
                var response = _riskRepository.UpdateRommFlagToNo(engagementFsRisks);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("GetEngagementAPOEs")]
        public IActionResult GetEngagementAPOEs(GetCommonEngAPADto ReqDto)
        {
            try
            {
                var response = _riskRepository.GetEngagementAPOEs(ReqDto);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("UpdateEngAPOE")]
        public IActionResult UpdateEngAPOE(UpdateEngApOeRequestDto EngApOeDetailDto)
        {
            try
            {
                var response = _riskRepository.UpdateEngAPOE(EngApOeDetailDto);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        [HttpPost]
        [Route("GetEngagementAPOEDetailsByControl")]
        public IActionResult GetEngagementAPOEDetailsByControl(GetEngagementAPOEDetailsReqDto ReqDto)
        {
            try
            {
                var response = _riskRepository.GetEngApOeDetailsByControl(ReqDto);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("GetEngAPASTRiskDetails")]
        public IActionResult GetEngAPASTRiskDetails(GetCommonEngAPADto RequestDto)
        {
            try
            {
                var response = _riskRepository.GetEngAPASTRiskDetails(RequestDto);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("CreateEngIPE")]
        public IActionResult CreateEngIPE(CreateEngIPERequest request)
        {
            try
            {
                var response = _riskRepository.CreateEngIPE(request);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("CreateOrUpdateEngAPST")]
        public IActionResult CreateOrUpdateEngAPST(UpdateEngApSTRequest ReqDto)
        {
            try
            {
                var response = _riskRepository.CreateOrUpdateEngAPST(ReqDto);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("UpdateStStatus")]
        public IActionResult UpdateStStatus(UpdateStStatusRequest stStatusRequest)
        {
            try
            {
                return Ok(_riskRepository.UpdateSTStatus(stStatusRequest));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        [HttpGet]
        [Route("GetEngagementApStWithIpeDetails")]
        public IActionResult GetEngagementApStWithIpeDetails(string EngCode, string ItemId, string ItemCategory, string RiskId)
        {
            try
            {
                var response = _riskRepository.GetEngagementApStWithIpeDetails(EngCode, ItemId, ItemCategory, RiskId);

                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        [HttpGet]
        [Route("GetEngIPEDetailsByST")]
        public IActionResult GetEngIPEDetailsByST(string EngCode, string ItemId, string ItemCategory, string RiskId, string StID)
        {
            try
            {
                var response = _riskRepository.GetEngIPEDetailsByST(EngCode, ItemId, ItemCategory, RiskId, StID);

                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        [HttpGet]
        [Route("SubmitAPA")]
        public IActionResult SubmitAPA(string Engcode, string ItemId, string Itemcategory, string UserId, int Status)
        {
            try
            {
                var response = _riskRepository.SubmitAPA(Engcode, ItemId, Itemcategory, UserId, Status);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        [HttpGet]
        [Route("GetMasterDesignAndImplProcedures")]
        public IActionResult GetMasterDesignAndImplProcedures()
        {
            try
            {
                var response = _riskRepository.getMasterDesignAndImplProcedures();
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        [HttpPost]
        [Route("GetEngagementOEs")]
        public IActionResult GetEngagementOEs(GetEngagementOEReqDto ReqDto)
        {
            try
            {
                var response = _riskRepository.GetEngagementOEs(ReqDto);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("GetEngagementOEDetailsByControl")]
        public IActionResult GetEngagementOEDetailsByControl(GetEngagementOEDetailsReqDto ReqDto)
        {
            try
            {
                var response = _riskRepository.GetEngOeDetailsByControl(ReqDto);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        [HttpPost]
        [Route("UpdateEngOE")]
        public IActionResult UpdateEngOE(UpdateEngOERequestDto EngOeDetailDto)
        {
            try
            {
                var response = _riskRepository.UpdateEngOE(EngOeDetailDto);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpGet]
        [Route("SubmitOE")]
        public IActionResult SubmitOE(string Engcode, string ItemId, string Itemcategory, string UserId, int Status)
        {
            try
            {
                var response = _riskRepository.SubmitOE(Engcode, ItemId, Itemcategory, UserId, Status);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpGet]
        [Route("GetEngSTDetailsWithRisk")]
        public IActionResult GetEngSTDetailsWithRisk(string EngCode, string ItemId, string ItemCategory, string UserId, string RiskProcess)
        {
            try
            {
                var response = _riskRepository.GetEngSTDetailsWithRisk(EngCode, ItemId, ItemCategory, UserId, RiskProcess);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }
        [HttpPost]
        [Route("UpdateEngST")]
        public IActionResult UpdateEngST(UpdateEngSTRequestDto EngStDetailDto)
        {
            try
            {
                var response = _riskRepository.UpdateEngST(EngStDetailDto);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpGet]
        [Route("SubmitST")]
        public IActionResult SubmitST(string Engcode, string ItemId, string Itemcategory, string UserId, int Status)
        {
            try
            {
                var response = _riskRepository.SubmitST(Engcode, ItemId, Itemcategory, UserId, Status);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }


        [HttpGet]
        [Route("UpdateEngReviewCommentReqStatus")]
        public IActionResult UpdateEngReviewCommentReqStatus(int EngReviewCommentReqId, int Status)
        {
            try
            {
                return Ok(_riskRepository.UpdateEngReviewCommentReqStatus(EngReviewCommentReqId, Status));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }

        }
        [HttpDelete]
        [Route("DeleteEngReviewComments")]
        public IActionResult DeleteEngReviewComments(string Type, int ID)
        {
            try
            {
                return Ok(_riskRepository.DeleteEngReviewComments(Type, ID));
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        [HttpPost]
        [Route("GetAllReviewCommentsByItemId")]
        public IActionResult GetAllReviewCommentsByItemId(string EngCode, string ItemId, string ItemCategory)
        {
            try
            {
                var response = _riskRepository.GetAllReviewCommentsByItem(EngCode, ItemId, ItemCategory);
                return StatusCode(response.ResponseCode, response);

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
                throw ex;
            }
        }


    }
}
