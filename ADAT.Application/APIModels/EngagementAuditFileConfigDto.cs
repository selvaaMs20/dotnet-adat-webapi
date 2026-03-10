namespace ADAT.Application.APIModels
{
    public class EngagementAuditFileConfigDto
    {
        public int Id { get; set; }

        public string? SectionCode { get; set; }

        public string? SectionName { get; set; }

        public string? PresenceFlg { get; set; }

        public string? MaterialSignificanceFlg { get; set; }

        public string? QualitativeSignificanceFlg { get; set; }

        public string? ControlRelianceFlg { get; set; }

        public string? PreliminaryAmount { get; set; }

        public string? SubTestFlg { get; set; }

        public string? AggregatesMaterialityRemarks { get; set; }

        public string? SectionType { get; set; }

        public string? PrimaryChapterNo { get; set; }

        public string? SecondaryChapterNo { get; set; }

        public int EngagementDetailsId { get; set; }

        public string? EngagementField { get; set; }
    }
}
