namespace ADAT.Application.APIModels
{
    public class AFClientDetailsDto
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public int ClientCode { get; set; }
        public int ClientVersion { get; set; }
        public int AppointmentStats { get; set; }
        public List<EngagementsDetailsDto> engementsDetailsDtos { get; set; }
    }
    public class EngagementsDetailsDto
    {
        public int Id { get; set; }

        public int? AuditFirmClientDetailsId { get; set; }

        public DateTime? PeriodEnd { get; set; }

        public int? LegalStatusId { get; set; }

        public int? EngagementTypeId { get; set; }
        public string? EngType { get; set; }

        public int? EngagementRiskClassificationId { get; set; }

        public string? EngagementCode { get; set; }

        public int? ApplicableAccountingStandardsId { get; set; }

        public int? ApplicableAuditingStandardsId { get; set; }

        public DateTime? AuditReportDate { get; set; }
        public string? ParentEngagementId { get; set; }

        public bool? JointAuditFlg { get; set; }


    }
}
