using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementIucDetail
{
    public int Id { get; set; }

    public string EngCode { get; set; } = null!;

    public string Iucid { get; set; } = null!;

    public string Iucdescription { get; set; } = null!;

    public string? Iucsource { get; set; }

    public int? Status { get; set; }

    public string? Origin { get; set; }

    public string? CreatedUserId { get; set; }

    public DateTime? CreatedTimeStamp { get; set; }

    public string? LastModifiedUserId { get; set; }

    public DateTime? LastModifiedTieStamp { get; set; }

    public string? ItemId { get; set; }

    public string? ItemCategory { get; set; }
}
