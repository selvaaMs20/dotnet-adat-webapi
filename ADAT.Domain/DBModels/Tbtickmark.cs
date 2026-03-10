using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class Tbtickmark
{
    public int Id { get; set; }

    public string Tmcode { get; set; } = null!;

    public string? Tmdescription { get; set; }

    public DateTime CreatedDt { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? UpdatedDt { get; set; }

    public int? UpdatedBy { get; set; }

    public int Tbid { get; set; }

    public string EngagementCode { get; set; } = null!;

    public virtual TrialBalance Tb { get; set; } = null!;
}
