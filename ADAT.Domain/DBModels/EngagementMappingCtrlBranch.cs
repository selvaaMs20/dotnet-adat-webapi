using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementMappingCtrlBranch
{
    public int Id { get; set; }

    public string? EngCode { get; set; }

    public string? RiskId { get; set; }

    public string? CtrlId { get; set; }

    public int? BranchId { get; set; }
}
