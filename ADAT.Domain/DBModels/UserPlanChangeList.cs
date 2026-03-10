using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class UserPlanChangeList
{
    public int Id { get; set; }

    public int? PlanChangeReqId { get; set; }

    public string? UserId { get; set; }

    public int? Status { get; set; }

    public int? FromPlan { get; set; }

    public int? ToPlan { get; set; }

    public int? CreatedBy { get; set; }

    public int? ModifiedBy { get; set; }

    public int? ApprovedBy { get; set; }

    public DateTime? CreatedDateTime { get; set; }

    public DateTime? ModifiedDateTime { get; set; }

    public virtual PlanChangeRequest? PlanChangeReq { get; set; }

    public virtual MasterApprovalStatus? StatusNavigation { get; set; }
}
