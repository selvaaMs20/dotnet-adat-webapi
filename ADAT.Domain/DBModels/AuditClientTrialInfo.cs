using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class AuditClientTrialInfo
{
    public int Id { get; set; }

    public int AuditClientOnboardingId { get; set; }

    public string BeforeSnapshot { get; set; } = null!;

    public string AfterSnapshot { get; set; } = null!;

    public string? UserId { get; set; }

    public DateTime TimeStamp { get; set; }

    public string? UserName { get; set; }
}
