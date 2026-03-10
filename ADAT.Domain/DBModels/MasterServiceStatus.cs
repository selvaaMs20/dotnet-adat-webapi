using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterServiceStatus
{
    public int Id { get; set; }

    public string? StatusName { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<AuditFirmRequest> AuditFirmRequestService1Statuses { get; } = new List<AuditFirmRequest>();

    public virtual ICollection<AuditFirmRequest> AuditFirmRequestService2Statuses { get; } = new List<AuditFirmRequest>();

    public virtual ICollection<AuditFirmRequest> AuditFirmRequestService3Statuses { get; } = new List<AuditFirmRequest>();

    public virtual ICollection<AuditFirmService> AuditFirmServices { get; } = new List<AuditFirmService>();
}
