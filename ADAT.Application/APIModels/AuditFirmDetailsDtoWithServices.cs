using ADAT.Domain.DBModels;

namespace ADAT.Application.APIModels
{
    public class AuditFirmDetailDtoWithServices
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

        public int? StatusId { get; set; }

        public DateTime? CreatedTimeStamp { get; set; }

        public string? LastModifiedUserId { get; set; }

        public DateTime? LastModifiedTimeStamp { get; set; }
        
        public string? LastApprovalUserId { get; set; }

        public string? LastApprovalUserName { get; set; }
        public DateTime? LastApprovalTimeStamp { get; set; }

        public string? FirmCode { get; set; }

        public string? CreatedUserName { get; set; }

        public string? LastModifiedUserName { get; set; }

        public List<AuditFirmService>? AuditFirmServices { get; set; }
    }


    public class AuditFirmDetailsByRegNumberResponse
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

        public int? StatusId { get; set; }

        public DateTime? CreatedTimeStamp { get; set; }

        public string? LastModifiedUserId { get; set; }

        public DateTime? LastModifiedTimeStamp { get; set; }

        public string? LastApprovalUserId { get; set; }

        public DateTime? LastApprovalTimeStamp { get; set; }

        public int? FirmCode { get; set; }

        public string? CreatedUserName { get; set; }

        public string? LastModifiedUserName { get; set; }

        public List<AuditFirmService>? AuditFirmServices { get; set; }
        public List<AuditFirmBranch>? AuditFirmBranches { get; set; }
        public List<UserDetail>? UserDetails { get; set; }
    }
}
