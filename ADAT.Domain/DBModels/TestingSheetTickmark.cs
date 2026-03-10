using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class TestingSheetTickmark
{
    public int Id { get; set; }

    public int TbdetailId { get; set; }

    public string? ExplanationType { get; set; }

    public string Tmcode { get; set; } = null!;

    public int CreatedBy { get; set; }

    public DateTime CreatedDt { get; set; }

    public string? Tmtype { get; set; }

    public virtual Tbdetail Tbdetail { get; set; } = null!;
}
