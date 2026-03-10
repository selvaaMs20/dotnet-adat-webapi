using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngTbmapping
{
    public int Id { get; set; }

    public string EngagmentCode { get; set; } = null!;

    public string? Grouping { get; set; }

    public string? Fsnote { get; set; }

    public string? Fsline { get; set; }

    public string? Section { get; set; }

    public string? Aggregate { get; set; }

    public string? AccStd { get; set; }

    public string? ApSection { get; set; }
}
