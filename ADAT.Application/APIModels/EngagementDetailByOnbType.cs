using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class EngagementDetailByOnbType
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

        public bool? JointAuditFlg { get; set; }

        public string? ParentEngagementId { get; set; }

    }
}
