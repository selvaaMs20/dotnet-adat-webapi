using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterQuery
{
    public int Id { get; set; }

    public string? QueryId { get; set; }

    public int? QueryCategoryId { get; set; }

    public string? QueryDescription { get; set; }

    public virtual MasterEngagementCategory? QueryCategory { get; set; }
}
