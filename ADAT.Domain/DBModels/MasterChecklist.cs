using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterChecklist
{
    public int Id { get; set; }

    public string ChecklistId { get; set; } = null!;

    public string? ChecklistName { get; set; }

    public int? NoAltQuestionsConf { get; set; }

    public virtual ICollection<EngagementChecklistResponse> EngagementChecklistResponses { get; } = new List<EngagementChecklistResponse>();

    public virtual ICollection<EngagementChecklistStatus> EngagementChecklistStatuses { get; } = new List<EngagementChecklistStatus>();

    public virtual ICollection<MasterChecklistAltQuestion> MasterChecklistAltQuestions { get; } = new List<MasterChecklistAltQuestion>();

    public virtual ICollection<MasterChecklistQuestion> MasterChecklistQuestions { get; } = new List<MasterChecklistQuestion>();

    public virtual ICollection<MasterChecklistType> MasterChecklistTypes { get; } = new List<MasterChecklistType>();
}
