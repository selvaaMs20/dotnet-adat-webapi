using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterEngagementRole
{
    public int Id { get; set; }

    public string? RoleName { get; set; }

    public virtual ICollection<EngagementTeamDetail> EngagementTeamDetails { get; } = new List<EngagementTeamDetail>();
}
