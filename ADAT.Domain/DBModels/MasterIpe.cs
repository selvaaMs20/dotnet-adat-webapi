using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterIpe
{
    public string Ipeid { get; set; } = null!;

    public string? Ipedescription { get; set; }
}
