namespace ADAT.Application.APIModels
{
    public class EmailNotificationDto
    {
        public int Id { get; set; }

        public string? MailTo { get; set; } 

        public string? MailCc { get; set; }

        public string? MailBcc { get; set; }

        public string? MailSubject { get; set; }

        public bool IsEmailSent { get; set; }

        public DateTime CreatedTimeStamp { get; set; }

        public string? MailBody { get; set; }
    }
}
