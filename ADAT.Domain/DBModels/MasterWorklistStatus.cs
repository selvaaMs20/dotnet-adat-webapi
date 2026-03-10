using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterWorklistStatus
{
    public int Id { get; set; }

    public string? StatusName { get; set; }

    public virtual ICollection<WorkList> WorkLists { get; } = new List<WorkList>();
}
