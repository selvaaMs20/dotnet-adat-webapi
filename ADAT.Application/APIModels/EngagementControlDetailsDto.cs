namespace ADAT.Application.APIModels
{
    public class EngagementControlDetailsDto
    {
        public int? Id { get; set; }

        public string EngCode { get; set; }

        public string RiskId { get; set; }

        public string ControlId { get; set; }

        public string? ControlDescription { get; set; }

        public string? ControlOwner { get; set; }

        public string? NatureControl { get; set; }

        public int? Itsystem { get; set; }
        public int? Status { get; set; }
        public string? Attachment { get; set; }

        public MasterControlFrequencyDto? ControlFrequency { get; set; }

        public bool isEditableByItem { get; set; }
        public bool EnableAssign { get; set; }
        public List<EngIUCDetailDto> iucDetails { get; set; }
        public List<EngagementMappingCtrlBranchdto> branchDetail { get; set; }
        public bool? isAllBranchAssigned { get; set; }

    }

    public class EngagementMappingCtrlBranchdto
    {
        public int? BranchId { get; set; }
    }
}
