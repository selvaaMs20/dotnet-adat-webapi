using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class MasterAuditFileIndexRule
{
    public int Id { get; set; }

    public string RuleId { get; set; } = null!;

    public string? EngagementRule { get; set; }

    public int? ChapterNumber { get; set; }
}
