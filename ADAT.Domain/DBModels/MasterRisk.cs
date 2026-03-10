using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterRisk
{
    public string RiskId { get; set; } = null!;

    public string? RiskDescription { get; set; }

    public string? RiskCat { get; set; }

    public virtual ICollection<MasterMappingRiskAssertion> MasterMappingRiskAssertions { get; } = new List<MasterMappingRiskAssertion>();

    public virtual ICollection<MasterMappingRisk> MasterMappingRisks { get; } = new List<MasterMappingRisk>();
}
