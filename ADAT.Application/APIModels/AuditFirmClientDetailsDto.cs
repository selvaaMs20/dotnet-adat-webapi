namespace ADAT.Application.APIModels
{
    public class AuditFirmClientDetailsDto
    {
        public int Id { get; set; }

        public string ClientOrganizationName { get; set; } = null!;

        public string ClientRegistrationNumber { get; set; } = null!;

        public string Pan { get; set; } = null!;

        public string Gstn { get; set; } = null!;

        public int? PrimaryIndustryOfClientId { get; set; }

        public int? ListedTypeId { get; set; }

        public int? CompanyTypeId { get; set; }

        public int CityId { get; set; }

        public string ZipCode { get; set; } = null!;

        public int StateId { get; set; }

        public int CountryId { get; set; }

        public int? ClientRiskClassification { get; set; }

        public bool? IsNewlyIncorporatedCompany { get; set; }

        public string? ApprovalPartnerId { get; set; }

        public string? ConcurringPartnerId { get; set; }

        public string? QualityOrRiskLeaderId { get; set; }

        public string? Remarks { get; set; }

        public int ClientStatusId { get; set; }

        public int ApprovalStatusId { get; set; }

        public string? ResignationRemarks { get; set; }

        public DateTime CreatedTimeStamp { get; set; }

        public DateTime LastModifiedTimeStamp { get; set; }

        public DateTime LastApprovalTimeStamp { get; set; }

        public string? CreatedUserName { get; set; }

        public string? LastApprovalUserName { get; set; }

        public string? LastModifiedUserName { get; set; }

        public int? ClientCode { get; set; }

        public int? ClientVersionNo { get; set; }

        public string AddressLine1 { get; set; } = null!;

        public string? AddressLine2 { get; set; }

        public DateTime? IncorporatedFinancialYearEnd { get; set; }

        public DateTime? FirstFullFinancialYearEndOfAppointment { get; set; }

        public DateTime? AppointmentCessationFyendForCurrentAppointment { get; set; }

        public int? ClientAppoinmentStatus { get; set; }

        public string? FirmRegistrationNumber { get; set; }

        public int? FirmDetailsId { get; set; }

        public string? CreatedUserId { get; set; }

        public string? LastModifiedUserId { get; set; }

        public string? LastApprovalUserId { get; set; }

        public string? AfclientUpdateUrlId { get; set; }

        public string? AuditClientRequestId { get; set; }

        public string? ApproverList { get; set; }

        public string? CurrentLevel { get; set; }
    }
}
