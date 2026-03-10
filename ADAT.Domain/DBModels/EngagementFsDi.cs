using ADAT.Domain.DBModels;
using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class EngagementFsDi
{
    public int Id { get; set; }

    public string AbitemId { get; set; } = null!;

    public int ItpritemId { get; set; }

    public string ItemCategory { get; set; } = null!;

    public string DesTestingConc { get; set; } = null!;

    public string ImplTestingConc { get; set; } = null!;

    public string RiskAssociated { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string CreatedUserId { get; set; } = null!;

    public DateTime CreatedTimestamp { get; set; }

    public string LastModifiedUserid { get; set; } = null!;

    public DateTime LastModifiedTimestamp { get; set; }

    public string LastApprovalUserid { get; set; } = null!;

    public DateTime LastApprovalTimestamp { get; set; }
}
