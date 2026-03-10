namespace ADAT.Application.APIModels
{
    public class AuditFirmDetailsWithService
    {
        public int Id { get; set; }

        public string? FirmRegistrationNumber { get; set; }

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

        public DateTime? CreatedTimeStamp { get; set; }

        public string? LastModifiedUserId { get; set; }

        public DateTime? LastModifiedTimeStamp { get; set; }

        public int? Versions { get; set; }

        public string? IsNetworkFirm { get; set; }

        public int? FirmCode { get; set; }

        public int? StatusId { get; set; }

        public string? NetworkFirmRegistrationNumber { get; set; }

        public string? CreatedUserName { get; set; }

        public string? LastModifiedUserName { get; set; }

        public string? LastApprovalUserId { get; set; }

        public DateTime? LastApprovalTimeStamp { get; set; }
        
        public List<AuditFirmServiceDto> AuditFirmServices { get; set; }
    }
}
