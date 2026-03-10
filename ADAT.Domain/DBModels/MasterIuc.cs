using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterIuc
{
    public string IucId { get; set; } = null!;

    public string? IucDescription { get; set; }
}
