using ADAT.Domain.DBModels;
using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class EngagementAuditFileConfig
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

    public virtual ICollection<EngagementAuditFileDocumentAccess> EngagementAuditFileDocumentAccesses { get; } = new List<EngagementAuditFileDocumentAccess>();

    public virtual ICollection<EngagementAuditFileSectionAllocation> EngagementAuditFileSectionAllocations { get; } = new List<EngagementAuditFileSectionAllocation>();

    public virtual EngagementDetail EngagementDetails { get; set; } = null!;
}
