using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementAfSignOffDetail
{
    public int Id { get; set; }

    public string EngagementCode { get; set; } = null!;

    public string? DocumentNumber { get; set; }

    public int? SignOffVersionId { get; set; }

    public string? SignedUserMailId { get; set; }

    public DateTime? SignedOffTimeStamp { get; set; }

    public int? TotalReviewComments { get; set; }

    public int? TotalReviewCommentsClosed { get; set; }

    public bool? DeleteFlag { get; set; }

    public string? DocumentUrl { get; set; }

    public virtual ICollection<EngagementAfSignOffDiscrepancy> EngagementAfSignOffDiscrepancies { get; } = new List<EngagementAfSignOffDiscrepancy>();

    public virtual ICollection<EngagementAfSingOffClosedComment> EngagementAfSingOffClosedComments { get; } = new List<EngagementAfSingOffClosedComment>();

    public virtual ICollection<EngagementAfSingOffOpenComment> EngagementAfSingOffOpenComments { get; } = new List<EngagementAfSingOffOpenComment>();
}
