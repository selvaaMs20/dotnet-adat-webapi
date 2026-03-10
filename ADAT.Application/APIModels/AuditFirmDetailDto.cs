namespace ADAT.Application.APIModels
{
    public class AuditFirmDetailDto
    {
        public int Id { get; set; }

        public string? FirmName { get; set; }

        public string? FirmResgistrationCertificate { get; set; }

        public int? Aqmmscore { get; set; }

        public string? Address1 { get; set; }

        public string? Address2 { get; set; }

        public string? ZipCode { get; set; }

        public int? CityId { get; set; }

        public int? StateId { get; set; }

        public int? CountryId { get; set; }

        public string? CreatedUserId { get; set; }

        public string? FirmRegistrationNumber { get; set; }

        public int? StatusId { get; set; }

        public DateTime? CreatedTimeStamp { get; set; }

        public string? LastModifiedUserId { get; set; }

        public DateTime? LastModifiedTimeStamp { get; set; }

        public string? LastApprovalUserId { get; set; }

        public DateTime? LastApprovalTimeStamp { get; set; }

        public string? FirmCode { get; set; }

        public string? CreatedUserName { get; set; }

        public string? LastModifiedUserName { get; set; }

        public string? ApprovalUserName { get; set; }
        public int? AuditFirmDetailsId { get; set; }

        public string? LastApprovalUserName { get; set; }

        public List<AuditFirmDetailReapprovaldtos> ReapprovalDetailsDto { get; set; }
        public EmailNotificationDto EmailNotificationDto { get; set; }
    }

    public class AuditFirmDetailReapprovaldtos
    {
        public int Id { get; set; }

        public string? FirmRegistrationNumber { get; set; }

        public string? FirmName { get; set; }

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

    }
}
