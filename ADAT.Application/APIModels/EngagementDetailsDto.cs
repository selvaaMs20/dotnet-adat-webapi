namespace ADAT.Application.APIModels
{
    public class EngagementDetailsDto
    {
        public int Id { get; set; }

        public string? ClientName { get; set; }

        public int? ClientVersion { get; set; }

        public int? AuditFirmClientDetailsId { get; set; }

        public DateTime? PeriodEnd { get; set; }

        public int? LegalStatusId { get; set; }

        public int? EngagementTypeId { get; set; }

        public string? EngagementTypeName { get; set; }

        public int? EngagementRiskClassificationId { get; set; }

        public string? EngagementCode { get; set; }

        public int? ApplicableAccountingStandardsId { get; set; }

        public int? ApplicableAuditingStandardsId { get; set; }

        public DateTime? AuditReportDate { get; set; }

        public DateTime? ArchivalDate { get; set; }

        public bool? FreshAppointmentFlg { get; set; }

        public bool? JointAuditFlg { get; set; }

        public bool? BranchDetailsApplicableFlg { get; set; }

        public int? EntityClassification { get; set; }

        public bool? CaroapplicableFlg { get; set; }

        public bool? IcfrreportingApplicableFlg { get; set; }

        public bool? CompActComplianceApplicableFlg { get; set; }

        public bool? EqcrapplicabiltyFlg { get; set; }

        public int? AuditFileBasePackId { get; set; }

        public int? EngagementApprovalStatusId { get; set; }

        public string? CreatedUserId { get; set; }

        public DateTime? CreatedTimeStamp { get; set; }

        public string? LastApprovalUserId { get; set; }
        public string? LastApprovalUserName { get; set; }

        public DateTime? LastApprovalTimeStamp { get; set; }

        public string? LastModifiedUserId { get; set; }

        public DateTime? LastModifiedTimeStamp { get; set; }

        public string? QandAdetailsJson { get; set; }

        public int? EngagementCodeSuffix { get; set; }

        public string? EntitySize { get; set; }

        public bool? ModAudRepFlag { get; set; }

        public string? Level1ApprovalUserId { get; set; }

        public DateTime? Level1ApprovalTimeStamp { get; set; }

        public string? Level2ApprovalUserId { get; set; }

        public DateTime? Level2ApprovalTimeStamp { get; set; }

        public int? ApprovalLevel { get; set; }

        public int? CurrentPage { get; set; }

        public UserPrivilegesDto? CreatedUserDetail { get; set; }
        public string? ParentEngagementId { get; set; }
        public int? OnboardingType { get; set; }
    }
    public class EngagementDetailsAuditFirmCodeDto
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
        public List<EngagementPartnerDto>? EngagementPartnerName { get; set; }
        public string? Status { get; set; }

        public DateTime? ArchivalDate { get; set; }
        public bool? IsConfirmed { get; set; }
        public DateTime? ConfirmationDate { get; set; }
        public int? EngstatusId { get; set; }

    }
    public class EngagementPartnerDto
    {
        public string? Email { get; set; }
        public string? Name { get; set; }
    }
    public class EngagementStatusUpdateReqeustDto
    {
        public int EngagementDetailId { get; set; }
        public int EngagementDetailStatusId { get; set; }
    }
}
