using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementDetail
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

    public string? ParentEngagementId { get; set; }

    public int? OnboardingType { get; set; }

    public int? EngagementStatusId { get; set; }

    public virtual MasterApplicableAccountingStandard? ApplicableAccountingStandards { get; set; }

    public virtual MasterApplicableAuditingStandard? ApplicableAuditingStandards { get; set; }

    public virtual ICollection<AuditEngagementTrialInfo> AuditEngagementTrialInfos { get; } = new List<AuditEngagementTrialInfo>();

    public virtual MasterAfBasePack? AuditFileBasePack { get; set; }

    public virtual AuditFirmClientDetail? AuditFirmClientDetails { get; set; }

    public virtual ICollection<EngagementAfDocumentAccess> EngagementAfDocumentAccesses { get; } = new List<EngagementAfDocumentAccess>();

    public virtual ICollection<EngagementAfSectionAllocation> EngagementAfSectionAllocations { get; } = new List<EngagementAfSectionAllocation>();

    public virtual ICollection<EngagementAfSectionConfig> EngagementAfSectionConfigs { get; } = new List<EngagementAfSectionConfig>();

    public virtual ICollection<EngagementAfSectionDetailsAllocation> EngagementAfSectionDetailsAllocations { get; } = new List<EngagementAfSectionDetailsAllocation>();

    public virtual ICollection<EngagementAfSectionDetailsConfig> EngagementAfSectionDetailsConfigs { get; } = new List<EngagementAfSectionDetailsConfig>();

    public virtual MasterApprovalStatus? EngagementApprovalStatus { get; set; }

    public virtual ICollection<EngagementBranchDetail> EngagementBranchDetails { get; } = new List<EngagementBranchDetail>();

    public virtual ICollection<EngagementChecklistResponse> EngagementChecklistResponses { get; } = new List<EngagementChecklistResponse>();

    public virtual ICollection<EngagementChecklistStatus> EngagementChecklistStatuses { get; } = new List<EngagementChecklistStatus>();

    public virtual ICollection<EngagementDetailsWorklist> EngagementDetailsWorklists { get; } = new List<EngagementDetailsWorklist>();

    public virtual ICollection<EngagementErrorLog> EngagementErrorLogs { get; } = new List<EngagementErrorLog>();

    public virtual MasterRiskClassification? EngagementRiskClassification { get; set; }

    public virtual MasterEngagementUserStatus? EngagementStatus { get; set; }

    public virtual ICollection<EngagementTeamDetail> EngagementTeamDetails { get; } = new List<EngagementTeamDetail>();

    public virtual MasterEngagementType? EngagementType { get; set; }

    public virtual MasterLegalStatus? LegalStatus { get; set; }
}
