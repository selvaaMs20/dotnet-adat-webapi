namespace ADAT.Application.APIModels
{
    public class EngDIbyCtrlDTO : EngUCRiskDetail
    {
        public int Id { get; set; }
        public string EngCode { get; set; } = null!;

        public string? RiskId { get; set; }

        public string CtrlId { get; set; } = null!;

        public string Status { get; set; } = null!;

        public string? CreatedUserId { get; set; }

        public DateTime? CreatedTimestamp { get; set; }

        public string? LastModifiedUserid { get; set; }

        public DateTime? LastModifiedTimestamp { get; set; }

        public string? ItemId { get; set; }

        public string? ItemCategory { get; set; }
        public bool IsEditable { get; set; }
        public int? RiskAssociateWithControl { get; set; }

        public bool? DesTestingConc { get; set; }

        public bool? ImplTestingConc { get; set; }
        public int? DIImplementationProcedure { get; set; }

        public EngUCRiskDetail RiskDetail { get; set; }
        public bool IsWorkPaperExists { get; set; }
        public string? DIAttachment { get; set; }
        public string? ITAttachment { get; set; }
        public bool isOetAvailable { get; set; }
    }
}
