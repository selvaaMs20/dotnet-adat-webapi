using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterMappingIpe
{
    public int Id { get; set; }

    public string? Stid { get; set; }

    public string? Ipeid { get; set; }
}
