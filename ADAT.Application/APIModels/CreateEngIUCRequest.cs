namespace ADAT.Application.APIModels
{
    public class CreateEngIUCRequest
    {
        public CreateEngIUCDto CreateIUCDto { get; set; }
    }

    public class CreateEngIUCDto
    {
        public string EngCode { get; set; }
        public string ItemId { get; set; }
        public string ItemCategory { get; set; }
        public string IUCId { get; set; }
        public string IUCDescription { get; set; }
        public string CreatedUserId { get; set; }
    }
}
