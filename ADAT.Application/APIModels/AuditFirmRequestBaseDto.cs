namespace ADAT.Application.APIModels
{
    public class AuditFirmRequestBaseDto
    {
        public AuditFirmRequestDto AuditFirmRequestDto { get; set; }
        public List<AuditFirmRequestApprovalDto>? AuditFirmRequestApprovalDto { get; set; }
        public EmailNotificationDto? EmailNotificationDto { get; set; }
        public List<Service>? AuditFirmServicesDto { get; set; }
    }
}
