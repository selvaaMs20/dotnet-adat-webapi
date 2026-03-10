using ADATAuditProcessApp.DBModels;

namespace ADAT.Application.APIModels
{
    public class EngagemenSectionAllocationDtos
    {
        public List<EngagementAfSectionAllocationDto> engagementSectionAllocationList { get; set; }
        public List<int>? IdsToRemove { get; set; }
    }
}
