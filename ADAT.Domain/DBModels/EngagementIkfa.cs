using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementIkfa
{
    public int Id { get; set; }

    public string? AppId { get; set; }

    public bool? IsAutomatedControl { get; set; }

    public bool? IsAccessSecurity { get; set; }

    public bool? Itgscope { get; set; }

    public bool? AutoCalc { get; set; }

    public bool? IsComplex { get; set; }

    public bool? IsRelevence { get; set; }

    public string? Justification { get; set; }

    public string? AccountBalance { get; set; }

    public string? EngCode { get; set; }

    public string? CreatedUserId { get; set; }

    public DateTime? CreatedTimestamp { get; set; }

    public int UauappId { get; set; }

    public string? LastModifiedUserId { get; set; }

    public DateTime? LastModifiedTimestamp { get; set; }

    public bool? SysGenRep { get; set; }

    public virtual ICollection<EngagementRiskMappedApplicationToBusiness> EngagementRiskMappedApplicationToBusinesses { get; } = new List<EngagementRiskMappedApplicationToBusiness>();

    public virtual EngagementRiskUau Uauapp { get; set; } = null!;
}
