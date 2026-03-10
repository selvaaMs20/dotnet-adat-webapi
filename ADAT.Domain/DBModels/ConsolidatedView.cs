using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class ConsolidatedView
{
    public string EngagementCode { get; set; } = null!;

    public string Accode { get; set; } = null!;

    public string? Acname { get; set; }

    public int Interim { get; set; }

    public double? Preliminary { get; set; }

    public int Cjetotal { get; set; }

    public double? Adjusted { get; set; }

    public int Gjetotal { get; set; }

    public double? Final { get; set; }

    public double? Pfy { get; set; }

    public double? Çomp2 { get; set; }

    public double? Çomp3 { get; set; }

    public double? Çomp4 { get; set; }
}
