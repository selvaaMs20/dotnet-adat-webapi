using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterChecklistAltQuestion
{
    public int Id { get; set; }

    public string ChecklistId { get; set; } = null!;

    public string Qid { get; set; } = null!;

    public string AltQuestionDesc { get; set; } = null!;

    public string? AltExpectedResponse { get; set; }

    public virtual MasterChecklist Checklist { get; set; } = null!;
}
