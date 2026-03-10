using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterEntityClassification
{
    public int Id { get; set; }

    public string Value { get; set; } = null!;

    public int? RiskGroup { get; set; }

    public virtual ICollection<MasterBasePackRuleSet> MasterBasePackRuleSets { get; } = new List<MasterBasePackRuleSet>();
}
