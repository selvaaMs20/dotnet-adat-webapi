namespace ADAT.Application.APIModels.UserOnboarding
{
    public class PlanChangeRequestsDto
    {
        public int Id { get; set; }
        public string RequestId { get; set; }

        public int FirmId { get; set; }

        public int? Status { get; set; }

        public string? RequestedBy { get; set; }
        public string? RequestedByUserName { get; set; }

        public string? ModifiedBy { get; set; }

        public string? ApprovedBy { get; set; }
        public string? ApprovedByUserName { get; set; }

        public DateTime? CreatedDateTime { get; set; }

        public DateTime? ModifiedDateTime { get; set; }
    }
}
