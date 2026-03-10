using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class AuditFirmDetailsReApprovalWorklist
{
    public int Id { get; set; }

    public int? AuditFirmDetailsReapprovalId { get; set; }

    public string? ApprovalUserId { get; set; }

    public DateTime? ApporvalTimestamp { get; set; }

    public int? Version { get; set; }

    public string? Comments { get; set; }

    public int? StatusId { get; set; }

    public string? ApprovalUserName { get; set; }

    public virtual AuditFirmDetailsReapproval? AuditFirmDetailsReapproval { get; set; }
}
