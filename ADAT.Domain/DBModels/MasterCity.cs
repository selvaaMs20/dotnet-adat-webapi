using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterCity
{
    public int Id { get; set; }

    public string? CityName { get; set; }

    public int? StateId { get; set; }

    public virtual ICollection<AuditFirmBranch> AuditFirmBranches { get; } = new List<AuditFirmBranch>();

    public virtual ICollection<AuditFirmClientDetail> AuditFirmClientDetails { get; } = new List<AuditFirmClientDetail>();

    public virtual ICollection<AuditFirmClientDetailsWorklist> AuditFirmClientDetailsWorklists { get; } = new List<AuditFirmClientDetailsWorklist>();

    public virtual ICollection<AuditFirmDetail> AuditFirmDetails { get; } = new List<AuditFirmDetail>();

    public virtual ICollection<AuditFirmDetailsReapproval> AuditFirmDetailsReapprovals { get; } = new List<AuditFirmDetailsReapproval>();

    public virtual ICollection<AuditFirmRequest> AuditFirmRequests { get; } = new List<AuditFirmRequest>();

    public virtual MasterState? State { get; set; }
}
