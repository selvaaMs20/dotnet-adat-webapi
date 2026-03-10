namespace ADAT.Application.APIModels
{
    public class AuditFirmDetailsReapprovalDto
    {
        public int Id { get; set; }

        public string? FirmRegistrationNumber { get; set; }

        public string? FirmName { get; set; }
        public int? AqmmScore { get; set; }

        public string? AddressLine1 { get; set; }

        public string? AddressLine2 { get; set; }

        public int? CityId { get; set; }

        public string? Zipcode { get; set; }

        public int? StateId { get; set; }

        public int? CountryId { get; set; }

        public int? StatusId { get; set; }

        public string? ApprovalUserId { get; set; }

        public DateTime? ApprovalTimeStamp { get; set; }

        public int? AuditFirmDetailsId { get; set; }

        public EmailNotificationDto EmailNotificationDto { get; set; }

    }
}
