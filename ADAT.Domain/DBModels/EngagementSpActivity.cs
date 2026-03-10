using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementSpActivity
{
    public int Id { get; set; }

    public string? EngagementActivityType { get; set; }

    public int? EngagementId { get; set; }

    public string? EngagementCode { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedTimeStamp { get; set; }

    public int? EngagementActivityId { get; set; }

    public string? SiteUrl { get; set; }

    public string? Users { get; set; }

    public int? Priority { get; set; }

    public string? Partners { get; set; }
}
