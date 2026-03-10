namespace ADAT.Application.APIModels.UserOnboarding
{
    public class UserChangeRequestDto
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public int? PrivilegeId { get; set; }
        public string? RequestType { get; set; }
        public int? RequestId { get; set; }
        public int? UserTypeId { get; set; }
        public string? UserName { get; set; }
        public string? PhoneNo { get; set; }
        public int? DesignationId { get; set; }
        public int? Status { get; set; }
        public string? UserInitials { get; set; }
        public int ServiceId { get; set; }
        public DateTime? onBoardedDate { get; set; }
        public DateTime? offBoardedDate { get; set; }
        public int PlanChangeRequestId { get; set; }
        public string? OffBoardingReason { get; set; }
    }


    public class BulkUserChangeRequestDto
    {
        public List<UserChangeRequestDto?> UserChangeRequests { get; set; }
        public int FirmId { get; set; }
        public int Id { get; set; }
        public int Status { get; set; }
        public string CreatedBy { get; set; }
        public string ApprovedBy { get; set; }
        public string RequestType { get; set; }
        public string? Code { get; set; }
        public string? Reason { get; set; }
        public EmailNotificationDto EmailNotification { get; set; }
    }
}
