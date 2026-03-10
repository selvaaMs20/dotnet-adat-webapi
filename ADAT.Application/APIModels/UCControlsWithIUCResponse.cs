
namespace   ADAT.Application.APIModels
{
    public class UCControlsWithIUCResponse : ErrorResponse
    {
        public UCControlsWithIUCDto UCControlsWithIUCDto { get; set; }

    }

    public class UCControlsWithIUCDto : EngUCControlsDetails
    {
        public string EngCode { get; set; }
        public string ItemId { get; set; }
        public string ItemCategory { get; set; }
        public string RiskId { get; set; }
        
        public List<EngBranchDto>? EngControlBranchMapping { get; set; }

        public List<EngIUCDetailDto>? EngIUCDetailDtos { get; set; }

    }
    public class EngUCControlsDetails
    {
        public string ControlId { get; set; }
        public string ControlDescription { get; set; }
        public string? NatureControl { get; set; }
        public int? ITSystem { get; set; }
        public MasterControlFrequencyDto ControlFrequency { get; set; }
        public string? ControlOwner { get; set; }
        public string? Attachment { get; set; }
        public int? Status { get; set; }
        public bool IsEditable { get; set; }

    }
}