using System;
using System.Collections.Generic;

namespace ADATAuditProcessApp.DBModels;

public partial class MasterAuditFileBasePackSectionConfig
{
    public int Id { get; set; }

    public int BasePackCode { get; set; }

    public string? SectionCode { get; set; }

    public string? SectionName { get; set; }

    public string? SectionType { get; set; }

    public string? PrimaryChapterNo { get; set; }

    public string? SecondaryChapterNo { get; set; }

    public string? SectionCategory { get; set; }
}
