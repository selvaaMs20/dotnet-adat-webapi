using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementApIpedetail
{
    public int Id { get; set; }

    public string? EngCode { get; set; }

    public string? Ipeid { get; set; }

    public string? Ipedescription { get; set; }

    public string? Ipesource { get; set; }

    public string? Origin { get; set; }

    public string? CreatedUserId { get; set; }

    public DateTime? CreatedTimeStamp { get; set; }

    public string? LastModifiedUserId { get; set; }

    public DateTime? LastModifiedTimeStamp { get; set; }

    public string? ItemId { get; set; }

    public string? ItemCategory { get; set; }

    public string? Stid { get; set; }
}
