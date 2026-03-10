namespace ADAT.Application.APIModels
{
    public partial class AuditFirmBranchDto
    {
        public int Id { get; set; }

        public string? FirmRegistrationNumber { get; set; }

        public string? FirmName { get; set; }

        public string? BranchName { get; set; }

        public string? Address1 { get; set; }

        public string? Address2 { get; set; }

        public string? ZipCode { get; set; }

        public int? CityId { get; set; }
        public string? CityName { get; set; }


        public int? StateId { get; set; }
        public string? StateName { get; set; }

        public int? CountryId { get; set; }
        public string? CountryName { get; set; }

        public int? BranchStatusId { get; set; }

        public string? CreatedUserId { get; set; }

        public DateTime? CreatedTimeStamp { get; set; }

        public string? LastModifiedUserId { get; set; }

        public DateTime? LastModifiedTimeStamp { get; set; }

        public int? AuditFirmDetailsId { get; set; }

        public string? CreatedUserName { get; set; }

        public string? LastModifiedUserName { get; set; }
    }
}
