using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterSampleQuestion
{
    public string QuestionId { get; set; } = null!;

    public string? Question { get; set; }

    public string? QuestionCategory { get; set; }
}
