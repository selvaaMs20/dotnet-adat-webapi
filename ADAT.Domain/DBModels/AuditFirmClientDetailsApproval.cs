using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class AuditFirmClientDetailsApproval
{
    public int Id { get; set; }

    public int? AuditFirmClientDetailsId { get; set; }

    public string? ApprovalUserId { get; set; }

    public DateTime? ApprovalTimeStamp { get; set; }

    public int? Versions { get; set; }

    public string? Comment { get; set; }

    public int? StatusId { get; set; }

    public int? Level { get; set; }

    public int? ClientStatusId { get; set; }

    public int? ClientRiskClassification { get; set; }

    public int? AuditFirmClientDetailsWorklistId { get; set; }

    public virtual AuditFirmClientDetail? AuditFirmClientDetails { get; set; }

    public virtual MasterApprovalStatus? Status { get; set; }
}
