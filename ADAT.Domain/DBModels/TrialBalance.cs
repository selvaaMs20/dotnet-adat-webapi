using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class TrialBalance
{
    public int Id { get; set; }

    public string EngagementCode { get; set; } = null!;

    public string BranchSubCode { get; set; } = null!;

    public bool? IsSubsidiary { get; set; }

    public bool? IsHeadOffice { get; set; }

    public bool? IsConsolidated { get; set; }

    public string? ConsolidationType { get; set; }

    public bool? IsSignedOff { get; set; }

    public DateTime? TestSheetDt { get; set; }

    public DateTime? ApDt { get; set; }

    public DateTime? CapDt { get; set; }

    public bool? IsReadOnly { get; set; }

    public string? AccStd { get; set; }

    public virtual ICollection<TbauditLog> TbauditLogs { get; } = new List<TbauditLog>();

    public virtual ICollection<Tbdetail> Tbdetails { get; } = new List<Tbdetail>();

    public virtual ICollection<Tbsignoff> Tbsignoffs { get; } = new List<Tbsignoff>();

    public virtual ICollection<Tbtickmark> Tbtickmarks { get; } = new List<Tbtickmark>();
}
