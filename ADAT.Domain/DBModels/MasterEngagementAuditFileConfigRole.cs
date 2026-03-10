using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterEngagementAuditFileConfigRole
{
    public int Id { get; set; }

    public string? RoleName { get; set; }

    public virtual ICollection<EngagementAfSectionAllocation> EngagementAfSectionAllocations { get; } = new List<EngagementAfSectionAllocation>();
}
