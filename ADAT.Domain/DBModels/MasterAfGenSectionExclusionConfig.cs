using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterAfGenSectionExclusionConfig
{
    public int Id { get; set; }

    public int? PackId { get; set; }

    public string? ExclusionRuleId { get; set; }

    public string? RuleDescription { get; set; }

    public string? SectionCode { get; set; }

    public virtual MasterAfExclusionRule? ExclusionRule { get; set; }
}
