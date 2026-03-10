using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class ExternalUserSharePointAccess
{
    public int Id { get; set; }

    public string? UserEmail { get; set; }

    public string? UserUniqueId { get; set; }

    public string? UserSharePointStatus { get; set; }

    public DateTime? Timestamp { get; set; }

    public string? UserName { get; set; }

    public string? SharePointUrl { get; set; }

    public int? RequestId { get; set; }

    public string? RequestType { get; set; }
}
