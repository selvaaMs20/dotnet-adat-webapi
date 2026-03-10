using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class Aptickmark
{
    public int Id { get; set; }

    public string? Fsnote { get; set; }

    public string Tmcode { get; set; } = null!;

    public string? ExplanationType { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDt { get; set; }

    public string? Tmtype { get; set; }
}
