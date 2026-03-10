using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterIndustry
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int? MajorIndustryId { get; set; }

    public virtual ICollection<AuditFirmClientDetail> AuditFirmClientDetails { get; } = new List<AuditFirmClientDetail>();

    public virtual ICollection<AuditFirmClientDetailsSecondaryIndustry> AuditFirmClientDetailsSecondaryIndustries { get; } = new List<AuditFirmClientDetailsSecondaryIndustry>();

    public virtual ICollection<AuditFirmClientDetailsWorklist> AuditFirmClientDetailsWorklists { get; } = new List<AuditFirmClientDetailsWorklist>();
}
