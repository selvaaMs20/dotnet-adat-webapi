using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterApplicableAuditingStandard
{
    public int Id { get; set; }

    public string? Value { get; set; }

    public string? Acronym { get; set; }

    public virtual ICollection<EngagementDetail> EngagementDetails { get; } = new List<EngagementDetail>();

    public virtual ICollection<MappingAuditingStandardsAccountingStandard> MappingAuditingStandardsAccountingStandards { get; } = new List<MappingAuditingStandardsAccountingStandard>();

    public virtual ICollection<MasterBasePackRuleSet> MasterBasePackRuleSets { get; } = new List<MasterBasePackRuleSet>();
}
