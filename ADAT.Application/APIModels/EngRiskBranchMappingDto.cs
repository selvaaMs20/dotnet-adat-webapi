namespace ADAT.Application.APIModels
{
    public class EngRiskBranchMappingDto
    {
        public string ProcessName { get; set; }
        public string RiskId { get; set; }

        public string RiskDescription { get; set; }

        public string RiskLevelAssignedTo { get; set; }

        public string RiskClassification { get; set; }
        public string RiskFlag { get; set; }

        public string Assertions { get; set; }
        public string BranchName { get; set; }
        public int? BranchId { get; set; }
    }
}
