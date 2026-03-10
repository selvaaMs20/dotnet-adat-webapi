namespace ADAT.Application.APIModels
{
    public class CreateOrUpdateEngagementDetailsResponse :ErrorResponse
    {
        public string id { get; set; }
        public EngagementDetailsWithOthers engagementDetails { get; set; }
        public EmailNotificationDto? EmailNotificationDto { get; set; }

    }
}
