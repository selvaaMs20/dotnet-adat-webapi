using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementRiskConfiguration
{
    public int Id { get; set; }

    public string? EngagementCode { get; set; }

    public int? PackId { get; set; }

    public string? SectionNo { get; set; }

    public bool? Uabapplicability { get; set; }

    public bool? Upapplicability { get; set; }

    public bool? Ucapplicability { get; set; }

    public bool? Apastapplicability { get; set; }

    public bool? Diapplicability { get; set; }

    public bool? Oetapplicability { get; set; }

    public bool? Stapplicability { get; set; }

    public bool? Rapapplicability { get; set; }

    public bool? Apaoeapplicability { get; set; }

    public bool? UitlUaeapplicability { get; set; }

    public bool? UitlKfaapplicability { get; set; }

    public bool? UitlRaitapplicability { get; set; }

    public virtual MasterAfBasePack? Pack { get; set; }
}
