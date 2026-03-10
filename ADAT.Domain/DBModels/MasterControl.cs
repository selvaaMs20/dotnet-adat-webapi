using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterControl
{
    public string ControlId { get; set; } = null!;

    public string? ControlDescription { get; set; }
}
