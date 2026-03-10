using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementRait
{
    public int Id { get; set; }

    public string AppId { get; set; } = null!;

    public string? Pervasivness { get; set; }

    public string? VolumeTrans { get; set; }

    public string? AutoControls { get; set; }

    public string? AutoReports { get; set; }

    public string? HistoryOfErrors { get; set; }

    public string? Itstatus { get; set; }

    public string? NoOfUsers { get; set; }

    public string? Complexity { get; set; }

    public string? Modification { get; set; }

    public string? DataMig { get; set; }

    public string? SisJobs { get; set; }

    public bool? IsWebFacing { get; set; }

    public bool? IsAuditTrial { get; set; }

    public string? Raitclassification { get; set; }

    public string? Factors { get; set; }

    public string? EngCode { get; set; }

    public int UauappId { get; set; }

    public string? LastModifiedUserId { get; set; }

    public DateTime? LastModifiedTimestamp { get; set; }

    public string? CreatedUserId { get; set; }

    public DateTime? CreatedTimestamp { get; set; }

    public virtual EngagementRiskUau Uauapp { get; set; } = null!;
}
