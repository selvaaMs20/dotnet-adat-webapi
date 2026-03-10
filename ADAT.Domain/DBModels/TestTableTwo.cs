using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class TestTableTwo
{
    public int Id { get; set; }

    public DateTime Stamp { get; set; }

    public string? Value { get; set; }
}
