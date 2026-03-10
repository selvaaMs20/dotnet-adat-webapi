using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterEngagementStatus
{
    public int Id { get; set; }

    public string? EngagementStatus { get; set; }
}
