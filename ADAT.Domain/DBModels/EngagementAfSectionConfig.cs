using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementAfSectionConfig
{
    public int Id { get; set; }

    public bool? MaterialSignificanceFlg { get; set; }

    public bool? QualitativeSignificanceFlg { get; set; }

    public bool? ControlRelianceFlg { get; set; }

    public string? PreliminaryAmount { get; set; }

    public bool? SubTestFlg { get; set; }

    public string? AggregatesMaterialityRemarks { get; set; }

    public int EngagementDetailsId { get; set; }

    public string? EngagementFileId { get; set; }

    public int? AfBasePackSectionConfigId { get; set; }

    public bool? TbinclusionFlg { get; set; }

    public bool? InscopeFlg { get; set; }

    public string? SectionCode { get; set; }

    public string? SectionName { get; set; }

    public string? PrimaryChapterNo { get; set; }

    public string? SecondaryChapterNo { get; set; }

    public string? SectionCategory { get; set; }

    public string? SectionType { get; set; }

    public int? PackId { get; set; }

    public string? RuleId { get; set; }

    public string? AuditInScope { get; set; }

    public bool? ItCtrlsApplicableFlg { get; set; }

    public int? UserRights { get; set; }

    public bool? RemFlg { get; set; }

    public bool? ResFlg { get; set; }

    public virtual MasterAfBasePackSectionConfig? AfBasePackSectionConfig { get; set; }

    public virtual ICollection<EngagementAfDocumentAccess> EngagementAfDocumentAccesses { get; } = new List<EngagementAfDocumentAccess>();

    public virtual ICollection<EngagementAfSectionAllocation> EngagementAfSectionAllocations { get; } = new List<EngagementAfSectionAllocation>();

    public virtual ICollection<EngagementAfSectionDetailsAllocation> EngagementAfSectionDetailsAllocations { get; } = new List<EngagementAfSectionDetailsAllocation>();

    public virtual ICollection<EngagementAfSectionDetailsConfig> EngagementAfSectionDetailsConfigs { get; } = new List<EngagementAfSectionDetailsConfig>();

    public virtual EngagementDetail EngagementDetails { get; set; } = null!;
}
