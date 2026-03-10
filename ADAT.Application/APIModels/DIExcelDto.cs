namespace ADAT.Application.APIModels
{
    public class DIExcelDto
    {
        public string ControlId { get; set; }
        public string ControlDescription { get; set; }
        public string NatureOfControl { get; set; }
        public string DesignOfControlConclusion { get; set; }
        public string ImplementationOfControlConclusion { get; set; }
        public string ImplementationProcedure { get; set; }
        public List<DIRiskDetails> DIRiskDetails { get; set; }

    }
    public class DIRiskDetails
    {
        public string RiskId { get; set; }
        public string RommDescription { get; set; }
        public bool? IsRiskFraud { get; set; }
        public List<FsLevelAssignedSectionDto> FsLevelAssignedSectionDtos { get; set; }
        public List<EngRiskAssertionsDto> EngRiskAssertionsDtos { get; set; }

    }

}
