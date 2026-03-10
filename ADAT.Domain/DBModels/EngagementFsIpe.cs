using ADAT.Domain.DBModels;
using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class EngagementFsIpe
{
    public int Id { get; set; }

    public string? AbitemId { get; set; }

    public int? ItpritemId { get; set; }

    public string ItemCategory { get; set; } = null!;

    public string RiskId { get; set; } = null!;

    public string Stid { get; set; } = null!;

    public string Ipeid { get; set; } = null!;

    public string? Ipedescription { get; set; }

    public string Ipesource { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string CreatedUserId { get; set; } = null!;

    public DateTime CreatedTimestamp { get; set; }

    public string LastModifiedUserId { get; set; } = null!;

    public DateTime LastModifiedTimestamp { get; set; }

    public string LastApprovalUserId { get; set; } = null!;

    public DateTime LastApprovalTimestamp { get; set; }
}
