using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementReviewCommentResponse
{
    public int Id { get; set; }

    public int? ReviewReqId { get; set; }

    public string? Response { get; set; }

    public string? UserId { get; set; }

    public bool? IsDeleted { get; set; }

    public string? EngCode { get; set; }

    public DateTime? LastModifiedTimestamp { get; set; }

    public virtual EngagementReviewCommentRequest? ReviewReq { get; set; }
}
