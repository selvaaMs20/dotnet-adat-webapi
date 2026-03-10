using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementChecklistResponse
{
    public int Id { get; set; }

    public int EngId { get; set; }

    public string ChecklistId { get; set; } = null!;

    public string Qid { get; set; } = null!;

    public string QuestionDesc { get; set; } = null!;

    public string? SelectedResponse { get; set; }

    public string? ExpectedResponse { get; set; }

    public string? GuidanceNote { get; set; }

    public string? Remarks { get; set; }

    public DateTime? CreatedTimestamp { get; set; }

    public string? CreatedUserId { get; set; }

    public DateTime? LastModifiedTimestamp { get; set; }

    public string? LastModifiedUserId { get; set; }

    public bool? IsAlternate { get; set; }

    public virtual MasterChecklist Checklist { get; set; } = null!;

    public virtual EngagementDetail Eng { get; set; } = null!;
}
