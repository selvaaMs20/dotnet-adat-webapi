using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterAfSectionRuleType
{
    public int Id { get; set; }

    public string RuleType { get; set; } = null!;

    public virtual ICollection<MasterAfCtrlRelConfig> MasterAfCtrlRelConfigs { get; } = new List<MasterAfCtrlRelConfig>();
}
