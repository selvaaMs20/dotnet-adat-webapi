using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterEngagementType
{
    public int Id { get; set; }

    public string? EngType { get; set; }

    public string? TypeDescription { get; set; }

    public virtual ICollection<EngagementDetail> EngagementDetails { get; } = new List<EngagementDetail>();

    public virtual ICollection<MappingEngagementTypeAccountingStandard> MappingEngagementTypeAccountingStandards { get; } = new List<MappingEngagementTypeAccountingStandard>();

    public virtual ICollection<MasterBasePackRuleSet> MasterBasePackRuleSets { get; } = new List<MasterBasePackRuleSet>();
}
