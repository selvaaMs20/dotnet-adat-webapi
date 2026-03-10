using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class Captickmark
{
    public int Id { get; set; }

    public string SectionCode { get; set; } = null!;

    public string Tmcode { get; set; } = null!;

    public DateTime CreatedDt { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? UpdatedDt { get; set; }

    public int? UpdatedBy { get; set; }
}
