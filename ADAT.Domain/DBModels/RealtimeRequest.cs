using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class RealtimeRequest
{
    public int Id { get; set; }

    public int? RequestId { get; set; }

    public string? RequestType { get; set; }

    public DateTime? CreatedTime { get; set; }

    public DateTime? ModifiedTime { get; set; }

    public string? Status { get; set; }
}
