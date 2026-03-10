using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class TestTable
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public DateTime CreatedTime { get; set; }
}
