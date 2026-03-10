namespace ADAT.Application.APIModels
{
    public class EngagementAfDocumentAllocationDto
    {
        public List<EngagementAfDocAllocationList> afDocAllocationLists { get; set; }
        public List<int>? IdToRemove { get; set; }
    }
}
