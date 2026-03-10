using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementRiskMappedApplicationToBusiness
{
    public int Id { get; set; }

    public string ApplicationtoBusinessName { get; set; } = null!;

    public int Ikfaid { get; set; }

    public virtual EngagementIkfa Ikfa { get; set; } = null!;
}
