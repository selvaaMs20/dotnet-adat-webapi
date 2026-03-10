namespace ADAT.Application.APIModels
{
    public class CreateEngIPERequest
    {
        public CreateEngIPEDto CreateIPEDto { get; set; }
    }

    public class CreateEngIPEDto
    {
        public string EngCode { get; set; }
        public string ItemId { get; set; }
        public string ItemCategory { get; set; }
        public string IPEId { get; set; }
        public string IPEDescription { get; set; }
        public string CreatedUserId { get; set; }
    }
}
