using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MappingAuditingStandardsAccountingStandard
{
    public int Id { get; set; }

    public int AuditStdId { get; set; }

    public int AccStdId { get; set; }

    public virtual MasterApplicableAccountingStandard AccStd { get; set; } = null!;

    public virtual MasterApplicableAuditingStandard AuditStd { get; set; } = null!;
}
