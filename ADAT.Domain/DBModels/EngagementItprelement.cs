using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementItprelement
{
    public int Id { get; set; }

    public int UauappId { get; set; }

    public string? ItprocessName { get; set; }

    public string? Engcode { get; set; }

    public virtual EngagementRiskUau Uauapp { get; set; } = null!;
}
