using ADAT.Domain.DBModels;
using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class MasterFsOe
{
    public int Id { get; set; }

    public string? Fsname { get; set; }

    public string? Fsid { get; set; }

    public string? ControlId { get; set; }

    public string? Oeid { get; set; }

    public int? PackId { get; set; }

    public virtual MasterControl? Control { get; set; }

    public virtual MasterOet? Oe { get; set; }
}
