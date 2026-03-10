namespace ADAT.Application.APIModels
{
    public class EngAfSubSectionsDto
    {
        public int? Id { get; set; }

        public string? SectionCode { get; set; }

        public string? SubSectionCode { get; set; }

        public string? SubSectionName { get; set; }

        public string? DocumentCode { get; set; }

        public string? DocumentName { get; set; }

        public string? RiskStep { get; set; }

        public int? SubSectionUserRights { get; set; }

        public int? DocumentUserRights { get; set; }

        public bool? InclusionFlg { get; set; }

        public bool? PresenceInSpflg { get; set; }

        public List<EngagementAfDocAllocationList> afDocAllocationLists { get; set; }
    }
}
