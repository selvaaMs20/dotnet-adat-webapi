namespace ADAT.Application.APIModels
{
    public class EngUCRiskDetaisResponse
    {
        public string EngCode { get; set; }
        public string ItemId { get; set; }
        public string ItemCategory { get; set; }
        public bool IsComplete { get; set; }
        public int? OverAllStatus { get; set; }
        public List<EngUCRiskDetailsDto> EngUCRiskDetailsDtos { get; set; }

        public bool canView { get; set; }
        public bool canEdit { get; set; }

        public bool canEditReview { get; set; }

        public int roleId { get; set; }
        public bool IsLastReviewer { get; set; }

        public bool canSubmit { get; set; }
    }
}
