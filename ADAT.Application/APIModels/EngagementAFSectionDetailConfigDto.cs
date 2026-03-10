namespace ADAT.Application.APIModels
{
    public class EngagementAFSectionDetailConfigDto
    {
        public int Id { get; set; }

        public string? EngagementCode { get; set; }

        public int? EngagementDetailsId { get; set; }

        public int? EngAfsectionConfigId { get; set; }

        public int? SectionDetailId { get; set; }

        public bool? InclusionFlg { get; set; }

        public bool? PresenceInSpflg { get; set; }

        public string? SubSectionCode { get; set; }

        public string? SubSectionName { get; set; }

        public string? DocumentCode { get; set; }

        public string? DocumentName { get; set; }

        public string? PrimaryChapterNo { get; set; }

        public string? SecondaryChapterNo { get; set; }

        public string? SectionCode { get; set; }

        public string? DocumentType { get; set; }

        public int? PackId { get; set; }

        public string? RiskStep { get; set; }

        public int? SubSectionUserRights { get; set; }

        public int? DocumentUserRights { get; set; }
    }
}
