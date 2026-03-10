using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementRiskUau
{
    public string AppId { get; set; } = null!;

    public string AppDb { get; set; } = null!;

    public string AppDbdescription { get; set; } = null!;

    public string Dbdetail { get; set; } = null!;

    public string Osdetail { get; set; } = null!;

    public string AuthMechanism { get; set; } = null!;

    public string Nature { get; set; } = null!;

    public string SourceCode { get; set; } = null!;

    public string Dclocation { get; set; } = null!;

    public string Cloudvendor { get; set; } = null!;

    public bool IsReportAvailable { get; set; }

    public bool IsSystemApp { get; set; }

    public string AppInterfaceDetails { get; set; } = null!;

    public bool IsNewDeployment { get; set; }

    public string EngCode { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string CreatedUserId { get; set; } = null!;

    public DateTime CreatedTimestamp { get; set; }

    public string HostingDetail { get; set; } = null!;

    public string? LastModifiedUserId { get; set; }

    public DateTime? LastModifiedTimestamp { get; set; }

    public int Id { get; set; }

    public virtual ICollection<EngagementIkfa> EngagementIkfas { get; } = new List<EngagementIkfa>();

    public virtual ICollection<EngagementItprelement> EngagementItprelements { get; } = new List<EngagementItprelement>();

    public virtual ICollection<EngagementRait> EngagementRaits { get; } = new List<EngagementRait>();
}
