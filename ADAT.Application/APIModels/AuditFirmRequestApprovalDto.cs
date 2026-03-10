namespace ADAT.Application.APIModels
{
    public  class AuditFirmRequestApprovalDto
    {
        public int? AuditFirmRequestId { get; set; }

        public int? Id { get; set; }

        public string? ApprovalUserId { get; set; }

        public DateTime? ApprovalTimeStamp { get; set; }

        public int? Versions { get; set; }

        public string? FirmDetailsComment { get; set; }

        public string? ServiceTypeComment { get; set; }

        public string? RoleComment { get; set; }

        public string? InGeneralComment { get; set; }

        public int? StatusId { get; set; }

        public string? ApprovalUserName { get; set; }

        public bool IsSubmitted { get; set; }

        public bool? IsApprover { get; set; }

        public string? CommentStatus { get; set; }
        public EmailNotificationDto? EmailNotificationDto { get; set; }
    }
}
