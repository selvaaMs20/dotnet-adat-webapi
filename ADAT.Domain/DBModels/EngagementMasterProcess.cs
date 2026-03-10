using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class EngagementMasterProcess
{
    public string ProcessId { get; set; } = null!;

    public string? ProcessName { get; set; }

    public string ClientId { get; set; } = null!;
}
