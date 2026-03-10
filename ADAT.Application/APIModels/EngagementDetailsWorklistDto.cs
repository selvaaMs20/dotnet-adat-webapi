namespace ADAT.Application.APIModels
{
    public class EngagementDetailsWorklistDto
    {
        public int Id { get; set; }

        public string? ApprovalUserId { get; set; }
        public string? ApprovalUserName { get; set; }

        public DateTime? ApprovalTimeStamp { get; set; }

        public int? EngagementDetailsId { get; set; }

        public string? Comment { get; set; }

        public int? Versions { get; set; }

        public int? StatusId { get; set; }

        public int? Level { get; set; }

        public EmailNotificationDto? EmailNotificationDto { get; set; }
    }
}
