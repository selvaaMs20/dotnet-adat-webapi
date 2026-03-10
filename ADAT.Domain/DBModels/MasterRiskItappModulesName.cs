using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterRiskItappModulesName
{
    public int Id { get; set; }

    public string AppId { get; set; } = null!;

    public int AuditfirmClientId { get; set; }

    public string ModuleName { get; set; } = null!;

    public virtual AuditFirmClientDetail AuditfirmClient { get; set; } = null!;
}
