using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementItemAssertionMapping
{
    public int Id { get; set; }

    public string? EngCode { get; set; }

    public string ItemId { get; set; } = null!;

    public string? ItemName { get; set; }

    public string? ItemCategory { get; set; }

    public string? AssertionId { get; set; }

    public string? Justification { get; set; }
}
