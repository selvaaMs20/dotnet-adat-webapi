using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class UserSigninLog
{
    public int Id { get; set; }

    public string UserName { get; set; } = null!;

    public DateTime LoginTime { get; set; }

    public string? SessionId { get; set; }

    public bool? IsLoggedOut { get; set; }

    public string? PageUrl { get; set; }

    public DateTime? LastViewedDateTime { get; set; }

    public bool? ToSignOut { get; set; }
}
