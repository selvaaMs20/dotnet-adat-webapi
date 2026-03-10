using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class JournalEntry
{
    public int Id { get; set; }

    public int TbdetailId { get; set; }

    public string? JournalCode { get; set; }

    public double? Amount { get; set; }

    public bool? IsCje { get; set; }

    public string? Narration { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDt { get; set; }

    public virtual Tbdetail Tbdetail { get; set; } = null!;
}
