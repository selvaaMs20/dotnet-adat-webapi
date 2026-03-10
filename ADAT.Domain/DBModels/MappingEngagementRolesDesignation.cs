using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MappingEngagementRolesDesignation
{
    public int Id { get; set; }

    public int? EngagementDesignation { get; set; }

    public int? AfDesignation { get; set; }
}
