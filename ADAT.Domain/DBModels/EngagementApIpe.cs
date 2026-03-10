using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementApIpe
{
    public int Id { get; set; }

    public string? EngCode { get; set; }

    public string? Stid { get; set; }

    public string? Ipeid { get; set; }

    public int? Status { get; set; }

    public string? CreatedUserId { get; set; }

    public DateTime? CreatedTimeStamp { get; set; }

    public string? LastModifiedUserId { get; set; }

    public DateTime? LastModifiedTimeStamp { get; set; }
}
