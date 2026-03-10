namespace ADAT.Application.APIModels
{
    public class EngagementRiskDetailsDto
    {
        public string? EngCode { get; set; }

        public string ItemId { get; set; } = null!;

        public string ItemName { get; set; } = null!;

        public string ItemCategory { get; set; } = null!;

        public string ProcessId { get; set; }

        public string? QuestionId { get; set; }

        public string? RiskId { get; set; }
        public string RiskCategory { get; set; } 
        public EngagementRiskDetailResponseDto engagementRiskDetails { get; set; }
    }
}
