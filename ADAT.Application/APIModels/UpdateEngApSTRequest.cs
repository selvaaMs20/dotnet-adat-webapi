

namespace ADAT.Application.APIModels
{
    public class UpdateEngApSTRequest : EngUCCommonDetails
    {
        public int id { get; set; }
        public string stId { get; set; }
        public string stDescription { get; set; }
        public string userId { get; set; }
        public int? status { get; set; }
        public string? attachment { get; set; }
        public List<EngAPIPEDto> engAPIPERequests { get; set; }
    }
}
