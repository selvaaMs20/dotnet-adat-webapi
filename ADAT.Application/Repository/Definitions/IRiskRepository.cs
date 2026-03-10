using ADAT.Application.APIModels;
using ADAT.Application.APIModels.Webhook;
using ADAT.Domain.DBModels;

namespace ADATAuditProcessApp.Repository.Definitions
{
    public interface IRiskRepository
    {
        public APIResponseDTO<List<EngagementRiskAbItprDto>> GetRiskDashBoardDetails(string EngCode, string ItemCategory);
        public EngagementUabUpResponseDto GetEngUabUp(RiskRequestDto requestDto);
        public APIResponseDTO<EngagementUabResponseDto> GetEngUab(RiskRequestDto requestDto);
        public APIResponseDTO<EngagementUabUpResponseDto> GetEngUp(RiskRequestDto requestDto);
        public APIResponseDTO<List<EngBranchDetailDto>> GetBranchDetailsByEngCode(string EngCode);
        public APIResponseDTO<string> CreateOrUpdateEngReviewCommentRequest(CreateEngagementReviewRequestDto engReviewRequest);
        public APIResponseDTO<EngReviewCommentRequestResponseDto> GetEngUABUPReviewCommentRequests(EngReviewCommentDto RequestDto);
        public APIResponseDTO<string> CreateOrUpdateEngReviewCommentResponse(EngagementReviewCommentResponseDto engreviewResponseDto);
        public APIResponseDTO<List<FsLevelAssignedSectionDto>> GetFsLevelAssignedSections(string engcode);
        public APIResponseDTO<List<MasterAssertionDto>> MasterFsAssetionsBySections(String ItemId, String RiskId,string EngCode);
        public APIResponseDTO<CreateOrUpdateEngRiskDetailsResponseDto> CreateOrUpdateRiskDetails(CreateOrUpdateRiskDetails createOrUpdateRiskDetails);
        public CreateCustomFieldReqDto AddNewCustomFields(CreateCustomFieldDto createCustomQuestionDto);
        public APIResponseDTO<List<MasterClassificationDto>> GetMasterClassification();
        public APIResponseDTO<string> CreateEngagementAttachment(EngagementWorkPaperAttachmentDto engAttach);
        //public List<EngagementAttachment> GetEngagementAttachments(string EngCode, string itemId, string itemCategory, string riskProcess);
        public APIResponseDTO<List<MasterRiskStepStatusDto>> GetMasterRiskStepStatus();
        public APIResponseDTO<string> ViewWorkPaper(RiskRequestDto req);
        public APIResponseDTO<List<EngagementControlDetailsDto>> GetControlsByRiskId(string RiskId, string EngCode, string ItemId, string ItemCategory);
        public APIResponseDTO<List<ProcessDto>> GetProcessByItemId(string ItemId);
        public APIResponseDTO<List<ProcessDto>> GetProcessByItemIdAndQuestionId(string ItemId, string QuestionId);
        public APIResponseDTO<EngUCRiskDetaisResponse> GetEngUCRiskDetails(RiskRequestDto requestDto);
        public APIResponseDTO<UCControlsWithIUCResponse> GetEngIUCDetailsByControl(string engCode, string itemId, string itemCategory, string riskId, string controlId);
        public APIResponseDTO<EngRiskBranchMappingResponse> GetEngRiskBranchMapping(string EngCode, string RiskId);
        public APIResponseDTO<MasterITSystemResponse> GetMasterITSystem();
        public APIResponseDTO<MasterControlFrequencyResponse> GetMasterControlFrequency();
        public APIResponseDTO<string> CreateEngIUC(CreateEngIUCRequest request);
        public APIResponseDTO<UCControlsWithIUCResponse> CreateOrUpdateControlDetails(CreateOrUpdateControlAndIUCRequest request);
        public APIResponseDTO<CreateUpdateEngUabUpResponseDto> UpdateEngUab(EngUabRequest UabRequest);
        public APIResponseDTO<CreateUpdateEngUabUpResponseDto> UpdateEngUp(EngUpRequest EngUpRequest);
        public APIResponseDTO<string> UpdateUCControlsStatus(UpdateUcControlsStatusRequest request);
        public APIResponseDTO<string> SubmitUC(SubmitUCrequest request);
        public APIResponseDTO<EngDIbyCtrlDTO> GetDIDetailsbyCtrl(string Engcode, string ItemId, string ItemCategory, string CtrlId, string RiskId);
        public APIResponseDTO<EngDiGetResponse> GetCtrlForDI(string EngCode, string ItemId, string ItemCategory, string RiskProcess, string UserId);
        public APIResponseDTO<string> SubmitDI(string EngCode, string ItemId, string ItemCategory, string UserId, int Status);
        public APIResponseDTO<EngDIDTO> CreateOrUpdateEngDI(CreateOrUpdateEngDIRequest engDIdto);
        public UPAndUCExcelResponseDto GetEngUPUCExcel(string EngCode, string ItemId, string ItemCategory);
        public APIResponseDTO<EngReviewCommentsForControlResponseDto> GetEngReviewComments(EngReviewCommentDto RequestDto);
        public APIResponseDTO<CreateOrUpdateEngRiskDetailsResponseDto> UpdateRommFlagToNo(CreateOrUpdateRiskDetails createOrUpdateRiskDetails);
        public DIExcelDto GetDIExcel(string EngCode, string ItemId, string ItemCategory, string ControlId);
        public APIResponseDTO<EngagementApOeResponseDto> GetEngagementAPOEs(GetCommonEngAPADto RequestDto);
        public APIResponseDTO<UpdateEngApOeResponseDto> UpdateEngAPOE(UpdateEngApOeRequestDto engagementApOeDetailDto);
        public APIResponseDTO<EngagementApOeDetailsByCtrl> GetEngApOeDetailsByControl(GetEngagementAPOEDetailsReqDto ReqDto);
        APIResponseDTO<ApaStRiskDto> GetEngAPASTRiskDetails(GetCommonEngAPADto RequestDto);
        public APIResponseDTO<string> CreateEngIPE(CreateEngIPERequest request);
        public APIResponseDTO<EngagementStDetailWithRiskResponseDto> CreateOrUpdateEngAPST(UpdateEngApSTRequest request);
        public APIResponseDTO<EngagementStDetailWithRiskResponseDto> GetEngagementApStWithIpeDetails(string EngCode, string ItemId, string ItemCategory, string RiskId);
        public APIResponseDTO<StWithIPEResponse> GetEngIPEDetailsByST(string EngCode, string ItemId, string ItemCategory, string RiskId, string StID);
        public APIResponseDTO<string> SubmitAPA(string EngCode, string ItemId, string ItemCategory, string UserId,int Status);
        public APIResponseDTO<string> SubmitOE(string EngCode, string ItemId, string ItemCategory, string UserId, int Status);
        public APIResponseDTO<string> SubmitST(string EngCode, string ItemId, string ItemCategory, string UserId, int Status);
        public APIResponseDTO<List<MasterDesignAndImplProcedure>> getMasterDesignAndImplProcedures();
        public APIResponseDTO<EngagementOeResponseDto> GetEngagementOEs(GetEngagementOEReqDto RequestDto);
        public APIResponseDTO<EngagementOeDetailsByCtrl> GetEngOeDetailsByControl(GetEngagementOEDetailsReqDto ReqDto);
        public APIResponseDTO<UpdateEngOEResponseDto> UpdateEngOE(UpdateEngOERequestDto engagementApOeDetailDto);
        public APIResponseDTO<STRiskDto> GetEngSTDetailsWithRisk(string EngCode, string ItemId, string ItemCategory, string UserId,string RiskProcess);
        public APIResponseDTO<UpdateEngStResponseDto> UpdateEngST(UpdateEngSTRequestDto engagementApStDetailDto);
        public APAExcelDto GetAPAExcel(string EngCode, string ItemId, string ItemCategory);
        public APAExcelDto GetRAPExcel(string EngCode, string ItemId, string ItemCategory);
        public APIResponseDTO<string> DeleteEngReviewComments(string Category, int Id);
        public APIResponseDTO<string> UpdateEngReviewCommentReqStatus(int EngReviewCommentReqId, int Status);
        public OEExcelDto GetOEExcel(string EngCode, string ItemId, string ItemCategory, string ControlId);
        public APIResponseDTO<List<GroupedReviewComments>> GetAllReviewCommentsByItem(string EngCode, string ItemId, string ItemCategory);
        public List<APAExcelDto> GetAPMExcelDetails(int EngId, string ItemCategory, string Engcode);
        public ASMWorkpaperDto ASMExcelDetails(string Engcode,string ItemCategory);
        public APIResponseDTO<bool> CaptureReviewSignOff(ReviewSignOff signOffDetails);
        public APIResponseDTO<string> UpdateSTStatus(UpdateStStatusRequest request);
    }
}
