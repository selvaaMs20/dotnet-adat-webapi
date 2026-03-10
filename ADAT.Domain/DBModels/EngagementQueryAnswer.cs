using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementQueryAnswer
{
    public int Id { get; set; }

    public int? EngagementDetailsId { get; set; }

    public string? QandAdetailsJsonDraft { get; set; }

    public string? QandAdetailsJson { get; set; }

    public virtual EngagementDetail? EngagementDetails { get; set; }
}
