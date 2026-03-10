using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterRiskStepStatus
{
    public int Id { get; set; }

    public string? Status { get; set; }

    public string? StatusDescription { get; set; }

    public int? Order { get; set; }

    public virtual ICollection<EngagementUabUp> EngagementUabUps { get; } = new List<EngagementUabUp>();
}
