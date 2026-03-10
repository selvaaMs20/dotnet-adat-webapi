namespace ADAT.Application.APIModels
{
    public class PlanchangerequestApprovalDto
    {
        public int? PlanchangeRequestId { get; set; }

        public string? ApprovalUserId { get; set; }

        public DateTime? ApprovalTimeStamp { get; set; }

        public string? Comments { get; set; }

        public int? StatusId { get; set; }

        public string? ApprovalUserName { get; set; }
    }
}
