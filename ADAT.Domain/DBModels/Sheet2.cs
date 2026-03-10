using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class Sheet2
{
    public string? ChecklistId { get; set; }

    public string? Qid { get; set; }

    public string? MasterQuestion { get; set; }

    public string? Response { get; set; }

    public string? Notes { get; set; }
}
