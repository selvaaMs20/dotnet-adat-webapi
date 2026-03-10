using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterAfConSectionExclusionConfig
{
    public int Id { get; set; }

    public int? PackId { get; set; }

    public string? SectionCode { get; set; }

    public string? SubSectionCode { get; set; }

    public string? ExclusionRuleId { get; set; }

    public string? DocCode { get; set; }

    public bool? IsSection { get; set; }

    public string? PrimaryChapNo { get; set; }

    public string? SecChapNo { get; set; }

    public virtual MasterAfExclusionRule? ExclusionRule { get; set; }
}
