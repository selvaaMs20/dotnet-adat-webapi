using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class PlanchangeRequestApproval
{
    public int Id { get; set; }

    public int? PlanchangeRequestId { get; set; }

    public string? ApprovalUserId { get; set; }

    public DateTime? ApprovalTimeStamp { get; set; }

    public int? Versions { get; set; }

    public string? Comments { get; set; }

    public int? StatusId { get; set; }

    public string? ApprovalUserName { get; set; }

    public virtual PlanChangeRequest? PlanchangeRequest { get; set; }
}
