using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterAfBasePackSectionConfig
{
    public int Id { get; set; }

    public int? PackId { get; set; }

    public string? SectionCode { get; set; }

    public string? SectionName { get; set; }

    public string? SectionType { get; set; }

    public string? PrimaryChapterNo { get; set; }

    public string? SecondaryChapterNo { get; set; }

    public string? SectionCategory { get; set; }

    public bool? TbflgInclusion { get; set; }

    public bool? MaterialSignificanceFlgInclusion { get; set; }

    public bool? QualitativeSignificanceFlgInclusion { get; set; }

    public bool? ControlRelianceFlgInclusion { get; set; }

    public bool? InscopeFlgInclusion { get; set; }

    public string? ExclusionRuleId { get; set; }

    public bool? ItctrlsApplicableFlg { get; set; }

    public bool? TbUi { get; set; }

    public bool? MaterialUi { get; set; }

    public bool? QualUi { get; set; }

    public bool? CtrlRelUi { get; set; }

    public bool? InScopeUi { get; set; }

    public string? RuleId { get; set; }

    public string? AuditInScope { get; set; }

    public int? UserRights { get; set; }

    public virtual ICollection<EngagementAfSectionConfig> EngagementAfSectionConfigs { get; } = new List<EngagementAfSectionConfig>();

    public virtual MasterAfBasePack? Pack { get; set; }
}
