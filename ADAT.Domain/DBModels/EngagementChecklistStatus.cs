using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementChecklistStatus
{
    public int Id { get; set; }

    public int EngId { get; set; }

    public string ChecklistId { get; set; } = null!;

    public string DocId { get; set; } = null!;

    public string? ChecklistName { get; set; }

    public bool? Applicability { get; set; }

    public bool? ComplianceStatus { get; set; }

    public string? SummaryRemarks { get; set; }

    public DateTime? CreatedTimestamp { get; set; }

    public string? CreatedUserId { get; set; }

    public DateTime? LastModifiedTimestamp { get; set; }

    public string? LastModifiedUserId { get; set; }

    public int? NoAltQuestionsConf { get; set; }

    public string? Status { get; set; }

    public virtual MasterChecklist Checklist { get; set; } = null!;

    public virtual EngagementDetail Eng { get; set; } = null!;
}
