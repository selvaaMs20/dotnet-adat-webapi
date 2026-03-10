using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class AuditUserTrailInfo
{
    public int Id { get; set; }

    public int AuditUserOnboardingId { get; set; }

    public string BeforeSnapshot { get; set; } = null!;

    public string AfterSnapshot { get; set; } = null!;

    public string? UserId { get; set; }

    public DateTime TimeStamp { get; set; }

    public string? UserName { get; set; }
}
