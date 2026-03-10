namespace ADAT.Application.APIModels
{
    public class CreateOrUpdateEngRiskDetailsResponseDto : ErrorResponse
    {
        public EngagementRiskDetailsDto EngagementRiskDetails { get; set; }
    }
}
