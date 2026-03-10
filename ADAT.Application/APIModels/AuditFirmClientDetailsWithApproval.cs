namespace ADAT.Application.APIModels
{
    public class AuditFirmClientDetailsWithApproval 
    {
        public AuditFirmClientDetailDto AuditFirmClientDetailDto { get; set; }
        public AuditFirmClientDetailsApprovalDto AuditFirmClientDetailsApprovalDto { get; set; }
        public EmailNotificationDto EmailNotificationDto { get; set; }
    }

    public class AuditFirmClientDetailsWithApprovalList
    {
        public AuditFirmClientDetailDto AuditFirmClientDetailDto { get; set; }
        public List<AuditFirmClientDetailsApprovalDto> AuditFirmClientDetailsApprovalDtos { get; set; }
    }
    public class AuditFirmClientDetailsWithWorkFlowApprovalList
    {
        public AuditFirmClientDetailDto AuditFirmClientDetailDto { get; set; }

        public AuditFirmClientDetailDto AuditFirmClientDetailsWorklistDto { get; set; }
        public List<AuditFirmClientDetailsApprovalDto> AuditFirmClientDetailsApprovalDtos { get; set; }
    }
}
