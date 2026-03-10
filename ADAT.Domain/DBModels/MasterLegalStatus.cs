using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterLegalStatus
{
    public int Id { get; set; }

    public string? StatusName { get; set; }

    public int? LegalStatusCategory { get; set; }

    public virtual ICollection<EngagementDetail> EngagementDetails { get; } = new List<EngagementDetail>();

    public virtual MasterLegalCompanyCategory? LegalStatusCategoryNavigation { get; set; }

    public virtual ICollection<MappingLegalStatusAccountingStandard> MappingLegalStatusAccountingStandards { get; } = new List<MappingLegalStatusAccountingStandard>();
}
