using ADAT.Domain.DBModels;
using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class EngagementChapterExcluded
{
    public int Id { get; set; }

    public int? EngagementDetailsId { get; set; }

    public int? EngagementCategoryId { get; set; }

    public string? ExcludedPrimaryChapterNo { get; set; }

    public string? ExcludedSecondaryChapterNo { get; set; }

    public virtual MasterEngagementCategory? EngagementCategory { get; set; }

    public virtual EngagementDetail? EngagementDetails { get; set; }
}
