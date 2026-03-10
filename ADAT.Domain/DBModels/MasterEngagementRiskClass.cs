using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterEngagementRiskClass
{
    public int Id { get; set; }

    public string? Risk { get; set; }

    public virtual ICollection<EngagementDetail> EngagementDetails { get; } = new List<EngagementDetail>();
}
