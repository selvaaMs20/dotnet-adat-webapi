using ADAT.Domain.DBModels;
using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class MasterAuditFirmRequestApprovalStatus
{
    public int Id { get; set; }

    public string? StatusName { get; set; }

    public virtual ICollection<AuditFirmDetail> AuditFirmDetails { get; } = new List<AuditFirmDetail>();

    public virtual ICollection<AuditFirmDetailsReapproval> AuditFirmDetailsReapprovals { get; } = new List<AuditFirmDetailsReapproval>();

    public virtual ICollection<AuditFirmRequest> AuditFirmRequests { get; } = new List<AuditFirmRequest>();

    public virtual ICollection<NetworkFirmApproval> NetworkFirmApprovals { get; } = new List<NetworkFirmApproval>();

    public virtual ICollection<NetworkFirmRequest> NetworkFirmRequests { get; } = new List<NetworkFirmRequest>();
}
