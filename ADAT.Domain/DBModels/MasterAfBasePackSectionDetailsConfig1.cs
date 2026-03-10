using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterAfBasePackSectionDetailsConfig1
{
    public int Id { get; set; }

    public string? PhaseCode { get; set; }

    public string? PhaseName { get; set; }

    public string? SubSectionCode { get; set; }

    public string? SubSectionName { get; set; }

    public string? DocumentCode { get; set; }

    public string? DocumentName { get; set; }

    public string? DocumentType { get; set; }

    public string? PrimaryChapterNo { get; set; }

    public string? SecondaryChapterNo { get; set; }

    public int? BasePackSectionConfigId { get; set; }

    public int? PackId { get; set; }

    public string? SectionCode { get; set; }

    public string? RiskStep { get; set; }

    public int? SubSectionUserRights { get; set; }

    public int? DocumentUserRights { get; set; }
}
