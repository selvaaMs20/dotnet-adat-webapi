using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterTableName
{
    public string TableName { get; set; } = null!;

    public bool ToReseed { get; set; }
}
