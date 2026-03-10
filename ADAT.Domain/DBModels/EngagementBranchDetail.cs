using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementBranchDetail
{
    public int Id { get; set; }

    public int? AuditFirmClientDetailsId { get; set; }

    public int? EngagementDetailsId { get; set; }

    public string? BranchLocation { get; set; }

    public string? EngagementCode { get; set; }

    public string? BranchCode { get; set; }

    public int? BranchType { get; set; }

    public int? IsTbsetUp { get; set; }

    public int? ProcessStatus { get; set; }

    public int? SaStatus { get; set; }

    public int? CfsStatus { get; set; }

    public bool? IsTestingSheetGenerated { get; set; }

    public bool? IsPapgenerated { get; set; }

    public bool? IsCapgenerated { get; set; }

    public virtual AuditFirmClientDetail? AuditFirmClientDetails { get; set; }

    public virtual EngagementDetail? EngagementDetails { get; set; }
}
