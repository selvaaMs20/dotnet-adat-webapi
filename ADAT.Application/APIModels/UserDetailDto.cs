namespace ADAT.Application.APIModels
{
    public partial class UserDetailDto
    {
        public int Id { get; set; }

        public string FirmRegistrationNumber { get; set; } = null!;

        public string? UserName { get; set; }

        public string UserMailId { get; set; } = null!;

        public string PhoneNo { get; set; } = null!;

        public int? DesignationId { get; set; }

        public string? OffBoardingReason { get; set; }

        public string ApproverId { get; set; } = null!;

        public string CreatedUserId { get; set; } = null!;

        public DateTime? CreatedTimeStamp { get; set; }

        public string? FormattedCreatedTimeStamp { get; set; }

        public string LastModifiedUserId { get; set; } = null!;

        public DateTime LastModifiedTimeStamp { get; set; }

        public string? FormattedLastModifiedTimeStamp { get; set; }

        public string LastApprovalUserId { get; set; } = null!;

        public DateTime? LastApprovalTimeStamp { get; set; }

        public string? FormattedLastApprovalTimeStamp { get; set; }

        public string? IsNetworkFirmRegNumber { get; set; }

        public int? UserStatusId { get; set; }

        public int? UserTypeId { get; set; }

        public int? ApprovalStatusId { get; set; }

        public int? FirmId { get; set; }

        public string? NetworkFirmRegistrationNumber { get; set; }

        public string? CreatedUserName { get; set; }

        public string? LastApprovalUserName { get; set; }

        public string? LastModifiedUserName { get; set; }

        public string UserInitials { get; set; }
        public int? UserPrivilegesId { get; set; }
        public int? ServiceId { get; set; }
        public List<UserPrivilegesDto>? UserPrivileges { get; set; }
    }

    public class ApproverDetails
    {
        public int Id { get; set; }
        public string? UserName { get; set; }
        public string? UserId { get; set; } 

    }

}
