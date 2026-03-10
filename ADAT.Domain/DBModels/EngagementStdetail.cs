using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementStdetail
{
    public int Id { get; set; }

    public string? EngCode { get; set; }

    public string? ItemId { get; set; }

    public string? ItemCategory { get; set; }

    public string? RiskId { get; set; }

    public string? Stid { get; set; }

    public string? Stdescription { get; set; }

    public bool? Conclusion { get; set; }

    public string? Origin { get; set; }

    public string? CreatedUserId { get; set; }

    public DateTime? CreatedTimeStamp { get; set; }

    public string? LastModifiedUserId { get; set; }

    public DateTime? LastModifiedTimeStamp { get; set; }

    public int Status { get; set; }

    public string? Attachment { get; set; }

    public int? AdditionalFactor { get; set; }
}
