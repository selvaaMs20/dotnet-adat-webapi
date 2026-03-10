using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterItsystem
{
    public int Id { get; set; }

    public string? Itsystem { get; set; }

    public virtual ICollection<EngagementControlDetail> EngagementControlDetails { get; } = new List<EngagementControlDetail>();
}
