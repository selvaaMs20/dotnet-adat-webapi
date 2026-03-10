using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterAuditFirmClientStatus
{
    public int Id { get; set; }

    public string StatusName { get; set; } = null!;

    public virtual ICollection<AuditFirmClientDetail> AuditFirmClientDetails { get; } = new List<AuditFirmClientDetail>();

    public virtual ICollection<AuditFirmClientDetailsWorklist> AuditFirmClientDetailsWorklists { get; } = new List<AuditFirmClientDetailsWorklist>();
}
