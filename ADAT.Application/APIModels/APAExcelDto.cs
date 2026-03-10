namespace ADAT.Application.APIModels
{
    public class APAExcelDto
    {
        public List<APARiskDto> APARiskDtos { get; set; }
    }
    public class APARiskDto
    {
        public List<APAProcessDto>? APAProcessDtos { get; set; }
        public string? RiskId { get; set; }
        public string? RommDescription { get; set; }
        public List<FsLevelAssignedSectionDto>? FsLevelAssignedSectionDtos { get; set; }
        public List<EngBranchDto>? EngBranchDtos { get; set; }
        public List<EngRiskAssertionsDto>? EngRiskAssertionsDtos { get; set; }
        public bool? IsRiskFraud { get; set; }
        public List<APAControlDto> APAControlDtos { get; set; }
        public List<APAStDetailsDto>? APAStDetailsDtos { get; set; }
    }
    public class APAControlDto
    {
        public string? ControlId { get; set; }
        public string? ControlDescription { get; set; }
        public string? NatureOfControl { get; set; }
        public string? Itsystem { get; set; }
        public string? ControlFrequency { get; set; }
        public string? ControlOwner { get; set; }
        public List<APAIUCDto>? APAIUCDtos { get; set; }
        public string? DesignOfControlConclusion { get; set; }
        public string? ImplementationOfControlConclusion { get; set; }
        public string? RiskAssociateWithControl { get; set; }
        public string? DiimplementationProcedure { get; set; }
        public string? OEID { get; set; }
        public string? OEDescription { get; set; }
        public string? OENature { get; set; }
        public string? OETiming { get; set; }
        public string? OEExtent { get; set; }
    }
    public class APAProcessDto
    {
        public string? ProcessId { get; set; }
        public string? ProcessDescription { get; set; }
    }
    public class APAIUCDto
    {
        public string? IUCId { get; set; }
        public string? IUCDescription { get; set; }
        public string? Origin { get; set; }
    }
    public class APAStDetailsDto
    {
        public string? STID { get; set; }
        public string? STIDDescription { get; set; }
        public string? Conclusion { get; set; }
        public List<APAIPEDetailsDto>? APAIPEDetailsDtos { get; set; }
    }
    public class APAIPEDetailsDto
    {
        public string? Ipeid { get; set; }
        public string? Ipedescription { get; set; }
        public string? Ipesource { get; set; }
    }
}