
namespace ADAT.Application.APIModels
{
    public class AuditFirmClientDetailDto
    {

        public int Id { get; set; }

        public int ClientCode { get; set; }

        public string? FirmRegistrationNumber { get; set; }

        public string ClientOrganizationName { get; set; } = null!;

        public string ClientRegistrationNumber { get; set; } = null!;

        public int ClientVersionNo { get; set; }

        public string Pan { get; set; } = null!;

        public string Gstn { get; set; } = null!;

        public int ClientAppoinmentStatus { get; set; }

        public int? PrimaryIndustryOfClientId { get; set; }

        public string? PrimaryIndustryName { get; set; }

        public int? ListedTypeId { get; set; }

        public int? CompanyTypeId { get; set; }

        public string? AddressLine1 { get; set; }

        public string? AddressLine2 { get; set; }

        public int CityId { get; set; }

        public string ZipCode { get; set; } = null!;

        public int StateId { get; set; }

        public int CountryId { get; set; }

        public int FirmDetailsId { get; set; }

        public int? ClientRiskClassification { get; set; }

        public bool IsNewlyIncorporatedCompany { get; set; }

        public DateTime? IncorporatedFinancialYearEnd { get; set; }

        public DateTime? FirstFullFinancialYearEndOfAppointment { get; set; }

        public DateTime? AppointmentCessationFyendForCurrentAppointment { get; set; }

        public string? ApprovalPartnerId { get; set; }

        public string? ConcurringPartnerId { get; set; }

        public string? QualityOrRiskLeaderId { get; set; }

        public string? Remarks { get; set; }

        public int ClientStatusId { get; set; }

        public int? ApprovalStatusId { get; set; }

        public string? ResignationRemarks { get; set; }

        public string? CreatedUserId { get; set; }

        public DateTime CreatedTimeStamp { get; set; }
        public string? FormattedCreatedTimeStamp { get; set; }
        public string? LastModifiedUserId { get; set; }

        public DateTime LastModifiedTimeStamp { get; set; }

        public string? FormattedLastModifiedTimeStamp { get; set; }

        public string? LastApprovalUserId { get; set; }

        public DateTime LastApprovalTimeStamp { get; set; }

        public string? FormattedLastApprovalTimeStamp { get; set; }

        public string? CreatedUserName { get; set; }

        public string? LastApprovalUserName { get; set; }

        public string? LastModifiedUserName { get; set; }

        public string? AfclientUpdateUrlId { get; set; }

        public string? AuditClientRequestId { get; set; }
        public List<AuditFirmClientDetailsSecondaryIndustriesDto>? ClientDetailsSecondaryIndustries { get; set; }

        //public UserDetailDto? QualityOrRiskLeader { get; set; }
        //public UserDetailDto? ApprovalPartner { get; set; }
        //public UserDetailDto? ConcurringPartner { get; set; }


        public UserPrivilegesDto? QualityOrRiskLeader { get; set; }
        public UserPrivilegesDto? ApprovalPartner { get; set; }
        public UserPrivilegesDto? ConcurringPartner { get; set; }

        public string? ApproverList { get; set; }

        public string? CurrentLevel { get; set; }

        public string? ClientAcronym { get; set; }

        public bool? CoveredByNFRA { get; set; }
        public DateTime? ResignationDate { get; set; }

        public bool isApprover { get; set; } = false;

        public bool? IsSetUpComplete { get; set; }

        //public EmailNotificationDto EmailNotificationDto { get; set; }
    }
}
