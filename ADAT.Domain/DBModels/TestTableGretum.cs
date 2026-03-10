using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class TestTableGretum
{
    public int Id { get; set; }

    public string? AuditName { get; set; }

    public int? AuditUniqId { get; set; }
}
