using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class TandFadminRequest
{
    public int Id { get; set; }

    public string? FirmName { get; set; }

    public string? FirmConMailId { get; set; }

    public bool? IsEmailSent { get; set; }

    public Guid Urlid { get; set; }

    public string? CreatedUserId { get; set; }

    public DateTime? CreatedTimeStamp { get; set; }

    public string? FirmConUserName { get; set; }

    public bool? IsNetworkFirm { get; set; }

    public bool? IsRequestSubmitted { get; set; }

    public string? CreatedUserName { get; set; }

    public string? RequestStatus { get; set; }

    public string? RequestType { get; set; }

    public string? RequestId { get; set; }

    public string? CancellationReason { get; set; }
}
