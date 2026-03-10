namespace ADAT.Application.APIModels
{
    public class CreateUserRequestBulkWithEmailNotification
    {
        public List<CreateUserRequestDto> CreateUserRequest { get; set; }

        public EmailNotificationDto EmailNotificationDto { get; set; }
    }
}
