using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementAfSectionAllocation
{
    public int Id { get; set; }

    public int? EngagementDetailsId { get; set; }

    public string? EngagementCode { get; set; }

    public int? EngAfsectionConfigId { get; set; }

    public int? EngagementRoleId { get; set; }

    public string? UserId { get; set; }

    public int? Status { get; set; }

    public virtual EngagementAfSectionConfig? EngAfsectionConfig { get; set; }

    public virtual EngagementDetail? EngagementDetails { get; set; }

    public virtual MasterEngagementAuditFileConfigRole? EngagementRole { get; set; }
}
