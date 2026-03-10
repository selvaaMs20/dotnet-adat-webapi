using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterMappingControl
{
    public int Id { get; set; }

    public string? RiskId { get; set; }

    public string? ControlId { get; set; }
}
