using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementDi
{
    public int Id { get; set; }

    public string EngCode { get; set; } = null!;

    public string? RiskId { get; set; }

    public string CtrlId { get; set; } = null!;

    public bool? DesTestingConc { get; set; }

    public bool? ImplTestingConc { get; set; }

    public int Status { get; set; }

    public string? CreatedUserId { get; set; }

    public DateTime? CreatedTimestamp { get; set; }

    public string? LastModifiedUserid { get; set; }

    public DateTime? LastModifiedTimestamp { get; set; }

    public string? ItemId { get; set; }

    public string? ItemCategory { get; set; }

    public string? Diattachment { get; set; }

    public string? Itattachment { get; set; }

    public int? RiskAssociateWithControl { get; set; }

    public int? DiimplementationProcedure { get; set; }

    public virtual MasterDesignAndImplProcedure? DiimplementationProcedureNavigation { get; set; }

    public virtual MasterRiskAssociationWithControl? RiskAssociateWithControlNavigation { get; set; }
}
