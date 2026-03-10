using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class UserDetail
{
    public string UserMailId { get; set; } = null!;

    public int Id { get; set; }

    public int? AzureUserId { get; set; }

    public int? ServiceId { get; set; }

    public virtual MasterService? Service { get; set; }
}
