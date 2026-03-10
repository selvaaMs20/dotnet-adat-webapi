using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MappingLegalStatusAccountingStandard
{
    public int Id { get; set; }

    public int AccStdId { get; set; }

    public int LegalStatusId { get; set; }

    public virtual MasterApplicableAccountingStandard AccStd { get; set; } = null!;

    public virtual MasterLegalStatus LegalStatus { get; set; } = null!;
}
