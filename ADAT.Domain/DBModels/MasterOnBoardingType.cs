using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterOnBoardingType
{
    public int Id { get; set; }

    public string Type { get; set; } = null!;
}
