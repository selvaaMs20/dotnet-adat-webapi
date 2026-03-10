using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class TopNavigationSubMenuItem
{
    public int Id { get; set; }

    public int? MenuId { get; set; }

    public string? Title { get; set; }

    public string? Icon { get; set; }

    public string? UrlLink { get; set; }

    public virtual TopNavigationMenuItem? Menu { get; set; }

    public virtual ICollection<UserPersonaMenuMapping> UserPersonaMenuMappings { get; } = new List<UserPersonaMenuMapping>();
}
