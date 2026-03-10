using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class Tbsignoff
{
    public int Id { get; set; }

    public int Tbid { get; set; }

    public string? Type { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDt { get; set; }

    public virtual TrialBalance Tb { get; set; } = null!;
}
