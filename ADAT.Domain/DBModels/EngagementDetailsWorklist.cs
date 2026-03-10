using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementDetailsWorklist
{
    public int Id { get; set; }

    public string? ApprovalUserId { get; set; }

    public DateTime? ApprovalTimeStamp { get; set; }

    public int? EngagementDetailsId { get; set; }

    public string? Comment { get; set; }

    public int? Versions { get; set; }

    public int? StatusId { get; set; }

    public int? Level { get; set; }

    public virtual EngagementDetail? EngagementDetails { get; set; }

    public virtual MasterApprovalStatus? Status { get; set; }
}
