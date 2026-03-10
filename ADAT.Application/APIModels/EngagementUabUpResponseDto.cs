namespace ADAT.Application.APIModels
{
    public class EngagementUabUpResponseDto : ErrorResponse
    {
        public List<EngUabUpResponseDto> EngagementFsUabUpDtos { get; set; }
        public int? TotalStatus { get; set; }
        public bool canView { get; set; }
        public bool canEdit { get; set; }
        public bool canEditReview { get; set; }
        public int roleId { get; set; }
        public bool? isUcCompletedOnce { get; set; }
        public bool IsLastReviewer { get; set; }
    }
}
