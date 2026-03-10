namespace ADAT.Application.APIModels
{

    public partial class AuditFirmServiceDto
    {
        public int Id { get; set; }

        public string? FirmRegistrationNumber { get; set; }

        public int? MasterServiceId { get; set; }

        public DateTime? ServiceStartDate { get; set; }

        public DateTime? ServiceRenewalDueDate { get; set; }

        public int? ServiceStatusId { get; set; }

        public string? CreatedUserId { get; set; }

        public DateTime? CreatedTimeStamp { get; set; }

        public string? LastModifiedUserId { get; set; }

        public DateTime? LastModifiedTimeStamp { get; set; }

        public int? AuditFirmDetailsId { get; set; }

        public string? CreatedUserName { get; set; }

        public string? LastModifiedUserName { get; set; }
        public int? UserSubscriptionLimit { get; set; }
        public int? ConsumedLimit { get; set; }
        public string? DeActivateReason { get; set; }

        public string? ServiceName { get; set; }
    }
}
