using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterRiskType
{
    public int Id { get; set; }

    public string RiskType { get; set; } = null!;

    public virtual ICollection<AuditFirmClientDetail> AuditFirmClientDetails { get; } = new List<AuditFirmClientDetail>();

    public virtual ICollection<AuditFirmClientDetailsWorklist> AuditFirmClientDetailsWorklists { get; } = new List<AuditFirmClientDetailsWorklist>();
}
