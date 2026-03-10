namespace ADAT.Application.APIModels
{
    public class EngagementActivityDto
    {
        public int Id { get; set; }
        public string? EngagementActivityType { get; set; }
        public int? EngagementId { get; set; }
        public string? EngagementCode { get; set; }
        public string? Users { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedTimeStamp { get; set; }
        public string? SiteUrl { get; set; }
        public string? Partners { get; set; }
        public string? UpdationDetails { get; set; }
    }
}
