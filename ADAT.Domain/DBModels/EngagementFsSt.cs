using ADAT.Domain.DBModels;
using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class EngagementFsSt
{
    public int Id { get; set; }

    public string AbitemId { get; set; } = null!;

    public int ItpritemId { get; set; }

    public string ItemCategory { get; set; } = null!;

    public string RiskId { get; set; } = null!;

    public string Stid { get; set; } = null!;

    public string? Stdescription { get; set; }

    public string Status { get; set; } = null!;

    public string CreatedUserId { get; set; } = null!;

    public DateTime CreatedTimestamp { get; set; }

    public string LastModifiedUserId { get; set; } = null!;

    public DateTime LastModifiedTimestamp { get; set; }

    public string LastApprovalId { get; set; } = null!;

    public DateTime LastApprovalTimestamp { get; set; }

    public string Stconclusion { get; set; } = null!;
}
