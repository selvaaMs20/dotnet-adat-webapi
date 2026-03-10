using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementAfSignOffDiscrepancy
{
    public int DiscrepancyId { get; set; }

    public int? SignOffId { get; set; }

    public string? Type { get; set; }

    public int? NoOfSheets { get; set; }

    public int? Count { get; set; }

    public virtual EngagementAfSignOffDetail? SignOff { get; set; }
}
