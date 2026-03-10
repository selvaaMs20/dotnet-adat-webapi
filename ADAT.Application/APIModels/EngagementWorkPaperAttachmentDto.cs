namespace ADAT.Application.APIModels
{
    public class EngagementWorkPaperAttachmentDto
    {
        public int Id { get; set; }

        public string EngCode { get; set; }

        public string? ItemId { get; set; }
        public string? ControlId { get; set; }

        public string RiskProcess { get; set; }

        public string Url { get; set; }

        public string? CreatedUserId { get; set; }

        public string? LastModifiedUserId { get; set; }

        public DateTime? CreatedTimestamp { get; set; }

        public DateTime? LastModifiedTimestamp { get; set; }

    }
}
