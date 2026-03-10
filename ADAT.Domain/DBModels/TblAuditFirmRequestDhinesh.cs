using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class TblAuditFirmRequestDhinesh
{
    public int Id { get; set; }

    public string AuditFirmRequestId { get; set; } = null!;

    public int? AuditFirmUniqueRequestId { get; set; }
}
