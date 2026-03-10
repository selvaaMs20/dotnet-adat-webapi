using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class Tbdetail
{
    public int Id { get; set; }

    public int Tbid { get; set; }

    public string Accode { get; set; } = null!;

    public string? Acname { get; set; }

    public string? Grouping { get; set; }

    public double? Interim { get; set; }

    public double? Preliminary { get; set; }

    public double? Cjetotal { get; set; }

    public double? Adjusted { get; set; }

    public double? Gjetotal { get; set; }

    public double? Final { get; set; }

    public double? Pfy { get; set; }

    public double? Comp2 { get; set; }

    public double? Comp3 { get; set; }

    public double? Comp4 { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDt { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDt { get; set; }

    public int? VersionId { get; set; }

    public int? CjesequenceNo { get; set; }

    public int? GjesequenceNo { get; set; }

    public virtual ICollection<JournalEntry> JournalEntries { get; } = new List<JournalEntry>();

    public virtual TrialBalance Tb { get; set; } = null!;

    public virtual ICollection<TestingSheetTickmark> TestingSheetTickmarks { get; } = new List<TestingSheetTickmark>();
}
