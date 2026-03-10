using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterValidationMessage
{
    public int Id { get; set; }

    public string Module { get; set; } = null!;

    public string SubModule { get; set; } = null!;

    public string FieldName { get; set; } = null!;

    public string Message { get; set; } = null!;
}
