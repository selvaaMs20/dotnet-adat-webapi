using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterQuestion
{
    public string QuestionId { get; set; } = null!;

    public string? Question { get; set; }

    public string? QuestionCategory { get; set; }

    public virtual ICollection<MasterMappingQuestion> MasterMappingQuestions { get; } = new List<MasterMappingQuestion>();
}
