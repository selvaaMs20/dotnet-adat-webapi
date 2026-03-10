namespace ADAT.Application.APIModels
{
    public class PlanChangeRequestUsers
    {
        public List<UserStatusChangeDetails> planChangeRequestUsersDetails { get; set; }
        public List<PlanchangerequestApprovalDto> comments { get; set; }

        public List<UserStatusChangeDetails> userOffBoardedDtos { get; set; }
    }
    public class UserStatusChangeDetails
    {
        public int? Id { get; set; }
        public string? UserName { get; set; }
        public bool? IsUserNameChanged { get; set; }
        public string? UserId { get; set; }
        public int? PrivilegeId { get; set; }
        public bool? IsPrivilegeChanged { get; set; }
        public string? PhoneNo { get; set; }
        public bool? IsPhoneNoChanged { get; set; }
        public string? ApproverId { get; set; }
        public int? DesignationId { get; set; }
        public bool? IsDesignationIdChanged { get; set; }
        public string? Designation { get; set; }
        public string? SubscriptionCategory { get; set; }

        public int? ServiceId { get; set; }
        public string? Privilege { get; set; }
        public string? UserTypeName { get; set; }
        public bool? IsUserTypeChanged { get; set; }
        public int? UserTypeId { get; set; }
        public int? RequestId { get; set; }
        public DateTime? OnBoardingDate { get; set; }
        public DateTime? OffBoardedDate { get; set; }
        public string UserInitials { get; set; }
        public int? Status { get; set; }
        public string? RequestCode { get; set; }

    }

}
