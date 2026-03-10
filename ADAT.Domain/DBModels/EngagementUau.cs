using ADAT.Domain.DBModels;
using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class EngagementUau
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

    public virtual ICollection<EngagementItprelement> EngagementItprelements { get; } = new List<EngagementItprelement>();
}
