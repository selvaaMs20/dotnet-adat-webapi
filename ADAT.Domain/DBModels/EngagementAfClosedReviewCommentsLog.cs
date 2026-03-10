using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementAfClosedReviewCommentsLog
{
    public int Id { get; set; }

    public string EngagementCode { get; set; } = null!;

    public int? EngagementDetailsId { get; set; }

    public int? DocumentNumber { get; set; }

    public string? DocumentName { get; set; }

    public int? ReviewId { get; set; }

    public int? SignoffVersionId { get; set; }

    public string? Comment { get; set; }

    public DateTime? CreatedTimestamp { get; set; }

    public DateTime? ModifiedTimestamp { get; set; }

    public int? ReviewStatus { get; set; }

    public string? ReviewerUserId { get; set; }

    public string? ReviewerType { get; set; }

    public string? ResponsesThread { get; set; }
}
