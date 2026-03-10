using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterChecklistQuestion
{
    public int Id { get; set; }

    public string ChecklistId { get; set; } = null!;

    public string Qid { get; set; } = null!;

    public string QuestionDesc { get; set; } = null!;

    public string? ExpectedResponse { get; set; }

    public string? GuidanceNote { get; set; }

    public virtual MasterChecklist Checklist { get; set; } = null!;
}
