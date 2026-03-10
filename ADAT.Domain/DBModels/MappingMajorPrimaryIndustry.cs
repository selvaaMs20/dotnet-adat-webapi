using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MappingMajorPrimaryIndustry
{
    public int? Id { get; set; }

    public int? MajorIndustryId { get; set; }

    public int? PrimaryIndustryId { get; set; }
}
