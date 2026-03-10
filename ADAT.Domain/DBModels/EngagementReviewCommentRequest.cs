using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementReviewCommentRequest
{
    public int Id { get; set; }

    public int? RiskStepId { get; set; }

    public string? RiskStepCategory { get; set; }

    public string CreatedUserId { get; set; } = null!;

    public int? Status { get; set; }

    public string? ReviewDescription { get; set; }

    public bool IsDeleted { get; set; }

    public string? EngCode { get; set; }

    public DateTime LastModifiedTimestamp { get; set; }

    public string? ReviewCommentId { get; set; }

    public DateTime? CreatedTimeStamp { get; set; }

    public string? ModifiedUserId { get; set; }

    public string? ItemId { get; set; }

    public string? ItemCategory { get; set; }

    public virtual ICollection<EngagementReviewCommentResponse> EngagementReviewCommentResponses { get; } = new List<EngagementReviewCommentResponse>();
}
