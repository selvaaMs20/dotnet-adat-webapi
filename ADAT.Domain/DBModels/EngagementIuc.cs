using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementIuc
{
    public int Id { get; set; }

    public string EngCode { get; set; } = null!;

    public string CtrlId { get; set; } = null!;

    public string Iucid { get; set; } = null!;

    public string? CreatedUserId { get; set; }

    public DateTime CreatedTimestamp { get; set; }

    public int? Status { get; set; }
}
