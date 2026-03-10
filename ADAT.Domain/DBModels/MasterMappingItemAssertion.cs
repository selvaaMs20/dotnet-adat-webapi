using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterMappingItemAssertion
{
    public string? ItemId { get; set; }

    public string? ItemName { get; set; }

    public string? AudStd { get; set; }

    public string? AssertionId { get; set; }

    public string? AccStd { get; set; }

    public string? LegalCategory { get; set; }

    public int Id { get; set; }

    public virtual MasterAssertion? Assertion { get; set; }
}
