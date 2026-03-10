using ADATAuditProcessApp.DBModels;

namespace ADAT.Application.APIModels
{
    public class CreateAndUpdateAuditFirmBulk
    {
        public List<AuditFirmServiceDto> CreateAuditFirmService { get; set; }
        public List<AuditFirmServiceDto> UpdateAuditFirmService { get; set; }

        public EmailNotificationDto EmailNotificationDto { get; set; }
    }
}
