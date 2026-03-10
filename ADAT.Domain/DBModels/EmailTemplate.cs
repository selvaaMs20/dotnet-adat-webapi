using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EmailTemplate
{
    public int Id { get; set; }

    public string? TemplateName { get; set; }

    public string? TemplateCode { get; set; }

    public string? MailSubjectTemplate { get; set; }

    public string? MailBodyTemplate { get; set; }

    public string? IsActivated { get; set; }
}
