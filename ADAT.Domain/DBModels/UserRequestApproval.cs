using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class UserRequestApproval
{
    public int Id { get; set; }

    public string? ChildRequestId { get; set; }

    public string? ApprovalUserId { get; set; }

    public DateTime? ApprovalTimeStamp { get; set; }

    public int? Versions { get; set; }

    public string? Comment { get; set; }

    public int? StatusId { get; set; }

    public string? ApprovalUserName { get; set; }

    public virtual UserRequest? ChildRequest { get; set; }

    public virtual MasterApprovalStatus? Status { get; set; }
}
