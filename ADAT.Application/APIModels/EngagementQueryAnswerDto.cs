namespace ADAT.Application.APIModels
{
    public class EngagementQueryAnswerDto
    {
        public int Id { get; set; }

        public int? EngagementDetailsId { get; set; }

        public string? QandAdetailsJsonDraft { get; set; }

        public string? QandAdetailsJson { get; set; }
    }
}
