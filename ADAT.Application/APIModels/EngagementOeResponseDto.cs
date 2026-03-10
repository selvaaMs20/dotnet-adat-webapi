namespace ADAT.Application.APIModels
{
    public class EngagementOeResponseDto
    {
        public string EngCode { get; set; }
        public string ItemId { get; set; }
        public string ItemCategory { get; set; }
        public List<EngOeResponseDto> EngagementOeDtos { get; set; }
        public int? Overallstatus { get; set; }
        public bool CanEnableSubmit { get; set; }
        public int? TotalStatus { get; set; }
        public bool canView { get; set; }
        public bool canEdit { get; set; }
        public bool canEditReview { get; set; }
        public int roleId { get; set; }
        public bool IsLastReviewer { get; set; }
    }
}
