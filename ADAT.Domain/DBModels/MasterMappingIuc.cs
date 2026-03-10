using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterMappingIuc
{
    public string ControlId { get; set; } = null!;

    public string IucId { get; set; } = null!;
}
