using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class MasterAuditFileIndexExclusionRule
{
    public int Id { get; set; }

    public string RuleId { get; set; } = null!;

    public string? EngagementRule { get; set; }

    public string? PrimaryChapterNo { get; set; }

    public string? SecondaryChapterNo { get; set; }
}
