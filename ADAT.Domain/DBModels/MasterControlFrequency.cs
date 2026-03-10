using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterControlFrequency
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<EngagementControlDetail> EngagementControlDetails { get; } = new List<EngagementControlDetail>();
}
