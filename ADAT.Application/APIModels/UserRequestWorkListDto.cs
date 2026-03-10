namespace ADAT.Application.APIModels
{
    public class UserRequestWorkListDto
    {
        public int Id { get; set; }
        public string RequestType { get; set; }
        public int? TotalEntries { get; set; }
        public string? CreatedUserId { get; set; }
        public string? RequestAssignedTo { get; set; }
        public string? RequestId { get; set; }
        public string? LastModifiedUserId { get; set; }
        public DateTime? LastModifiedTimeStamp { get; set; }
        public DateTime? CreatedTimeStamp { get; set; }
        public string? LastApprovalUserId { get; set; }
        public DateTime? LastApprovalTimeStamp { get; set; }
        public string FormattedCreatedTimeStamp { get; set; }
        public string FormattedLastApprovalTimeStamp { get; set; }
        public string CreatedUserName { get; set; }
        public string RequestAssignedToNames { get; set; }
        public int? ApprovalStatusId { get; set; }
        public List<UserRequestDto> userRequests { get; set; }
    }

}
