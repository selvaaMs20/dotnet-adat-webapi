using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class ErrorLog
{
    public int Id { get; set; }

    public DateTime? LogTime { get; set; }

    public string? ErrorMessage { get; set; }

    public string? StackTrace { get; set; }

    public string? LogTraceId { get; set; }
}
