using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class TopNavigationMenuItem
{
    public int Id { get; set; }

    public string? UrlLink { get; set; }

    public string? Title { get; set; }

    public string? Icon { get; set; }

    public virtual ICollection<TopNavigationSubMenuItem> TopNavigationSubMenuItems { get; } = new List<TopNavigationSubMenuItem>();

    public virtual ICollection<UserPersonaMenuMapping> UserPersonaMenuMappings { get; } = new List<UserPersonaMenuMapping>();
}
