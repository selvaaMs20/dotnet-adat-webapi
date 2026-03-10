using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementAfSingOffClosedComment
{
    public int CommentId { get; set; }

    public int? SignOffId { get; set; }

    public string? ReviewComment { get; set; }

    public DateTime? ReviewedTimeStamp { get; set; }

    public string? ReviewedByUserId { get; set; }

    public string? ResponseThread { get; set; }

    public Guid? ReviewId { get; set; }

    public virtual EngagementAfSignOffDetail? SignOff { get; set; }
}
