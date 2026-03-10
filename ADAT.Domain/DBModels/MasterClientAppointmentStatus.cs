using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterClientAppointmentStatus
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<AuditFirmClientDetail> AuditFirmClientDetails { get; } = new List<AuditFirmClientDetail>();

    public virtual ICollection<AuditFirmClientDetailsWorklist> AuditFirmClientDetailsWorklists { get; } = new List<AuditFirmClientDetailsWorklist>();
}
