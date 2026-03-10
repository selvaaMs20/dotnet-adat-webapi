using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MappingEngagementTypeAccountingStandard
{
    public int Id { get; set; }

    public int EngTypeId { get; set; }

    public int AccStdId { get; set; }

    public virtual MasterApplicableAccountingStandard AccStd { get; set; } = null!;

    public virtual MasterEngagementType EngType { get; set; } = null!;
}
