using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class CustomField
{
    public int Id { get; set; }

    public string? FieldName { get; set; }

    public string? LastGenerationCode { get; set; }
}
