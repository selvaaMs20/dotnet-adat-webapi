using ADAT.Domain.DBModels;

namespace ADAT.Application.APIModels
{
    public class AuditFirmBranchBulkUpdate
    {
        public List<AuditFirmBranchDto> AuditFirmBranchToAdd { get; set; }
        public List<AuditFirmBranchDto> AuditFirmBranchToUpdate { get; set; }
        public List<AuditFirmBranchDto> AuditFirmBranchToDelete { get; set; }
        public Auditfirmdetails? auditFirmDetailsToUpdate { get; set; }
        public List<EmailNotificationDto> EmailNotificationDto { get; set; }

    }

    public class Auditfirmdetails
    {
        public int? auditFirmDetailsId { get; set; }
        public int? aqmmScore { get; set; }
    }
}
