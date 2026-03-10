using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterEngagementCategory
{
    public int Id { get; set; }

    public string? CategoryName { get; set; }

    public virtual ICollection<MasterQuery> MasterQueries { get; } = new List<MasterQuery>();
}
