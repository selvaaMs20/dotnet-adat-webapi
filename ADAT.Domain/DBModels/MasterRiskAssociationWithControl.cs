using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterRiskAssociationWithControl
{
    public int Id { get; set; }

    public string? Type { get; set; }

    public virtual ICollection<EngagementDi> EngagementDis { get; } = new List<EngagementDi>();
}
