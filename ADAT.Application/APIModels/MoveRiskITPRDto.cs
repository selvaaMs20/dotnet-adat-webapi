
namespace ADAT.Application.APIModels
{
    public class MoveRiskITPRDto
    {
        public string EngCode { get; set; }
        public string ItprocessName { get; set; }
        public List<RiskMappingInfo> Risks { get; set; }
    }

    public class RiskMappingInfo
    {
        public string RiskId { get; set; }
        public string ProcessId { get; set; }
        public string QuestionId { get; set; }
    }

    public class RiskMoveByITPRResponseDto
    {
    public int Id { get; set; }

    public string EngCode { get; set; } = null!;

    public string ItemId { get; set; } = null!;

    public string? ItemName { get; set; }

    public string ItemCategory { get; set; } = null!;

    public string? ProcessId { get; set; }

    public string? QuestionId { get; set; }

    public string? RiskId { get; set; }

    public string? RiskDescription { get; set; }

    public string? RiskCategory { get; set; }

    public string? CreatedUserId { get; set; }

    public DateTime? CreatedTimestamp { get; set; }

    public string? LastModifiedUserId { get; set; }

    public DateTime? LastModifiedTimestamp { get; set; }

    public string? LastApprovalUserId { get; set; }

    public DateTime? LastApprovalTimestamp { get; set; }

    public string? RiskType { get; set; }

    public string? Orgin { get; set; }
}

}
