namespace ADAT.Application.APIModels
{
    public class StWithIPEResponse : ErrorResponse
    {
        public STWithIPEDto STWithIPEDto { get; set; }
    }
    public class STWithIPEDto : EngStDetails
    {
        public string EngCode { get; set; }
        public string ItemId { get; set; }
        public string ItemCategory { get; set; }
        public string RiskId { get; set; }
        public List<EngApIpeResponseDto> EngApIpeResponseDtos { get; set; }
    }
    public class EngStDetails
    {
        public int Id { get; set; }
        public string STId { get; set; }
        public string STDescription { get; set; }
        public string Origin { get; set; }
        public int? Status { get; set; }
        public bool? IsEditable { get; set; }
    }
}
