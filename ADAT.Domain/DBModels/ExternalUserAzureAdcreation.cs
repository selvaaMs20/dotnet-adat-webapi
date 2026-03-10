using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class ExternalUserAzureAdcreation
{
    public int Id { get; set; }

    public string? UserName { get; set; }

    public string? UserMailId { get; set; }

    public string? UserUniqueId { get; set; }

    public string? Url { get; set; }

    public string? AzureAdstatus { get; set; }

    public string? RequestId { get; set; }

    public string? RequestType { get; set; }
}
