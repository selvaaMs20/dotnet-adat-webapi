namespace ADAT.Application.APIModels
{
    public class EngagementReviewCommentRequestDto
    {
        public int Id { get; set; }

        public int? RiskStepId { get; set; }

        public string? RiskStepCategory { get; set; }

        public string? UserId { get; set; }

        public int? Status { get; set; }

        public string? ReviewDescription { get; set; }

        public bool IsDeleted { get; set; }

        public string? EngCode { get; set; }
    }
}
