using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementBranchMapping
{
    public int Id { get; set; }

    public int? ItemId { get; set; }

    public string? ItemCategory { get; set; }

    public int? BranchId { get; set; }
}
