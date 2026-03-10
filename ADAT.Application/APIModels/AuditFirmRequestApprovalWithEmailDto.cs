namespace ADAT.Application.APIModels
{
    public class AuditFirmRequestApprovalWithEmailDto
    {
        public AuditFirmRequestApprovalDto AuditFirmRequestApprovalDto { get; set; }
        public EmailNotificationDto EmailNotificationDto { get; set; }
    }
    public class AuditFirmRequestApprovalBulkWithEmailDto
    {
        public List<AuditFirmRequestApprovalDto>? AuditFirmRequestApprovalDto { get; set; }
        public List<NetworkFirmRequestApprovalDto>? networkFirmRequestApprovalDto { get; set; }
    }
}
