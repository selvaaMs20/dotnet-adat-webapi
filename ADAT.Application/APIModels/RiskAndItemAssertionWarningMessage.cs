using ADAT.Domain.DBModels;

namespace ADAT.Application.APIModels
{
    public class RiskAndItemAssertionWarningDto
    {
        public string RiskAssertionMessage { get; set; }
        public string ItemAssertionMessage { get; set; }

        public List<MasterMappingRiskAssertion> UnMappedRiskAssertions { get; set; }
        public List<EngagementItemAssertionMappingsDto> UnMappedItemAssertions { get; set; }
    }
}
