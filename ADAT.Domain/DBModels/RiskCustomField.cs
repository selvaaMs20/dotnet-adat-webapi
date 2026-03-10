using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class RiskCustomField
{
    public int Id { get; set; }

    public string? FieldName { get; set; }

    public int? LastGenerationCode { get; set; }

    public string? EngCode { get; set; }
}
