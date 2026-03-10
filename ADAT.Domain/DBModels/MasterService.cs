using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterService
{
    public int Id { get; set; }

    public string? ServiceName { get; set; }

    public string? Description { get; set; }

    public int? DisplayOrder { get; set; }

    public bool? SubscriptionApplicablity { get; set; }

    public virtual ICollection<AuditFirmRequest> AuditFirmRequestService1Navigations { get; } = new List<AuditFirmRequest>();

    public virtual ICollection<AuditFirmRequest> AuditFirmRequestService2Navigations { get; } = new List<AuditFirmRequest>();

    public virtual ICollection<AuditFirmRequest> AuditFirmRequestService3Navigations { get; } = new List<AuditFirmRequest>();

    public virtual ICollection<AuditFirmService> AuditFirmServices { get; } = new List<AuditFirmService>();

    public virtual ICollection<UserChangeRequest> UserChangeRequests { get; } = new List<UserChangeRequest>();

    public virtual ICollection<UserDetail> UserDetails { get; } = new List<UserDetail>();

    public virtual ICollection<UserPrivilege> UserPrivileges { get; } = new List<UserPrivilege>();

    public virtual ICollection<UserRequest> UserRequests { get; } = new List<UserRequest>();
}
