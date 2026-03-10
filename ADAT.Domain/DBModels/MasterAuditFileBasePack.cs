using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class MasterAuditFileBasePack
{
    public int Id { get; set; }

    public string? BasePackCode { get; set; }

    public string? BasePackName { get; set; }
}
