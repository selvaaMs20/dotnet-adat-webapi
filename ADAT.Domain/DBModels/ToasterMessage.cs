using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class ToasterMessage
{
    public int Id { get; set; }

    public string? Module { get; set; }

    public string? ToasterKey { get; set; }

    public string? ToasterHeaderMessage { get; set; }

    public string? ToasterMessage1 { get; set; }

    public string? ToasterSubMesage { get; set; }
}
