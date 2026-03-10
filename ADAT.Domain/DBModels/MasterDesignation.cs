using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterDesignation
{
    public string Designation { get; set; } = null!;

    public int Id { get; set; }

    public virtual ICollection<AdatdesignationPrivilege> AdatdesignationPrivileges { get; } = new List<AdatdesignationPrivilege>();

    public virtual ICollection<AuditFirmRequest> AuditFirmRequestAdmin1Designations { get; } = new List<AuditFirmRequest>();

    public virtual ICollection<AuditFirmRequest> AuditFirmRequestAdmin2Designations { get; } = new List<AuditFirmRequest>();

    public virtual ICollection<AuditFirmRequest> AuditFirmRequestAdmin3Designations { get; } = new List<AuditFirmRequest>();

    public virtual ICollection<FirmUserRequest> FirmUserRequests { get; } = new List<FirmUserRequest>();

    public virtual ICollection<UserDesignationPrivilegeMapping> UserDesignationPrivilegeMappings { get; } = new List<UserDesignationPrivilegeMapping>();

    public virtual ICollection<UserRequest> UserRequests { get; } = new List<UserRequest>();
}
