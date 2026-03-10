using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class TestTableThree
{
    public int Id { get; set; }

    public DateTime Stamp { get; set; }

    public string? Value { get; set; }

    public byte[]? Test { get; set; }
}
