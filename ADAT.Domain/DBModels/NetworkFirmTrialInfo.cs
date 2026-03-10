using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class NetworkFirmTrialInfo
{
    public int Id { get; set; }

    public int? NetworkFirmOnboardingId { get; set; }

    public string? BeforeSnapshot { get; set; }

    public string? AfterSnapshot { get; set; }

    public string? UserId { get; set; }

    public DateTime? TimeStamp { get; set; }

    public string? UserName { get; set; }
}
