using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class TbauditLog
{
    public int Id { get; set; }

    public int Tbid { get; set; }

    public string? Activity { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDt { get; set; }

    public virtual TrialBalance Tb { get; set; } = null!;
}
