using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class PlanChangeRequest
{
    public int Id { get; set; }

    public int FirmId { get; set; }

    public int? Status { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? ApprovedBy { get; set; }

    public DateTime? CreatedDateTime { get; set; }

    public DateTime? ModifiedDateTime { get; set; }

    public string Type { get; set; } = null!;

    public string Code { get; set; } = null!;

    public string? Reason { get; set; }

    public virtual ICollection<PlanchangeRequestApproval> PlanchangeRequestApprovals { get; } = new List<PlanchangeRequestApproval>();

    public virtual ICollection<UserChangeRequest> UserChangeRequests { get; } = new List<UserChangeRequest>();

    public virtual ICollection<UserPlanChangeList> UserPlanChangeLists { get; } = new List<UserPlanChangeList>();
}
