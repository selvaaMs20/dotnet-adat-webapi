using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterAfExclusionRule
{
    public string RuleId { get; set; } = null!;

    public string? RuleDesc { get; set; }

    public bool? IsSection { get; set; }

    public int? PackId { get; set; }

    public int Id { get; set; }

    public virtual ICollection<MasterAfConSectionExclusionConfig> MasterAfConSectionExclusionConfigs { get; } = new List<MasterAfConSectionExclusionConfig>();

    public virtual ICollection<MasterAfGenSectionExclusionConfig> MasterAfGenSectionExclusionConfigs { get; } = new List<MasterAfGenSectionExclusionConfig>();
}
