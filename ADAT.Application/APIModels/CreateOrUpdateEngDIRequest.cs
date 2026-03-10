namespace ADAT.Application.APIModels
{
    public class CreateOrUpdateEngDIRequest
    {
        public string EngCode { get; set; } = null!;
        public string RiskId { get; set; } = null!;

        public string CtrlId { get; set; } = null!;

        public int Status { get; set; }

        public string? ItemId { get; set; }

        public string? ItemCategory { get; set; }

        public string? Diattachment { get; set; }

        public string? Itattachment { get; set; }
        public int? RiskAssociateWithControl { get; set; }

        public bool? DesTestingConc { get; set; }

        public bool? ImplTestingConc { get; set; }
        public int? DIImplementationProcedure { get; set; }
        public string CreatedUserId { get; set; }
        public bool isOetAvailable { get; set; }
    }
}
