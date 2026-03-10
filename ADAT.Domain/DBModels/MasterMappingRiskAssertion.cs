using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterMappingRiskAssertion
{
    public string? ItemId { get; set; }

    public string? ItemName { get; set; }

    public string? AudStd { get; set; }

    public string? RiskId { get; set; }

    public string? AssertionId { get; set; }

    public string? Itelement { get; set; }

    public string? Itdomain { get; set; }

    public int Id { get; set; }

    public virtual MasterAssertion? Assertion { get; set; }

    public virtual MasterRisk? Risk { get; set; }
}
