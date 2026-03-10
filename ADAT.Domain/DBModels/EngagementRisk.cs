using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementRisk
{
    public int Id { get; set; }

    public string EngCode { get; set; } = null!;

    public string? ItemId { get; set; }

    public string? ItemName { get; set; }

    public string ItemCategory { get; set; } = null!;

    public string? ProcessId { get; set; }

    public string? QuestionId { get; set; }

    public string? RiskId { get; set; }

    public string? RiskDescription { get; set; }

    public string? RiskCategory { get; set; }

    public string? CreatedUserId { get; set; }

    public DateTime? CreatedTimestamp { get; set; }

    public string? LastModifiedUserId { get; set; }

    public DateTime? LastModifiedTimestamp { get; set; }

    public string? LastApprovalUserId { get; set; }

    public DateTime? LastApprovalTimestamp { get; set; }

    public string? RiskType { get; set; }

    public string? Orgin { get; set; }

    public bool? Rommflag { get; set; }
}
