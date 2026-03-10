using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterMappingRisksDummy
{
    public string? ItemName { get; set; }

    public string? ItemId { get; set; }

    public string? ProcessId { get; set; }

    public string? RiskId { get; set; }

    public string? RiskCategory { get; set; }

    public string? AudStd { get; set; }

    public string? AccStd { get; set; }

    public string? MajIndCode { get; set; }

    public string? RiskType { get; set; }

    public int Id { get; set; }

    public string? LegalCategory { get; set; }

    public string? QuestionId { get; set; }
}
