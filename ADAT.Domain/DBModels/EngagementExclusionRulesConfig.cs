using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementExclusionRulesConfig
{
    public int Id { get; set; }

    public string? EngagamentCode { get; set; }

    public int? EngDetailsId { get; set; }

    public string? ExclusionRuleId { get; set; }

    public bool? ApplicableFlg { get; set; }
}
