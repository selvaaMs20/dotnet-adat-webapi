using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterAssertion
{
    public string AssertionId { get; set; } = null!;

    public string? AssertionName { get; set; }

    public virtual ICollection<MasterMappingItemAssertion> MasterMappingItemAssertions { get; } = new List<MasterMappingItemAssertion>();

    public virtual ICollection<MasterMappingRiskAssertion> MasterMappingRiskAssertions { get; } = new List<MasterMappingRiskAssertion>();
}
