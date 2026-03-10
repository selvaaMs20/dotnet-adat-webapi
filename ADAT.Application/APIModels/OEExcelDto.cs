    namespace ADAT.Application.APIModels
{
    public class OEExcelDto
    {
        public string ControlId { get; set; }
        public string ControlDescription { get; set; }
        public string DesignOfControlConclusion { get; set; }
        public string ImplementationOfControlConclusion { get; set; }
        public string ImplementationProcedure { get; set; }
        public string Nature { get; set; }
        public string Timing { get; set; }
        public string Extent { get; set; }
        public string ConclusionOfTestOE { get; set; }
        public List<DIRiskDetails> DIRiskDetails { get; set; }

    }
}
