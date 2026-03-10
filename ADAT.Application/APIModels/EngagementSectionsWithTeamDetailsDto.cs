namespace ADAT.Application.APIModels
{
    public class EngagementAfSectionDetailsDto
    {
        public int? Id { get; set; }

        public string? SectionCode { get; set; }

        public string? SectionName { get; set; }

        public int? UserRights { get; set; }

        public bool? InscopeFlg { get; set; }

        public string? EngDetailCreatedUserId { get; set; }

        public List<EngagementAfSectionAllocationDto>? SectionAllocationDtos { get; set; }

        public List<EngagementAfSectionAllocationDto>? RemovedSectionAllocationDtos { get; set; }

        public List<EngAfSubSectionsDto>? subsectionDetails { get; set; }

    }

    public class EngagementTeamsDetails
    {
        public List<EngagementTeamDetailDto>? engagementTeamsDetailDtos { get; set; }
        public List<EngagementTeamDetailDto>? removedEngagementTeamsDetailDtos { get; set; }
    }

    public class EngagementSectionsWithTeamDetailsDto
    {
        public List<EngagementAfSectionDetailsDto> engagementAfSectionDetailsDtos { get; set; }
        public EngagementTeamsDetails? engagementTeamsDetailDto { get; set; }
    }
}
