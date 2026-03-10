using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class TblAuditFirmUniqueRequestDhinesh
{
    public int Id { get; set; }

    public int AuditFirmUniqueRequestId { get; set; }

    public string? AuditFirmRequestId { get; set; }

    public string? AuditFirmRequestName { get; set; }
}
