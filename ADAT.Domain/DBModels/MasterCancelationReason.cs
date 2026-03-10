using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterCancelationReason
{
    public int Id { get; set; }

    public string? Reason { get; set; }
}
