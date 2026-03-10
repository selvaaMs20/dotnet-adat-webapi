using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class AuditEngagementTrialInfo
{
    public int Id { get; set; }

    public int? EngagementDetailsId { get; set; }

    public string? BeforeSnapshot { get; set; }

    public string? AfterSnapshot { get; set; }

    public string? UserId { get; set; }

    public DateTime? TimeStamp { get; set; }

    public virtual EngagementDetail? EngagementDetails { get; set; }
}
