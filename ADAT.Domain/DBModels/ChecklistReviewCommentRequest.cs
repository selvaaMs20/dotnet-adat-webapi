using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class ChecklistReviewCommentRequest
{
    public int? Id { get; set; }

    public string? ChecklistId { get; set; }

    public string? EngCode { get; set; }

    public string CreatedUserId { get; set; } = null!;

    public int? Status { get; set; }

    public bool IsDeleted { get; set; }

    public string? ReviewDesc { get; set; }

    public string? ReviewCommentId { get; set; }
}
