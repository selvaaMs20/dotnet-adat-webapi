namespace ADAT.Application.APIModels
{
    public class NetworkFirmRequestDtoWithUserDetails
    {
        public int Id { get; set; }

        public string NetworkFirmName { get; set; } = null!;

        public string? NetworkFirmRegistrationNumber { get; set; }

        public string NetworkFirmRegistrationCertificate { get; set; } = null!;

        public string? AuditFirmMembershipStatus { get; set; }

        public DateTime? DateOfcessation { get; set; }

        public int? StatusId { get; set; }

        public string? CreatedUserId { get; set; }

        public DateTime CreatedTimeStamp { get; set; }

        public string? FormattedCreatedTimeStamp { get; set; }

        public string? LastModifiedUserId { get; set; }

        public DateTime? LastModifiedTimeStamp { get; set; }

        public string? FormattedLastModifiedTimeStamp { get; set; }

        public string? LastApprovalUserId { get; set; }

        public DateTime? LastApprovalTimeStamp { get; set; }

        public string? FormattedLastApprovalTimeStamp { get; set; }

        public string? NetworkFirmRequestId { get; set; }

        public string? Pdfurl { get; set; }

        public string? CreatedUserName { get; set; }        

        public string? LastModifiedUserName { get; set; }

        public string? LastApprovalUserName { get; set; }

        public string? RequestorUserId { get; set; }
        public string? RequestorUserName { get; set; }

        public List<UserDetailDto> UserDetails { get; set; }

        public string? AfUpdateUrlId { get; set; }

        public string? AFUrlId { get; set; }

        public string? TfuserId { get; set; }

        public DateTime? TftimeStamp { get; set; }

        public string? TfuserName { get; set; }
    }
}
