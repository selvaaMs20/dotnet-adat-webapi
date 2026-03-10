using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementOetDetail
{
    public int Id { get; set; }

    public string? ItemId { get; set; }

    public string? ItemCategory { get; set; }

    public string? EngCode { get; set; }

    public string? OeId { get; set; }

    public string? ControlId { get; set; }

    public string? CreatedUserId { get; set; }

    public DateTime? CreatedTimestamp { get; set; }

    public string? LastModifiedUserId { get; set; }

    public DateTime? LastModifiedTimeStamp { get; set; }

    public int? Status { get; set; }

    public bool? Conclusion { get; set; }

    public string? Oedescription { get; set; }

    public string? Attachment { get; set; }
}
