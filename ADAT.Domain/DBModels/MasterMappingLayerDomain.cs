using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterMappingLayerDomain
{
    public int Id { get; set; }

    public int Layer { get; set; }

    public string Domain { get; set; } = null!;
}
