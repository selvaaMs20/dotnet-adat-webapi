using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterProcess
{
    public string ProcessId { get; set; } = null!;

    public string? ProcessName { get; set; }

    public virtual ICollection<MasterMappingQuestion> MasterMappingQuestions { get; } = new List<MasterMappingQuestion>();

    public virtual ICollection<MasterMappingRisk> MasterMappingRisks { get; } = new List<MasterMappingRisk>();
}
