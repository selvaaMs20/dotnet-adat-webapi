namespace ADAT.Application.APIModels
{
    public class EngagementControlDto
    {
        public int Id { get; set; }

        public string? EngCode { get; set; }

        public string? RiskId { get; set; }

        public string? ControlId { get; set; }

        public string? CreatedUserId { get; set; }

        public DateTime? CreatedTimestamp { get; set; }

        public string? LastModifiedUserId { get; set; }

        public DateTime? LastModifiedTimestamp { get; set; }
    }
}
