using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class EngagementMasterQuestion
{
    public string QuestionId { get; set; } = null!;

    public string? Question { get; set; }

    public string? QuetionCategory { get; set; }
}
