using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterBranchStatus
{
    public int Id { get; set; }

    public string? StatusName { get; set; }

    public virtual ICollection<AuditFirmBranch> AuditFirmBranches { get; } = new List<AuditFirmBranch>();
}
