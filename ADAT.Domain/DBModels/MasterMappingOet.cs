using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterMappingOet
{
    public int Id { get; set; }

    public string? ControlId { get; set; }

    public string? OeId { get; set; }
}
