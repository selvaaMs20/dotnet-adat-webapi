using ADAT.Domain.DBModels;
using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class EngagementAuditFileDocumentAccess
{
    public int Id { get; set; }

    public int? EngagementDetailsId { get; set; }

    public string? EngagementCode { get; set; }

    public int? EngagementAuditFileConfigId { get; set; }

    public string? DocumentName { get; set; }

    public int? DocumentNumber { get; set; }

    public string? UserId { get; set; }

    public virtual EngagementAuditFileConfig? EngagementAuditFileConfig { get; set; }

    public virtual EngagementDetail? EngagementDetails { get; set; }
}
