using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterEngagementUserStatus
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<EngagementDetail> EngagementDetails { get; } = new List<EngagementDetail>();
}
