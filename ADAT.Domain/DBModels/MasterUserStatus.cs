using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterUserStatus
{
    public string Status { get; set; } = null!;

    public int Id { get; set; }

    public virtual ICollection<UserRequest> UserRequests { get; } = new List<UserRequest>();
}
