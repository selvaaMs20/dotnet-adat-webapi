using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class AuditFirmResponseById
    {
        public AuditFirmDetailResponseDto AuditFirmDetailResponseDtos { get; set; }
    }
    public class AuditFirmDetailResponseDto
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

        public string? LastApprovalUserName { get; set; }

        public List<AuditFirmBranchDto> AuditFirmBranchDtos { get; set; }
        public List<AuditFirmServiceDto> AuditFirmServiceDtos { get; set; }
        public List<UserDetailDto> UserDetailDtos { get; set; }

        public List<AuditFirmDetailsReapprovalnewDto> auditFirmDetailsReapprovalDtos { get; set; }

    }
    public class AuditFirmDetailsReapprovalnewDto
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

        public List<AuditFirmDetailsReApprovalWorklistDto> auditFirmDetailsReApprovalWorklistDtos { get; set; }
    }
    public class AuditFirmDetailsReApprovalWorklistDto
    {
        public int Id { get; set; }

        public int? AuditFirmDetailsReapprovalId { get; set; }

        public string? ApprovalUserId { get; set; }

        public DateTime? ApporvalTimestamp { get; set; }

        public int? Version { get; set; }

        public string? Comments { get; set; }

        public int? StatusId { get; set; }

        public string? ApprovalUserName { get; set; }

    }
}
