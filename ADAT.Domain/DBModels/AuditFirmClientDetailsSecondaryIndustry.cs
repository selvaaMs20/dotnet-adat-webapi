using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class AuditFirmClientDetailsSecondaryIndustry
{
    public int Id { get; set; }

    public int AuditFirmClientDetailsId { get; set; }

    public int SecIndustryId { get; set; }

    public int? ClientVersionNo { get; set; }

    public int? ClientCode { get; set; }

    public virtual AuditFirmClientDetail AuditFirmClientDetails { get; set; } = null!;

    public virtual MasterIndustry SecIndustry { get; set; } = null!;
}
