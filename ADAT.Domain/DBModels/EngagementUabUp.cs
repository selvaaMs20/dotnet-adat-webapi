using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementUabUp
{
    public int Id { get; set; }

    public string? EngCode { get; set; }

    public string? ItemId { get; set; }

    public string ItemName { get; set; } = null!;

    public string ItemCategory { get; set; } = null!;

    public string? ProcessId { get; set; }

    public string? ProcessName { get; set; }

    public string? QuestionId { get; set; }

    public string? QuestionName { get; set; }

    public int? Status { get; set; }

    public string? Response { get; set; }

    public string? Orgin { get; set; }

    public string? QuestionCategory { get; set; }

    public string? CreatedUserId { get; set; }

    public DateTime? CreatedTimestamp { get; set; }

    public string? LastModifiedUserId { get; set; }

    public DateTime? LastModifiedTimestamp { get; set; }

    public string? LastApprovalUserId { get; set; }

    public DateTime? LastApprovalTimestamp { get; set; }

    public string? Attachments { get; set; }

    public virtual MasterRiskStepStatus? StatusNavigation { get; set; }
}
