namespace ADAT.Application.APIModels
{
    public class EngUCControlDetails
    {
        public string ControlId { get; set; }
        public string ControlDescription { get; set; }
        public string? NatureControl { get; set; }
        public int? ControlFrequency { get; set; }
        public string? ControlFrequencyName { get; set; }
        public string? ControlOwner { get; set; }
        public string? Attachment { get; set; }
        public int? Status { get; set; }
        public bool IsEditable { get; set; }
    }

    public class EngUCCommonDetails
    {
        public string EngCode { get; set; }
        public string ItemId { get; set; }
        public string ItemCategory { get; set; }
        public string RiskId { get; set; }
    }
}

