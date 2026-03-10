using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterMappingSt
{
    public int Id { get; set; }

    public string? RiskId { get; set; }

    public string? Stid { get; set; }
}
