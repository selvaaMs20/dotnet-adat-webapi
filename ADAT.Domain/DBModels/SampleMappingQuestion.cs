using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class SampleMappingQuestion
{
    public int Id { get; set; }

    public string? ItemName { get; set; }

    public string? ItemId { get; set; }

    public string? ProcessId { get; set; }

    public string? QuestionId { get; set; }

    public string? QuestionCategory { get; set; }

    public string? AudStd { get; set; }

    public string? AccStd { get; set; }

    public string? MajIndCode { get; set; }
}
