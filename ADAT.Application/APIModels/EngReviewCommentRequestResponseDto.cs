namespace ADAT.Application.APIModels
{
    public class EngReviewCommentRequestResponseDto : ErrorResponse
    {
        public List<EngReviewCommentRequestDto> engReviewCommentRequestDtos { get; set; }
        public bool canView { get; set; }
        public bool canEdit { get; set; }
        public int role { get; set; }
        public bool canEditReview { get; set; }
    }
}
