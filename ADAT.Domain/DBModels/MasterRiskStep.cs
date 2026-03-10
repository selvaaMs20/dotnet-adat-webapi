using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterRiskStep
{
    public int Id { get; set; }

    public string RiskStepName { get; set; } = null!;
}
