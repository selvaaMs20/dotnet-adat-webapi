using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EnagementAfReviewCommentsCnt
{
    public int Id { get; set; }

    public string EngagementCode { get; set; } = null!;

    public int? EngagementDetailsId { get; set; }

    public int? DocumentNumber { get; set; }

    public string? DocumentName { get; set; }

    public int? TotalReviewComments { get; set; }

    public int? SignoffVersionId { get; set; }

    public int? TotalReviewClosedComments { get; set; }

    public bool? DeleteFlg { get; set; }
}
