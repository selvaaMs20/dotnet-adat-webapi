using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterSectionAcronym
{
    public int Id { get; set; }

    public string? ItemId { get; set; }

    public string? ItemName { get; set; }

    public string? Acronym { get; set; }
}
