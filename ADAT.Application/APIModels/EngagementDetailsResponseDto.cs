using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class EngagementDetailsResponseDto
    {
        public int Id { get; set; }

        public string? ClientName { get; set; }

        public int? ClientVersion { get; set; }

        public int? AuditFirmClientDetailsId { get; set; }

        public DateTime? PeriodEnd { get; set; }

        public int? LegalStatusId { get; set; }

        public int? EngagementTypeId { get; set; }


        public int? EngagementRiskClassificationId { get; set; }

        public string? EngagementCode { get; set; }

        public int? ApplicableAccountingStandardsId { get; set; }

        public int? ApplicableAuditingStandardsId { get; set; }

        public DateTime? AuditReportDate { get; set; }



        public bool? FreshAppointmentFlg { get; set; }

        public bool? JointAuditFlg { get; set; }

        public string? EngagementTypeName { get; set; }

        public int? AuditFileBasePackId { get; set; }

        public int? EngagementApprovalStatusId { get; set; }

        public string? CreatedUserId { get; set; }
        public string? CreatedUserName { get; set; }

        public DateTime? CreatedTimeStamp { get; set; }

        public string? LastApprovalUserId { get; set; }

        public DateTime? LastApprovalTimeStamp { get; set; }

        public string? LastModifiedUserId { get; set; }

        public DateTime? LastModifiedTimeStamp { get; set; }

        public int? CurrentPage { get; set; }

        public UserPrivilegesDto? CreatedUserDetail { get; set; }

        public string? ParentEngagementId { get; set; }


        public DateTime? OnboardedOn { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public List<string>? EngagementPartner { get; set; }
        public List<EngagementPartnerResponseDto>? EngagementPartnerName { get; set; }
        public string? Status { get; set; }

        public DateTime? ArchivalDate { get; set; }
        public bool? IsConfirmed { get; set; }
        public DateTime? ConfirmationDate { get; set; }
        public int? EngstatusId { get; set; }
    }

    
}
