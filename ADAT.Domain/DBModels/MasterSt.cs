using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterSt
{
    public string Stid { get; set; } = null!;

    public string? Stdescription { get; set; }
}
