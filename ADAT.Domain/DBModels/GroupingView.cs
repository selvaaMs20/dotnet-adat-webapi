using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class GroupingView
{
    public string? GroupingCode { get; set; }

    public int TbId { get; set; }

    public string? Grouping { get; set; }

    public string? Fsnote { get; set; }

    public double? Interim { get; set; }

    public double? Preliminary { get; set; }

    public double? Cjetotal { get; set; }

    public double? Gjetotal { get; set; }

    public double? Adjusted { get; set; }

    public double? Final { get; set; }

    public double? Pfy { get; set; }

    public double? Comp2 { get; set; }

    public double? Comp3 { get; set; }

    public double? Comp4 { get; set; }
}
