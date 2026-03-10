using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementErrorLog
{
    public int Id { get; set; }

    public string? Process { get; set; }

    public string? AuditFirmCode { get; set; }

    public int? EngagementDetailsId { get; set; }

    public string? EngagementCode { get; set; }

    public string? Error { get; set; }

    public virtual EngagementDetail? EngagementDetails { get; set; }
}
