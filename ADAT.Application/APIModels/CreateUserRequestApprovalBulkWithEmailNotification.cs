namespace ADAT.Application.APIModels
{
    public class CreateUserRequestApprovalBulkWithEmailNotification
    {
        public List<UserRequestApprovalDto> UserRequestApprovalDtos { get; set; }

        public EmailNotificationDto EmailNotificationDto { get; set; }
    }
}
