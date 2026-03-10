using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementAfSectionDetailsAllocation
{
    public int Id { get; set; }

    public int? EngagementDetailsId { get; set; }

    public int? EngAfsectionDetailConfigId { get; set; }

    public int? UserId { get; set; }

    public int? DesignationId { get; set; }

    public int? AccessId { get; set; }

    public int? EngAfsectionConfigId { get; set; }

    public virtual EngagementAfSectionConfig? EngAfsectionConfig { get; set; }

    public virtual EngagementDetail? EngagementDetails { get; set; }
}
