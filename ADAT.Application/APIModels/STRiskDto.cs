namespace ADAT.Application.APIModels
{
    public class STRiskDto
    {
        public string EngCode { get; set; }
        public string ItemId { get; set; }
        public string ItemCategory { get; set; }
        public int? Overallstatus { get; set; }
        public bool CanEnableSubmit { get; set; }
        public int? TotalStatus { get; set; }
        public bool canView { get; set; }
        public bool canEdit { get; set; }
        public bool canEditReview { get; set; }
        public int roleId { get; set; }
        public bool IsLastReviewer { get; set; }
        public List<EngagementSTRiskDetails> EngSTRiskDetails { get; set; }
        public bool IsWorkPaperExists { get; set; }
    }
    public class EngagementSTRiskDetails
    {
        public string RiskId { get; set; }
        public string RiskDescription { get; set; }
        public bool? IsRiskFraud { get; set; }
        public List<FsLevelAssignedSectionDto> FsLevelAssignedSectionDtos { get; set; }
        public List<EngRiskAssertionsDto> EngRiskAssertionsDtos { get; set; }
        public List<EngBranchDto> EngRiskBranchMappingDtos { get; set; }
        public int Id { get; set; }
        public string StId { get; set; }
        public string StProcedure { get; set; }
        public bool? Conclusion { get; set; }
        public string? Attachment { get; set; }
        public int? Status { get; set; }

    }
}
