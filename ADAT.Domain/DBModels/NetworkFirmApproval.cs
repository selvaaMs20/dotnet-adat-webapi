using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class NetworkFirmApproval
{
    public int NetworkFirmRequestId { get; set; }

    public string? ApprovalUserId { get; set; }

    public DateTime ApprovalTimeStamp { get; set; }

    public int? Versions { get; set; }

    public string? Remarks { get; set; }

    public int? CancelationReasonId { get; set; }

    public int StatusId { get; set; }

    public int Id { get; set; }

    public string? ApprovalUserName { get; set; }

    public virtual NetworkFirmRequest NetworkFirmRequest { get; set; } = null!;

    public virtual MasterApprovalStatus Status { get; set; } = null!;
}
