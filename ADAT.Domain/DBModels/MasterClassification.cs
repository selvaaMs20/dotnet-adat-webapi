using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterClassification
{
    public int Id { get; set; }

    public string? Classification { get; set; }

    public virtual ICollection<EngagementAssertionMapping> EngagementAssertionMappings { get; } = new List<EngagementAssertionMapping>();
}
