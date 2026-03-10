using ADAT.Domain.DBModels;
using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class MasterAfExclusionRulesSection
{
    public int Id { get; set; }

    public int? PackId { get; set; }

    public string? RuleId { get; set; }

    public string? SectionCode { get; set; }

    public string? SubSectionCode { get; set; }

    public string? DocumentCode { get; set; }

    public string? PrimaryChapterNo { get; set; }

    public string? SecondaryChapterNo { get; set; }

    public virtual MasterAfBasePack? Pack { get; set; }
}
