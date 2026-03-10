using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class AdatdesignationPrivilege
{
    public int Id { get; set; }

    public int DesignationId { get; set; }

    public int PrivilegeId { get; set; }

    public virtual MasterDesignation Designation { get; set; } = null!;

    public virtual MasterPrivilege Privilege { get; set; } = null!;
}
