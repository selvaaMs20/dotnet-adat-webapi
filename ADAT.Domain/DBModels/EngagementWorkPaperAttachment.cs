using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementWorkPaperAttachment
{
    public int Id { get; set; }

    public string EngCode { get; set; } = null!;

    public string? ItemId { get; set; }

    public string RiskProcess { get; set; } = null!;

    public string Url { get; set; } = null!;

    public string? CreatedUserId { get; set; }

    public DateTime? CreatedTimestamp { get; set; }

    public string? LastModifiedUserId { get; set; }

    public DateTime? LastModifiedTimestamp { get; set; }

    public string? ControlId { get; set; }
}
