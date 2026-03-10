namespace ADAT.Application.APIModels
{
    public class ApaStRiskDto
    {
        public string engCode { get; set; }
        public string itemId { get; set; }
        public string itemCategory { get; set; }
        public int? overallstatus { get; set; }
        public bool canEnableSubmit { get; set; }
        public int? totalStatus { get; set; }
        public bool canView { get; set; }
        public bool canEdit { get; set; }
        public bool canEditReview { get; set; }
        public int roleId { get; set; }
        public bool isLastReviewer { get; set; }
        public List<ApaStRiskDetails> stRiskDetails { get; set; }
        public bool isWorkPaperExists { get; set; }
    }

    public class ApaStRiskDetails
    {
        public string riskId { get; set; }
        public string riskDescription { get; set; }
        public bool? isRiskFraud { get; set; }
        public List<FsLevelAssignedSectionDto> fsLevelAssignedSectionDtos { get; set; }
        public List<EngRiskAssertionsDto> engRiskAssertionsDtos { get; set; }
        public List<EngBranchDto> engRiskBranchMappingDtos { get; set; }
        public int? status { get; set; }

    }
}
