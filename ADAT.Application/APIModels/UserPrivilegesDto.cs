namespace ADAT.Application.APIModels
{
    public class UserPrivilegesDto
    {
        public int Id { get; set; }

        public string? UserId { get; set; }

        public int? PrivilegeId { get; set; }

        public string? RequestType { get; set; }

        public int? RequestId { get; set; }

        public int? UserTypeId { get; set; }

        public string? OffBoardingReason { get; set; }

        public string? CreatedUserId { get; set; }

        public DateTime? CreatedTimeStamp { get; set; }

        public string? LastModifiedUserId { get; set; }

        public DateTime? LastModifiedTimeStamp { get; set; }

        public string? LastApprovalUserId { get; set; }

        public DateTime? LastApprovalTimeStamp { get; set; }

        public string? ApproverId { get; set; }

        public int? ApproverStatusId { get; set; }

        public string? UserName { get; set; }

        public string? PhoneNo { get; set; }

        public int? DesignationId { get; set; }

        public int? UserStatusId { get; set; }

        public string? UserInitials { get; set; }

       public string? UserMailId { get; set; }

         public string? Privilege { get; set; }

       
        public string? UserTypeName { get; set; }

      
        public string? Designation { get; set; }

        public int? Status { get; set; }

      
        public int? ServiceId { get; set; }

        public string? SubscriptionCategory { get; set; }

        public DateTime? OnBoardedDate { get; set; }

        public DateTime? OffBoardedDate { get; set; }
    }
}
