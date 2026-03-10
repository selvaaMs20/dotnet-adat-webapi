namespace ADAT.Application.APIModels
{
    public partial class NetworkFirmRequestApprovalDto
    {
        public int Id { get; set; }

        public int NetworkFirmRequestId { get; set; }

        public string? ApprovalUserId { get; set; }

        public DateTime ApprovalTimeStamp { get; set; }

        public int? Versions { get; set; }

        public string? Remarks { get; set; }

        public int? CancelationReasonId { get; set; }

        public int StatusId { get; set; }

        public string? ApprovalUserName { get; set;}
    }
}
