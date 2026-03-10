namespace ADAT.Application.APIModels
{
    public class EngUabUpRequest
    {
        public string EngCode { get; set; }
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public int Status { get; set; }
        public string Itemcategory { get; set; }
        public bool UabApplicability { get; set; }
        public string? CreatedUserId { get; set; }
        public bool IsSubmit { get; set; }
    }
}
