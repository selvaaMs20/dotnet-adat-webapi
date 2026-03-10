using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterSection
{
    public int Id { get; set; }

    public string? SectionCode { get; set; }

    public string? SectionName { get; set; }

    public bool? IsSubSection { get; set; }

    public bool? IsMandatorySection { get; set; }
}
