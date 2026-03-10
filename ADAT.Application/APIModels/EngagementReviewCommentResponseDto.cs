namespace ADAT.Application.APIModels
{
    public class EngagementReviewCommentResponseDto
    {
        public int Id { get; set; }

        public int? ReviewReqId { get; set; }

        public string? Response { get; set; }

        public string? UserId { get; set; }

        public bool? IsDeleted { get; set; }

        public string? EngCode { get; set; }
    }
}
