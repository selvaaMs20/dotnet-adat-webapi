using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class FirmUserRequest
{
    public int Id { get; set; }

    public string RequestType { get; set; } = null!;

    public int RequestId { get; set; }

    public string? UserName { get; set; }

    public string UserMailId { get; set; } = null!;

    public string? PhoneNo { get; set; }

    public string? UserInitials { get; set; }

    public int DesignationId { get; set; }

    public string CreatedUserId { get; set; } = null!;

    public DateTime? CreatedTimeStamp { get; set; }

    public string? LastModifiedUserId { get; set; }

    public DateTime? LastModifiedTimeStamp { get; set; }

    public string? LastApprovalUserId { get; set; }

    public DateTime? LastApprovalTimeStamp { get; set; }

    public virtual MasterDesignation Designation { get; set; } = null!;
}
