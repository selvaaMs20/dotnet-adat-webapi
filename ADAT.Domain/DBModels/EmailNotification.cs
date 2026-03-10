using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class EmailNotification
{
    public int Id { get; set; }

    public string MailTo { get; set; } = null!;

    public string? MailCc { get; set; }

    public string? MailBcc { get; set; }

    public string? MailSubject { get; set; }

    public bool IsEmailSent { get; set; }

    public DateTime CreatedTimeStamp { get; set; }

    public string MailBody { get; set; } = null!;
}
