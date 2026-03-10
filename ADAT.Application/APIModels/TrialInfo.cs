namespace ADAT.Application.APIModels
{
    public class TrialInfo
    {
        public List<EngagementAFSectionConfigDto> engAFSecConfigDtos { set; get; }
        public EngagementTeamsDetailDtos engTeamsDtos { get; set; }
        public EngBranchDetailDtos? engBranchDetailDto { get; set; }
    }
}
