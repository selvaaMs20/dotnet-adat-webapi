using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class ConstantMessage
{
    public int Id { get; set; }

    public string? Module { get; set; }

    public string? ConstantKey { get; set; }

    public string? ConstantHeaderMessage { get; set; }

    public string? ContantMessage { get; set; }

    public string? ConstantSubMessage { get; set; }
}
