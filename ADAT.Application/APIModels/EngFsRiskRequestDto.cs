namespace ADAT.Application.APIModels
{
    public class EngFsRiskRequestDto
    {
        public int Id { get; set; }
        public int AbitemId { get; set; }

        public int ItpritemId { get; set; }

        public string ItemCategory { get; set; } = null!;

        public string? ProcessId { get; set; }

        public string? RiskDescription { get; set; }

        public string? RiskCategory { get; set; }

        public string? RiskId { get; set; }

        public int? BranchId { get; set; }

        public string? RiskLevelAssignedTo { get; set; }

        public bool? Rommflag { get; set; }

        public bool? FraudFlag { get; set; }

        public string? Justification { get; set; }

        public string? RiskClassificationId { get; set; }

        public string? Assertion { get; set; }

        public string? BranchUnit { get; set; }

        public string? Status { get; set; }

        public string? CreatedUserId { get; set; }

        public DateTime? CreatedTimestamp { get; set; }

        public string? LastModifiedUserId { get; set; }

        public DateTime? LastModifiedTimestamp { get; set; }

        public string? LastApprovalUserId { get; set; }

        public DateTime? LastApprovalTimestamp { get; set; }


        public List<EngFsUcRequestDto> engFsUcRequestDtos { get; set; }
    }
}
