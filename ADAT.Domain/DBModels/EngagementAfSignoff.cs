using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementAfSignoff
{
    public int Id { get; set; }

    public string EngagementCode { get; set; } = null!;

    public int? DocumentNumber { get; set; }

    public int? SignoffVersionId { get; set; }

    public string? UserId { get; set; }

    public DateTime? SignoffTimestamp { get; set; }
}
