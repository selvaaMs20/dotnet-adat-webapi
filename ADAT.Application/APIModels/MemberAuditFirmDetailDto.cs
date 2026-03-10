namespace ADAT.Application.APIModels
{
    public  class MemberAuditFirmDetailDto
    {
        public int Id { get; set; }

        public string? MemberFirmRegistrationNumber { get; set; }

        public string? MemberFirmName { get; set; }

        public string? NetworkFirmRegistrationNumber { get; set; }

        public string? MemberFirmCertificate { get; set; }

        public DateTime? DateOfCessation { get; set; }

        public string? CreatedUserId { get; set; }

        public DateTime? CreatedTimeStamp { get; set; }

        public string? LastModifiedUserId { get; set; }

        public DateTime? LastModifiedTimeStamp { get; set; }

        public string? CreatedUserName { get; set; }
        public string? LastModifiedUserName { get; set; }
    }
}