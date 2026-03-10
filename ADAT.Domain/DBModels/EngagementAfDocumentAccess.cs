using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementAfDocumentAccess
{
    public int Id { get; set; }

    public int? EngagementDetailsId { get; set; }

    public string? EngagementCode { get; set; }

    public int? EngAfsectionConfigId { get; set; }

    public string? DocumentName { get; set; }

    public int? DocumentNumber { get; set; }

    public string? UserId { get; set; }

    public virtual EngagementAfSectionConfig? EngAfsectionConfig { get; set; }

    public virtual EngagementDetail? EngagementDetails { get; set; }
}
