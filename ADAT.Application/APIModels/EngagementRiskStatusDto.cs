namespace ADAT.Application.APIModels
{
    public class EngagementRiskStatusDto
    {
        public int Id { get; set; }

        public string? EngCode { get; set; }

        public string? ItemId { get; set; }

        public string? ItemName { get; set; }

        public string? ItemCategory { get; set; }

        public string? RiskProcess { get; set; }

        public int? Status { get; set; }

        public string? CreatedUserId { get; set; }

        public DateTime? CreatedTimestamp { get; set; }

        public string? LastModifiedUserId { get; set; }

        public DateTime? LastModifiedTimestamp { get; set; }

        public string? LastApprovalUserId { get; set; }

        public DateTime? LastApprovalTimestamp { get; set; }
        public bool? IsCompletedOnce { get; set; }
    }

    
    }
