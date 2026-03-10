namespace ADAT.Application.APIModels
{
    public class EngReviewCommentResponseDto 
    { 
        public int Id { get; set; }

        public int? ReviewReqId { get; set; }

        public string? Response { get; set; }

        public string? UserId { get; set; }

        public string? UserName { get; set; }

        public bool? IsDeleted { get; set; }
        public DateTime? LastModifiedTimestamp { get; set; }
    }
}
