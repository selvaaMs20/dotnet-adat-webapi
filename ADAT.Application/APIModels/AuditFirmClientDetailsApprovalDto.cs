
namespace ADAT.Application.APIModels
{
    public partial class AuditFirmClientDetailsApprovalDto
    {
        public int Id { get; set; }

        public int? AuditFirmClientDetailsId { get; set; }

        public string? ApprovalUserId { get; set; }

        public DateTime? ApprovalTimeStamp { get; set; }

        public int? Versions { get; set; }

        public string? Comment { get; set; }

        public int? StatusId { get; set; }

        public int? Level { get; set; }
        public int? RiskClassification { get; set; }

        public int? ClientStatusId { get; set; }

        public int? AuditFirmClientDetailsWorklistId { get; set; }

        //public EmailNotificationDto EmailNotificationDto { get; set; }

    }

}
