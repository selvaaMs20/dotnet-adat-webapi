namespace ADAT.Application.APIModels
{
    public class EngagementRiskDetailResponseDto
    {
        public int Id { get; set; }
        public int? RiskDetailsId { get; set; }
        public string EngCode { get; set; } = null!;

        public string ProcessId { get; set; }
        public string ProcessName { get; set; }
        public string QuestionId { get; set; }
        public string QuestionName { get; set; }

        public string? RiskId { get; set; }

        public string? uiid { get; set; }
         public string? RiskDescription { get; set; }

        public string? RiskCategory { get; set; }

        public bool? Rommflag { get; set; }

        public bool? IsRiskFraud { get; set; }

        public string? Justification { get; set; }

        public string? RiskClassificationId { get; set; }

        public string? RiskClassification { get; set; }
        public string? RiskType { get; set; }

        public int? Status { get; set; }
        public string? Orgin { get; set; }

        public string? CreatedUserId { get; set; }

        public DateTime? CreatedTimestamp { get; set; }

        public string? LastModifiedUserId { get; set; }

        public DateTime? LastModifiedTimestamp { get; set; }

        public string? LastApprovalUserId { get; set; }

        public DateTime? LastApprovalTimestamp { get; set; }
        public string? ItemId { get; set; }
        public string? ItemCategory { get; set; }

        public bool? IsRiskEditable { get; set; }//always editable 

        public List<FsLevelAssignedSectionDto>? FSLevelAssignedSectionDtos { get; set; }
        public List<string>? FSLevelAssignedSectionIdsToRemove { get; set; }
        public List<int>? EngRiskAssertionIdsToRemove { get; set; }

        public List<EngRiskAssertionsDto>? EngRiskAssertionsDtos { get; set; }

        public List<EngBranchDetailDto>? EngagementBranchDetailDtos { get; set; }

        public bool? IsRiskDetailExist { get; set; }

        public bool IsBranchAll { get; set; }

        public string? FilledQuestionId { get; set; }

        public string? FilledProcessId { get; set; }
        public bool? IsUabRisk { get; set; }
        public bool IsControlAssigned { get; set; }
    }
    public class EngagementRiskDetailResponse
    {
        public EngagementRiskDetailResponseDto engagementRiskDetailResponseDto { get; set; }
        public bool canView { get; set; }
        public bool canEdit { get; set; }
        public bool canEditReview { get; set; }
        public int roleId { get; set; }
    }
}
