using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterStAdditionalFactor
{
    public int Id { get; set; }

    public string FactorName { get; set; } = null!;
}
