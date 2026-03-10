using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementAssertionMapping
{
    public int Id { get; set; }

    public string? EngCode { get; set; }

    public string? ItemId { get; set; }

    public string? ItemName { get; set; }

    public string? ItemCategory { get; set; }

    public int? ClassificationId { get; set; }

    public string? AssertionId { get; set; }

    public string? RiskId { get; set; }

    public virtual MasterClassification? Classification { get; set; }
}
