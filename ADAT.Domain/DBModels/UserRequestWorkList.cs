using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class UserRequestWorkList
{
    public int Id { get; set; }

    public string RequestId { get; set; } = null!;

    public string? RequestType { get; set; }

    public int? TotalEntries { get; set; }

    public string? RequestAssignedTo { get; set; }

    public string? CreateUserId { get; set; }

    public DateTime? CreatedTimeStamp { get; set; }

    public string? LastModifiedUserId { get; set; }

    public DateTime? LastModifiedTimeStamp { get; set; }

    public string? LastApprovalUserId { get; set; }

    public DateTime? LastApprovalTimeStamp { get; set; }

    public int? ApprovalStatusId { get; set; }

    public string? CreatedUserName { get; set; }

    public string? RequestAssignedToNames { get; set; }

    public virtual MasterApprovalStatus? ApprovalStatus { get; set; }

    public virtual ICollection<UserRequest> UserRequests { get; } = new List<UserRequest>();
}
