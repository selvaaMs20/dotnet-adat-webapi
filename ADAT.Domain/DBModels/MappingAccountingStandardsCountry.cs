using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MappingAccountingStandardsCountry
{
    public int Id { get; set; }

    public int AccountingStandardId { get; set; }

    public int CountryId { get; set; }

    public virtual MasterApplicableAccountingStandard AccountingStandard { get; set; } = null!;

    public virtual MasterCountry Country { get; set; } = null!;
}
