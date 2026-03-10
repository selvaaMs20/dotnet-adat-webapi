using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterAfSectionExclusionRule
{
    public string RuleId { get; set; } = null!;

    public string? RuleName { get; set; }

    public string? SectionNo { get; set; }

    public int? PackId { get; set; }

    public bool? IsSection { get; set; }
}
