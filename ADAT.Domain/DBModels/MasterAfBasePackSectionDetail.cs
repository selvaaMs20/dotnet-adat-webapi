using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterAfBasePackSectionDetail
{
    public string? Id { get; set; }

    public double? PhaseCode { get; set; }

    public string? PhaseName { get; set; }

    public double? SubSectionCode { get; set; }

    public string? SubSectionName { get; set; }

    public string? DocumentCode { get; set; }

    public string? DocumentName { get; set; }

    public string? DocumentSource { get; set; }

    public double? PrimaryChapterNo { get; set; }

    public string? SecondaryChapterNo { get; set; }

    public string? BasePackSectionConfigId { get; set; }

    public string? PackId { get; set; }

    public double? SectionCode { get; set; }

    public string? RiskStep { get; set; }

    public double? SubSectionUserRights { get; set; }

    public double? DocumentUserRights { get; set; }
}
