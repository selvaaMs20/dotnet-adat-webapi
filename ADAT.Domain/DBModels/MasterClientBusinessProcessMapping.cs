using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterClientBusinessProcessMapping
{
    public int Id { get; set; }

    public int AuditfirmClientId { get; set; }

    public string? BusinessName { get; set; }

    public virtual AuditFirmClientDetail AuditfirmClient { get; set; } = null!;
}
