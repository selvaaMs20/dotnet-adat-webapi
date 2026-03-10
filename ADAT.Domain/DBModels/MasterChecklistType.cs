using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterChecklistType
{
    public int Id { get; set; }

    public string AudStd { get; set; } = null!;

    public string AccStd { get; set; } = null!;

    public string LegalStatus { get; set; } = null!;

    public string PackId { get; set; } = null!;

    public string ChecklistId { get; set; } = null!;

    public string DocId { get; set; } = null!;

    public virtual MasterChecklist Checklist { get; set; } = null!;
}
