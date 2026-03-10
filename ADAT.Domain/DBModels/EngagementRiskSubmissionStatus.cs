using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementRiskSubmissionStatus
{
    public int Id { get; set; }

    public string? EngCode { get; set; }

    public int? PackId { get; set; }

    public string? ItemId { get; set; }

    public string? ItemCategory { get; set; }

    public string? ItemName { get; set; }

    public string? RiskProcess { get; set; }

    public int? Status { get; set; }

    public string? SubmissionUserId { get; set; }

    public DateTime? SubmissionTimeStamp { get; set; }

    public int? RoleId { get; set; }
}
