using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterMajorIndustry
{
    public int Id { get; set; }

    public string? MajorIndustryName { get; set; }

    public string? Acronym { get; set; }
}
