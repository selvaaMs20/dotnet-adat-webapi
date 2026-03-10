using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EngagementControlDetail
{
    public int Id { get; set; }

    public string? EngCode { get; set; }

    public string? ControlId { get; set; }

    public string? ControlDescription { get; set; }

    public string? ControlOwner { get; set; }

    public string? NatureControl { get; set; }

    public int? Itsystem { get; set; }

    public int? ControlFrequency { get; set; }

    public int? Status { get; set; }

    public string? Origin { get; set; }

    public string? CreatedUserId { get; set; }

    public DateTime? CreatedTimeStamp { get; set; }

    public string? LatestModifiedUserId { get; set; }

    public DateTime? LatestModifiedTimestamp { get; set; }

    public string? ItemId { get; set; }

    public string? RiskId { get; set; }

    public string? ItemCategory { get; set; }

    public string? Attachment { get; set; }

    public virtual MasterControlFrequency? ControlFrequencyNavigation { get; set; }

    public virtual MasterItsystem? ItsystemNavigation { get; set; }
}
