namespace ADAT.Application.APIModels
{
    public class EngagementDetailsWithOthers
    {
        public int? engDetailId { get; set; }

        public EngagementDetailsDto engagementDetailsDto { get; set; }

        public EngBranchDetailDtos? engagementBranchDetailDto { get; set; }

        public EngagementTeamsDetailDtos? engagementTeamsDetailDto { get; set; }

        public List<EngagementAFSectionConfigDto>? engagementAFSectionConfigDto { get; set; }

        public List<EngagementDetailsWorklistDto>? engagementDetailsWorklistDtos { get; set; }

        public EmailNotificationDto? emailNotificationDto { get; set; }
    }

}
