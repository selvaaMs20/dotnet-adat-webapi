namespace ADAT.Application.APIModels
{
    public class EngAPIPEDto
    {
        public string IPEId { get; set; }
        public string? IPEDescription {  get; set; }
        public string? IPESource { get; set; }
        public int Status { get; set; }
    }

    public class EngAPIPECommonDetails
    {
        public string EngCode { get; set; }
        public string ItemId { get; set; }
        public string ItemCategory { get; set; }
        public string RiskId {  get; set; }
        public string STID { get; set; }
        public string CreatedUserId { get; set; }

    }

    public class CreateNewEngAPIPE : EngAPIPECommonDetails
    {
        public string IPEId { get; set; }
        public string IPEDescription { get; set; }
    }
}
