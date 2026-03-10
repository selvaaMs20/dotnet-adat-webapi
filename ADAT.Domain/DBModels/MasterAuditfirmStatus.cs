using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterAuditfirmStatus
{
    public int Id { get; set; }

    public string? StatusName { get; set; }

    public virtual ICollection<AuditFirmDetail> AuditFirmDetails { get; } = new List<AuditFirmDetail>();
}
