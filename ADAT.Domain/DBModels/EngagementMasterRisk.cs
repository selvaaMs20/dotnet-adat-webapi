using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class EngagementMasterRisk
{
    public string RiskId { get; set; } = null!;

    public string? RiskDescription { get; set; }

    public string? RiskCat { get; set; }

    public string ClientId { get; set; } = null!;
}
