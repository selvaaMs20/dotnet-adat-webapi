using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterAfBasePack
{
    public int Id { get; set; }

    public string? BasePackCode { get; set; }

    public string? BasePackName { get; set; }

    public virtual ICollection<EngagementDetail> EngagementDetails { get; } = new List<EngagementDetail>();

    public virtual ICollection<EngagementRiskConfiguration> EngagementRiskConfigurations { get; } = new List<EngagementRiskConfiguration>();

    public virtual ICollection<MasterAfBasePackSectionConfig> MasterAfBasePackSectionConfigs { get; } = new List<MasterAfBasePackSectionConfig>();

    public virtual ICollection<MasterBasePackRuleSet> MasterBasePackRuleSets { get; } = new List<MasterBasePackRuleSet>();
}
