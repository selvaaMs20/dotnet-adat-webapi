namespace ADAT.Application.APIModels
{
    public class EngAPOEDTO
    {
        public int Id { get; set; }

        public string? EngCode { get; set; }

        public string? ItemId { get; set; }

        public string? ItemCategory { get; set; }

        public string? ControlId { get; set; }

        public string? Oeid { get; set; }

        public string? Oedescription { get; set; }

        public int? Nature { get; set; }

        public string? Timing { get; set; }

        public string? Extent { get; set; }
        public int? Status { get; set; }

        public string? CreatedUserId { get; set; }

        public DateTime? CreatedTimeStamp { get; set; }

        public string? LatestModifiedUserId { get; set; }

        public DateTime? LatestModifiedTimestamp { get; set; }

        public string? Origin { get; set; }
    }
}
