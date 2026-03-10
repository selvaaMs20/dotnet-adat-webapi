namespace ADAT.Application.APIModels
{
    public class EngagementStDetailWithRiskResponseDto
    {
        public EngStDetailByRiskResponseDto EngStDetailByRiskResponseDtos { get; set; }

    }
    public class EngStDetailByRiskResponseDto
    {
        public string RiskId { get; set; }
        public string RiskDescription { get; set; }
        public bool? IsRiskFraud { get; set; }
        public List<FsLevelAssignedSectionDto> FsLevelAssignedSectionDtos { get; set; }
        public List<EngRiskAssertionsDto> EngRiskAssertionsDtos { get; set; }
        public List<EngBranchDto> EngRiskBranchMappingDtos { get; set; }
        public List<EngApStResponseDto> EngApStResponseDtos { get; set; }
        public bool IsWorkPaperExists { get; set; }
    }
    public class EngApStResponseDto
    {
        public int Id { get; set; }
        public string RiskId { set; get; }
        public string STId { get; set; }
        public string STDescription { get; set; }
        public string Origin { get; set; }
        public int? status {  get; set; }
        public bool? isEditableByItem {  get; set; }
        public bool? EnableAssign {  get; set; }
        public List<EngApIpeResponseDto> EngApIpeResponseDtos { get; set; }
    }
    public class EngApIpeResponseDto
    {
        public string? IpeId { get; set; }
        public string? IpeDescription { get; set; }
        public string? IpeSource { get; set; }
        public int? status { get; set; }
        public string? Origin { get; set; }
        public bool? IsEditable { get; set; }

    }
}
