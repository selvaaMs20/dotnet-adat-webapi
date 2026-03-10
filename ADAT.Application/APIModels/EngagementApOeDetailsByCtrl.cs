namespace ADAT.Application.APIModels
{
    public class EngagementApOeDetailsByCtrl
    {
        public string EngCode { get; set; }
        public string ItemId { get; set; }
        public string ItemCategory { get; set; }
        public string RiskId { get; set; }
        public string? RiskDescription { get; set; }
        public List<FsLevelAssignedSectionDto> FsLevelAssignedSectionDtos { get; set; }
        public List<EngRiskAssertionsDto> EngRiskAssertionsDtos { get; set; }
        public List<EngBranchDto> EngRiskBranchMappingDtos { get; set; }
        public bool? IsRiskFraud { get; set; }
        public string? ControlID { get; set; }
        public string? ControlDescription { get; set; }
        public int? ITSystem { get; set; }
        public string? ControlOwner { get; set; }
        public int? ControlFrequency { get; set; }
        public bool? DesignTesting { get; set; }
        public bool? ImplementationTesting { get; set; }
        public int? RiskAssociateWithControl { get; set; }
        public string? RiskAssoicatedWithControlType { get; set; }
        public int EngApOeId {  get; set; }
        public string? OeId { get; set; }
        public string? OeDescription { get; set; }
        public int? NatureId { get; set; }
        public string? NatureName { get; set; }
        public string? Timing { get; set; }
        public string? Extent { get; set; }
        public string? Origin { get; set; }
        public bool? IsOetAvailable { get; set; }
    }
}
