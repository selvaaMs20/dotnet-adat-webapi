using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class UserPersonaMenuMapping
{
    public int Id { get; set; }

    public int? PrivilegeId { get; set; }

    public int? TopNavigationMenuId { get; set; }

    public int? TopNavigationSubMenuId { get; set; }

    public virtual MasterPrivilege? Privilege { get; set; }

    public virtual TopNavigationMenuItem? TopNavigationMenu { get; set; }

    public virtual TopNavigationSubMenuItem? TopNavigationSubMenu { get; set; }
}
