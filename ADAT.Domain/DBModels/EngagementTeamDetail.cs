using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementTeamDetail
{
    public int Id { get; set; }

    public int? EngagementDesignationId { get; set; }

    public int? EngagementDetailsId { get; set; }

    public string? UserId { get; set; }

    public string? EngagementCode { get; set; }

    public int? Status { get; set; }

    public virtual MasterEngagementRole? EngagementDesignation { get; set; }

    public virtual EngagementDetail? EngagementDetails { get; set; }
}
