using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class UserRequest
{
    public int Id { get; set; }

    public string? ParentRequestId { get; set; }

    public string UserName { get; set; } = null!;

    public string UserMailId { get; set; } = null!;

    public string? PhoneNo { get; set; }

    public int? UserTypeId { get; set; }

    public int? PrivilegeId { get; set; }

    public int? DesignationId { get; set; }

    public int? UserStatusId { get; set; }

    public int? FirmDetailsId { get; set; }

    public int? ApprovalStatusId { get; set; }

    public string? ApproverId { get; set; }

    public string FirmRegistrationNumber { get; set; } = null!;

    public string CreatedUserId { get; set; } = null!;

    public DateTime? CreatedTimeStamp { get; set; }

    public string? LastModifieduserId { get; set; }

    public DateTime? LastModifiedTimeStamp { get; set; }

    public string? LastApprovalUserId { get; set; }

    public DateTime? LastApprovalTimeStamp { get; set; }

    public string ChildRequestId { get; set; } = null!;

    public string? CreatedUserName { get; set; }

    public string? ApproverName { get; set; }

    public string UserInitials { get; set; } = null!;

    public int? ServiceId { get; set; }

    public virtual MasterDesignation? Designation { get; set; }

    public virtual AuditFirmDetail? FirmDetails { get; set; }

    public virtual UserRequestWorkList? ParentRequest { get; set; }

    public virtual MasterPrivilege? Privilege { get; set; }

    public virtual MasterService? Service { get; set; }

    public virtual ICollection<UserRequestApproval> UserRequestApprovals { get; } = new List<UserRequestApproval>();

    public virtual MasterUserStatus? UserStatus { get; set; }

    public virtual MasterUserType? UserType { get; set; }
}
