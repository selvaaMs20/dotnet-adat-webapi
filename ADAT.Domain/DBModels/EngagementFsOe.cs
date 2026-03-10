using ADAT.Domain.DBModels;
using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class EngagementFsOe
{
    public int Id { get; set; }

    public string AbitemId { get; set; } = null!;

    public int ItpritemId { get; set; }

    public string ItemCategory { get; set; } = null!;

    public string ControlId { get; set; } = null!;

    public string RiskId { get; set; } = null!;

    public string OeprocId { get; set; } = null!;

    public string Nature { get; set; } = null!;

    public string Timing { get; set; } = null!;

    public string Extent { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string CreatedUserId { get; set; } = null!;

    public DateTime CreatedTimestamp { get; set; }

    public string LastModifiedUserid { get; set; } = null!;

    public DateTime LastModifiedTimestamp { get; set; }

    public string LastApprovalUserid { get; set; } = null!;

    public DateTime LastApprovalTimestamp { get; set; }
}
