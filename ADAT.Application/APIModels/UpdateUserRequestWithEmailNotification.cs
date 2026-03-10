namespace ADAT.Application.APIModels
{
    public class UpdateUserRequestWithEmailNotification
    {
        public List<UpdateUserRequestBulkDto> updateUserRequestBulkDtos { get; set; }

        public EmailNotificationDto EmailNotificationDto { get; set; }
    }
}
