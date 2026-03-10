using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class DataSeedLog
{
    public int Id { get; set; }

    public string TableName { get; set; } = null!;

    public int? PreviousRowCount { get; set; }

    public string FileName { get; set; } = null!;

    public string UploadedBy { get; set; } = null!;

    public string UserMailId { get; set; } = null!;

    public DateTime UploadTime { get; set; }

    public int RowsInserted { get; set; }

    public int TotalRows { get; set; }

    public string? Status { get; set; }

    public bool? IsBatchUpload { get; set; }

    public int? BatchSize { get; set; }
}
