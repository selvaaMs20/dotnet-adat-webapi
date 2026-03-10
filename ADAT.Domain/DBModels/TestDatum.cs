using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class TestDatum
{
    public string? PrimaryChapterNo { get; set; }

    public string? SecondaryChapterNo { get; set; }

    public double? SectionCode { get; set; }

    public string? SectionName { get; set; }

    public string? SectionCategory { get; set; }

    public string? SectionType { get; set; }
}
