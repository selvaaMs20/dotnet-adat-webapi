using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterPrivilege
{
    public string Adatprivileges { get; set; } = null!;

    public int Id { get; set; }

    public virtual ICollection<AdatdesignationPrivilege> AdatdesignationPrivileges { get; } = new List<AdatdesignationPrivilege>();

    public virtual ICollection<UserChangeRequest> UserChangeRequests { get; } = new List<UserChangeRequest>();

    public virtual ICollection<UserDesignationPrivilegeMapping> UserDesignationPrivilegeMappings { get; } = new List<UserDesignationPrivilegeMapping>();

    public virtual ICollection<UserPersonaMenuMapping> UserPersonaMenuMappings { get; } = new List<UserPersonaMenuMapping>();

    public virtual ICollection<UserPrivilege> UserPrivileges { get; } = new List<UserPrivilege>();

    public virtual ICollection<UserRequest> UserRequests { get; } = new List<UserRequest>();
}
