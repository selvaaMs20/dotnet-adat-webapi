namespace ADAT.Application.APIModels
{
    public class EngagementDocAllocationWithTeamDto
    {
        public List<EngagementTeamDetailDto>? engagementTeamsDetailDtos { get; set; }
        public List<EngagementAfDocAllocationList> engagementAfDocumentAllocations { get; set; }
    }
}
