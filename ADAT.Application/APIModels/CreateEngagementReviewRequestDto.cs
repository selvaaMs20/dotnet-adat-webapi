namespace ADAT.Application.APIModels
{
    public class CreateEngagementReviewRequestDto
    {
        public int Id { get; set; }

        public int? RiskStepId { get; set; }

        public string? ReviewCategory { get; set; }

        public string CreatedUserId { get; set; }

        public int? Status { get; set; }

        public string? ReviewDescription { get; set; }

        public bool IsDeleted { get; set; }

        public string EngCode { get; set; }
        public string? ReviewCommentId { get; set; }

        public DateTime? CreatedTimeStamp { get; set; }

        public string? ModifiedUserId { get; set; }

        public string ItemId { get; set; }

        public string ItemCategory { get; set; }

        public string? ChecklistId { get; set; }
    }
}
