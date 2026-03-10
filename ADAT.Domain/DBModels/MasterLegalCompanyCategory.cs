using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterLegalCompanyCategory
{
    public int Id { get; set; }

    public string LegalCompanyCategory { get; set; } = null!;

    public string? FullForm { get; set; }

    public virtual ICollection<MasterBasePackRuleSet> MasterBasePackRuleSets { get; } = new List<MasterBasePackRuleSet>();

    public virtual ICollection<MasterLegalStatus> MasterLegalStatuses { get; } = new List<MasterLegalStatus>();
}
