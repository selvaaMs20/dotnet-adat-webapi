using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class MasterMappingQuestion
{
    public string? ItemName { get; set; }

    public string? ItemId { get; set; }

    public string? ProcessId { get; set; }

    public string? QuestionId { get; set; }

    public string? QuestionCategory { get; set; }

    public string? AudStd { get; set; }

    public string? AccStd { get; set; }

    public string? MajIndCode { get; set; }

    public int Id { get; set; }

    public string? LegalCategory { get; set; }

    public string? QuestionType { get; set; }

    public virtual MasterProcess? Process { get; set; }

    public virtual MasterQuestion? Question { get; set; }
}
