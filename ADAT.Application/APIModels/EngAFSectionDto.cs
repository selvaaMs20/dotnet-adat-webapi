namespace ADAT.Application.APIModels
{
    public class EngAFSectionDto
    {
        public List<EngSectionDto> engagementSections { get; set; }

    }
    public class EngSectionDto
    {
        public int Id { get; set; }

        public int EngagementDetailsId { get; set; }

        public string? SectionCode { get; set; }

        public List<EngSubSectionsDto> SubSections { get; set; }
    }

    public class EngSubSectionsDto
    {
        public int Id { get; set; }

        public string? SubSectionCode { get; set; }

        public string? DocumentCode { get; set; }

        public bool? PresenceInSpflg { get; set; }
    }

    public class GetAllSubSectionBySectionCodePhaseCodeDto
    {
        public string? EngagementCode { get; set; }
        public string? PhaseCode { get; set; }
        public string? CurrentUserEmail { get; set; }
    }
}
