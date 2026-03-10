
namespace ADAT.Application.APIModels
{
    public class EngDiGetResponse
    {
        public string EngCode { get; set; }
        public string ItemId { get; set; }
        public string ItemCategory { get; set; }
        public List<EngUCControlDetail> ControlDetails { get; set; }
        public int CtrlDIStatus { get; set; }
        public int? Overallstatus { get; set; }
        public bool CanEnableSubmit { get; set; }

        public int? TotalStatus { get; set; }
        public bool canView { get; set; }
        public bool canEdit { get; set; }
        public bool canEditReview { get; set; }
        public int roleId { get; set; }
        public bool IsLastReviewer { get; set; }

    }
    public class EngUCControlDetail
    {
        public int EngDIId { get; set; }
        public string ControlId { get; set; }
        public string ControlDescription { get; set; }
        public string? NatureControl { get; set; }
        public int? ControlFrequency { get; set; }
        public string? ControlOwner { get; set; }
        public int? itsystem { get; set; }
        public string? Atttachment { get; set; }
        public int DIStatus { get; set; }
        public string DIAttachment { get; set; }
        public string ITAttachment { get; set; }
        public List<EngUCRiskDetail> UCRiskDetails { get; set; }
    }
    public class EngUCRiskDetail
    {
        public string RiskId { get; set; }
        public string RiskDescription { get; set; }
        public bool? IsRiskFraud { get; set; }
        public List<EngBranchDto> EngagementBranchDetailDtos { get; set; }
        public List<EngRiskAssertionsDto> EngRiskAssertionsDtos { get; set; }
        public List<FsLevelAssignedSectionDto> FsLevelAssignedSectionDtos { get; set; }
        public bool IsEditable { get; set; }
    }
}
