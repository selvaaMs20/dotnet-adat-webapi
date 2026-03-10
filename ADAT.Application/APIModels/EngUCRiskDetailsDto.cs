namespace ADAT.Application.APIModels
{

    public class EngUCRiskDetailsDto
    {
        public string riskId { get; set; }

        public List<FsLevelAssignedSectionDto> fsLevelAssignedSectionDtos { get; set; }

        public string? processId { get; set; }

        public string? processName { get; set; }

        public string? riskDescription { get; set; }

        public string? riskCategory { get; set; }

        public int? status { get; set; }

        public bool? isRiskFraud { get; set; }

        public List<EngRiskAssertionsDto> engRiskAssertions { get; set; }

        public List<EngBranchDto> engagementBranches { get; set; }

        public bool? isBranchAll { get; set; }
      

    }
}
