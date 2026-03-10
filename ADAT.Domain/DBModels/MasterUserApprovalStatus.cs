using ADAT.Domain.DBModels;
using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class MasterUserApprovalStatus
{
    public int Id { get; set; }

    public string? Status { get; set; }

    public virtual ICollection<UserDetail> UserDetails { get; } = new List<UserDetail>();

    public virtual ICollection<UserRequestApproval> UserRequestApprovals { get; } = new List<UserRequestApproval>();
}
